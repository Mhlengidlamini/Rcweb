using rc_tutors.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using rc_tutors.Models;
using rc_tutors.Models.ViewModel;
using rc_tutors.Services;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddHttpClient<OpenAiAssistantService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "RC Tutors API v1");
    });
}

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/ai/chat", async (AiChatRequest req, HttpContext httpContext, UserManager<ApplicationUser> userManager, OpenAiAssistantService ai) =>
{
    if (httpContext.User?.Identity?.IsAuthenticated != true)
    {
        return Results.Unauthorized();
    }

    if (string.IsNullOrWhiteSpace(req.Message))
    {
        return Results.BadRequest(new { message = "Message is required." });
    }

    var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    var user = !string.IsNullOrWhiteSpace(userId) ? await userManager.FindByIdAsync(userId) : null;
    var roles = user == null ? new List<string>() : (await userManager.GetRolesAsync(user)).ToList();
    var portalRole = roles.Contains("SuperAdmin") ? "admin" : "student";

    var reply = await ai.GetReplyAsync(req.Message, portalRole, userId);
    return Results.Ok(new { reply });
});

app.MapPost("/api/auth/register", async (RegisterViewModel model, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) =>
{
    if (string.IsNullOrWhiteSpace(model.Email) ||
        string.IsNullOrWhiteSpace(model.Password) ||
        string.IsNullOrWhiteSpace(model.FirstName) ||
        string.IsNullOrWhiteSpace(model.LastName))
    {
        return Results.BadRequest(new { message = "All fields are required." });
    }

    if (model.Password != model.ConfirmPassword)
    {
        return Results.BadRequest(new { message = "Password and confirm password do not match." });
    }

    var user = new ApplicationUser
    {
        UserName = model.Email,
        Email = model.Email,
        FirstName = model.FirstName,
        LastName = model.LastName
    };

    var result = await userManager.CreateAsync(user, model.Password);
    if (!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "Registration failed.",
            errors = result.Errors.Select(e => e.Description)
        });
    }

    if (await roleManager.RoleExistsAsync("Student"))
    {
        await userManager.AddToRoleAsync(user, "Student");
    }

    return Results.Ok(new { message = "Registration successful." });
});

app.MapPost("/api/auth/login", async (LoginViewModel model, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager) =>
{
    var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
    if (!result.Succeeded)
    {
        return Results.BadRequest(new { message = "Invalid email or password." });
    }

    var user = await userManager.FindByEmailAsync(model.Email);
    var roles = user == null ? new List<string>() : (await userManager.GetRolesAsync(user)).ToList();
    var portal = roles.Contains("SuperAdmin") ? "admin" : "student";

    return Results.Ok(new
    {
        message = "Login successful.",
        portal
    });
});

app.MapPost("/api/auth/logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Ok(new { message = "Logged out." });
});

app.MapGet("/api/auth/me", async (HttpContext httpContext, UserManager<ApplicationUser> userManager) =>
{
    if (httpContext.User?.Identity?.IsAuthenticated != true)
    {
        return Results.Unauthorized();
    }

    var user = await userManager.GetUserAsync(httpContext.User);
    if (user == null)
    {
        return Results.Unauthorized();
    }

    var roles = await userManager.GetRolesAsync(user);
    var portal = roles.Contains("SuperAdmin") ? "admin" : "student";

    return Results.Ok(new
    {
        user.Id,
        user.Email,
        user.FirstName,
        user.LastName,
        roles,
        portal
    });
});

app.MapGet("/api/faculties", async (ApplicationDbContext db) =>
{
    var faculties = await db.Faculties
        .Select(f => new { f.FacultyId, f.Department })
        .ToListAsync();
    return Results.Ok(faculties);
});

app.MapGet("/api/modules", async (int? facultyId, ApplicationDbContext db) =>
{
    var query = db.Modules.AsQueryable();
    if (facultyId.HasValue)
    {
        query = query.Where(m => m.FacultyId == facultyId.Value);
    }

    var modules = await query
        .Select(m => new { m.Id, m.ModuleName, m.FacultyId })
        .ToListAsync();
    return Results.Ok(modules);
});

app.MapGet("/api/users", async (UserManager<ApplicationUser> userManager) =>
{
    var users = await userManager.Users
        .Select(u => new
        {
            u.Id,
            u.Email,
            u.FirstName,
            u.LastName
        })
        .ToListAsync();
    return Results.Ok(users);
});

app.MapGet("/api/tutors/by-faculty", async (ApplicationDbContext db) =>
{
    var tutorModules = await db.Faculties
        .Include(f => f.Modules)
        .ThenInclude(m => m.Tutors)
        .ThenInclude(t => t.User)
        .Select(f => new
        {
            faculty = f.Department,
            modules = f.Modules.Select(m => new
            {
                moduleName = m.ModuleName,
                tutors = m.Tutors.Select(t => new
                {
                    tutorName = (t.User.FirstName ?? "") + " " + (t.User.LastName ?? ""),
                    tutorImage = t.TutorImage
                })
            })
        })
        .ToListAsync();

    return Results.Ok(tutorModules);
});

app.MapGet("/api/events", async (ApplicationDbContext db) =>
{
    var eventsList = await db.Events
        .Select(e => new
        {
            e.Id,
            e.ApplicationUserId,
            e.Subject,
            e.Start,
            e.End,
            e.Description,
            e.IsFullDay,
            e.ThemeColor
        })
        .ToListAsync();
    return Results.Ok(eventsList);
});

app.MapPost("/api/events", async (Sessions input, HttpContext httpContext, ApplicationDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.Subject))
    {
        return Results.BadRequest(new { message = "Subject is required." });
    }

    var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!string.IsNullOrWhiteSpace(userId))
    {
        input.ApplicationUserId = userId;
    }

    if (input.Id > 0)
    {
        var existing = await db.Events.FirstOrDefaultAsync(e => e.Id == input.Id);
        if (existing == null)
        {
            return Results.NotFound(new { message = "Event not found." });
        }

        existing.Subject = input.Subject;
        existing.Start = input.Start;
        existing.End = input.End;
        existing.Description = input.Description;
        existing.IsFullDay = input.IsFullDay;
        existing.ThemeColor = input.ThemeColor;
        await db.SaveChangesAsync();
        return Results.Ok(new { status = true });
    }

    db.Events.Add(input);
    await db.SaveChangesAsync();
    return Results.Ok(new { status = true, id = input.Id });
});

app.MapDelete("/api/events/{id:int}", async (int id, ApplicationDbContext db) =>
{
    var existing = await db.Events.FirstOrDefaultAsync(e => e.Id == id);
    if (existing == null)
    {
        return Results.NotFound(new { status = false, message = "Event not found." });
    }

    db.Events.Remove(existing);
    await db.SaveChangesAsync();
    return Results.Ok(new { status = true });
});

app.MapGet("/api/profile", async (HttpContext httpContext, UserManager<ApplicationUser> userManager) =>
{
    if (httpContext.User?.Identity?.IsAuthenticated != true)
    {
        return Results.Unauthorized();
    }

    var user = await userManager.GetUserAsync(httpContext.User);
    if (user == null)
    {
        return Results.Unauthorized();
    }

    return Results.Ok(new
    {
        fullName = (user.FirstName ?? "") + " " + (user.LastName ?? ""),
        email = user.Email,
        phone = user.PhoneNumber
    });
});

app.MapPut("/api/profile", async (ProfileViewModel model, HttpContext httpContext, UserManager<ApplicationUser> userManager) =>
{
    if (httpContext.User?.Identity?.IsAuthenticated != true)
    {
        return Results.Unauthorized();
    }

    var user = await userManager.GetUserAsync(httpContext.User);
    if (user == null)
    {
        return Results.Unauthorized();
    }

    var parts = (model.FullName ?? "").Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    user.FirstName = parts.Length > 0 ? parts[0] : user.FirstName;
    user.LastName = parts.Length > 1 ? parts[1] : user.LastName;
    user.Email = model.Email;
    user.UserName = model.Email;
    user.PhoneNumber = model.Phone;

    var result = await userManager.UpdateAsync(user);
    if (!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            message = "Failed to update profile.",
            errors = result.Errors.Select(e => e.Description)
        });
    }

    return Results.Ok(new { message = "Profile updated." });
});

app.MapGet("/api/admin/users", async (UserManager<ApplicationUser> userManager) =>
{
    var users = await userManager.Users
        .Select(u => new { u.Id, u.Email, u.FirstName, u.LastName })
        .ToListAsync();
    return Results.Ok(users);
});

app.MapGet("/api/admin/users/{userId}/roles", async (string userId, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) =>
{
    var user = await userManager.FindByIdAsync(userId);
    if (user == null)
    {
        return Results.NotFound(new { message = "User not found." });
    }

    var allRoles = await roleManager.Roles.Select(r => r.Name!).ToListAsync();
    var currentRoles = await userManager.GetRolesAsync(user);
    return Results.Ok(new
    {
        userId = user.Id,
        userName = user.UserName,
        currentRole = currentRoles.FirstOrDefault(),
        allRoles
    });
});

app.MapPut("/api/admin/users/{userId}/roles", async (string userId, ManageRolesViewModel model, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) =>
{
    var user = await userManager.FindByIdAsync(userId);
    if (user == null)
    {
        return Results.NotFound(new { message = "User not found." });
    }

    var currentRoles = await userManager.GetRolesAsync(user);
    if (currentRoles.Count > 0)
    {
        await userManager.RemoveFromRolesAsync(user, currentRoles);
    }

    if (!string.IsNullOrWhiteSpace(model.SelectedRole) && await roleManager.RoleExistsAsync(model.SelectedRole))
    {
        await userManager.AddToRoleAsync(user, model.SelectedRole);
    }

    return Results.Ok(new { message = "Role updated." });
});

app.MapHub<rc_tutors.Signal.ChatHub>("/chathub");

app.Run();
