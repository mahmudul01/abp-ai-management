import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, RestService } from '@abp/ng.core';

@Component({
  selector: 'app-ai-assistant',
  templateUrl: './ai-assistant.component.html',
  styleUrls: ['./ai-assistant.component.scss'],
  imports: [CommonModule, FormsModule, LocalizationPipe],
})
export class AiAssistantComponent {
  private readonly rest = inject(RestService);

  message = '';
  reply = '';
  loading = false;
  error: string | null = null;

  send(): void {
    this.loading = true;
    this.error = null;
    this.rest
      .request<{ message: string }, { reply: string }>(
        {
          method: 'POST',
          url: '/api/app/ai-assistant/chat',
          body: { message: this.message },
        },
        { apiName: 'Default' },
      )
      .subscribe({
        next: res => {
          this.reply = res.reply;
          this.loading = false;
        },
        error: err => {
          this.error =
            err?.error?.error?.message ?? err?.message ?? 'Request failed';
          this.loading = false;
        },
      });
  }
}
