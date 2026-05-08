import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { CreateReportDto } from 'src/DTOs/reports/createReportDto';
import { ReportService } from 'src/services/components/reports/report.service';

@Component({
  selector: 'app-report-create',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './report-create.component.html',
  styleUrl: './report-create.component.css',
  standalone: true
})
export class ReportCreateComponent {
  isSaving = false;
  error?: string;

  reportDto: CreateReportDto = {
    name: '',
    category: '',
    description: '',
    dataSource: '',
    dataSourceType: '',
    outputType: '',
    isActive: true
  }

  constructor(
    private reportService: ReportService,
    private toastr: ToastrService,
    private router: Router
  ) { }

  onSubmit() {
    this.isSaving = true;
    // const dto = this.form.value as CreateReportDto;

    this.reportService.createReport(this.reportDto).subscribe({
      next: (created) => {
        this.toastr.success('Report created!');
        this.isSaving = false;
        //Go to builder, not list
        this.router.navigate(['/reports/builder', created.reportId]);
      },
      error: (err) => {
        console.error(err);
        this.error = err.message || 'Failed to create report.';
        this.isSaving = false;
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/reports']);
  }
}