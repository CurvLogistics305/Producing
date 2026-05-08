import { CommonModule, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ReportParameter } from 'src/DTOs/reports/reportContracts/reportParameter';

@Component({
  selector: 'app-report-parameter-form',
  imports: [FormsModule, CommonModule, NgIf],
  templateUrl: './report-parameter-form.component.html',
  styleUrl: './report-parameter-form.component.css'
})
export class ReportParameterFormComponent {
  @Input() parameters: ReportParameter[] = [];
  @Output() run = new EventEmitter<Record<string, any>>();

  runtime: Record<string, any> = {};

  onRun() {
    // convert the field/operator to the expected runtimeParams
    const params: Record<string, any> = {};

    for (const p of this.parameters) {
      if (p.operator === 'between') {
        params[`${p.name}:from`] = this.runtime[`${p.name}:from`];
        params[`${p.name}:to`] = this.runtime[`${p.name}:to`];
      } else {
        params[p.name] = this.runtime[p.name];
      }
    }

    this.run.emit(params);
  }
}