import { DatePipe, DecimalPipe, KeyValuePipe, NgFor, NgIf } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ReportResultDto } from 'src/DTOs/reports/reportContracts/report-definition.model';
import { ReportService } from 'src/services/components/reports/report.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { saveAs } from 'file-saver';
import { ReportParameterFormComponent } from './report-parameter-form/report-parameter-form.component';
import { ReportParameter } from 'src/DTOs/reports/reportContracts/reportParameter';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-report-view',
  standalone: true,
  imports: [NgFor, NgIf, DatePipe, KeyValuePipe, DecimalPipe, ReportParameterFormComponent],
  templateUrl: './report-view.component.html',
  styleUrl: './report-view.component.css'
})
export class ReportViewComponent {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private reportService = inject(ReportService);
  private fileService = inject(FileService);
  private userService = inject(UserService);

  result?: ReportResultDto;
  parameters: ReportParameter[] = [];
  isLoading = false;
  error?: string;
  reportId!: number;

  ngOnInit() {
    this.reportId = Number(this.route.snapshot.paramMap.get('id'));
    if (this.reportId) {
      this.loadParameters(this.reportId);
    }
  }

  openBuilder(id?: number) {
    const reportId = id ?? this.reportId;

    if (!reportId) return;

    this.router.navigate(['/reports/builder', reportId]);
  }

  /** 🔹 Fetch available parameters for this report */
  loadParameters(id: number) {
    this.reportService.getParameters(id).subscribe({
      next: (params) => (this.parameters = params),
      error: (err) => console.error('Failed to load parameters', err),
    });
  }

  /** 🔹 Run the report with provided runtime parameters */
  runReport(runtimeParams: Record<string, any>) {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) return;

    this.isLoading = true;
    this.error = undefined;

    const userId = this.userService.currentUserValue?.userId ?? 'system';

    this.reportService.execute(id, runtimeParams, userId).subscribe({
      next: (res) => {
        this.result = res;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Execute failed', err);
        // show more helpful message if server returned details
        this.error = err?.error?.message ?? 'Failed to run report.';
        this.isLoading = false;
      }
    });
  }

  /** 🔹 Download exported file (CSV, PDF, etc.) */
  downloadCsv() {
    if (!this.result?.fileId) return;
    this.fileService.downloadFile(this.result.fileId).subscribe({
      next: (blob) => {
        const suggestedFileName = this.result?.fileName ?? `report-${this.result?.reportId ?? '0'}.csv`;
        saveAs(blob, suggestedFileName);
      },
      error: (err) => {
        console.error('Failed to download file', err);
        this.error = 'Failed to download report file.';
      }
    });
  }
}

// downloadCsv() {
//   if (!this.result?.fileId) return;
//   this.fileService.downloadFile(this.result.fileId).subscribe({
//     next: (blob) => saveAs(blob, this.result?.fileName ?? 'report.csv'),
//     error: (err) => console.error('Failed to download CSV', err),
//   });
// }

// runReport(runtimeParams: Record<string, any>) {
//   const id = Number(this.route.snapshot.paramMap.get('id'));
//   this.isLoading = true;
//   this.error = undefined;

//   const userId = this.userService.currentUserValue?.userId!;

//   this.reportService.execute(id,
//     runtimeParams,
//     userId).subscribe({
//       next: (res) => {
//         this.result = res;
//         this.isLoading = false;
//       },
//       error: (err) => {
//         console.error(err);
//         this.error = 'Failed to run report.';
//         this.isLoading = false;
//       },
//     });
// }