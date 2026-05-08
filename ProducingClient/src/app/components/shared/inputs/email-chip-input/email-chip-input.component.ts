import { CommonModule } from '@angular/common';
import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-email-chip-input',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './email-chip-input.component.html',
  styleUrl: './email-chip-input.component.css'
})
export class EmailChipInputComponent {
  @Input() chips: string[] = [];
  @Output() chipsChange = new EventEmitter<string[]>();
  @Input() placeholder = 'Add email…';

  @ViewChild('input') inputRef!: ElementRef<HTMLInputElement>;

  rawInput = '';

  focusInput(): void {
    this.inputRef?.nativeElement.focus();
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' || event.key === 'Tab' || event.key === ',') {
      event.preventDefault();
      this.tryCommit();
    } else if (event.key === 'Backspace' && !this.rawInput && this.chips.length > 0) {
      this.removeChip(this.chips.length - 1);
    }
  }

  onBlur(): void {
    this.tryCommit();
  }

  onPaste(event: ClipboardEvent): void {
    event.preventDefault();
    const text = event.clipboardData?.getData('text') ?? '';
    const parsed = text.split(/[,;\s]+/).map(e => e.trim()).filter(e => this.isValidEmail(e) && !this.chips.includes(e));
    if (parsed.length > 0) {
      this.chips = [...this.chips, ...parsed];
      this.chipsChange.emit(this.chips);
    }
    this.rawInput = '';
  }

  tryCommit(): void {
    const parts = this.rawInput.split(/[,;]+/).map(e => e.trim()).filter(e => e.length > 0);
    const valid = parts.filter(e => this.isValidEmail(e) && !this.chips.includes(e));
    if (valid.length > 0) {
      this.chips = [...this.chips, ...valid];
      this.chipsChange.emit(this.chips);
    }
    this.rawInput = '';
  }

  removeChip(index: number): void {
    this.chips = this.chips.filter((_, i) => i !== index);
    this.chipsChange.emit(this.chips);
  }

  private isValidEmail(email: string): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
  }
}
