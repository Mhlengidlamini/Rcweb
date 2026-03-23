import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ApiService, AiChatResponse } from '../../services/api.service';

type ChatRole = 'user' | 'assistant';

interface ChatMessage {
  role: ChatRole;
  text: string;
}

@Component({
  selector: 'app-ai-chat',
  templateUrl: './ai-chat.component.html',
  styleUrls: ['./ai-chat.component.scss']
})
export class AiChatComponent {
  readonly messages: ChatMessage[] = [];
  loading = false;

  form = this.fb.group({
    message: ['', [Validators.required, Validators.minLength(2)]]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly api: ApiService
  ) {}

  submit(): void {
    if (this.form.invalid || this.loading) return;

    const message = (this.form.getRawValue().message ?? '').trim();
    if (!message) return;

    this.messages.push({ role: 'user', text: message });
    this.form.reset();
    this.loading = true;

    this.api.aiChat(message).subscribe({
      next: (res: AiChatResponse) => {
        this.messages.push({ role: 'assistant', text: res.reply });
        this.loading = false;
      },
      error: () => {
        this.messages.push({ role: 'assistant', text: 'AI is unavailable right now. Please try again.' });
        this.loading = false;
      }
    });
  }
}

