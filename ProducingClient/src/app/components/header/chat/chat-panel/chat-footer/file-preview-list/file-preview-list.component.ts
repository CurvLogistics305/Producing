import { NgFor, NgIf } from '@angular/common';
import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnChanges,
} from '@angular/core';
import { FilePreviewService } from 'src/services/shared/file-preview.service';

@Component({
  imports: [NgIf, NgFor],
  standalone: true,
  selector: 'app-file-preview-list',
  templateUrl: './file-preview-list.component.html',
  styleUrls: ['./file-preview-list.component.css'],
})
export class FilePreviewListComponent implements OnInit, OnChanges {
  @Input() files: File[] = [];
  @Output() removeFile = new EventEmitter<File>();
  previews: { [key: string]: string } = {};

  constructor(private filePreviewService: FilePreviewService) {}

  ngOnInit() {
    this.generatePreviews();
  }

  ngOnChanges() {
    this.generatePreviews();
  }

  generatePreviews() {
    this.files.forEach((file) => {
      if (!this.previews[file.name]) {
        if (file.type.startsWith('image/')) {
          this.filePreviewService.createImagePreview(file).then((preview) => {
            this.previews[file.name] = preview;
          });
        } else {
          this.previews[file.name] = '../../../../assets/icons/paper-icon.png'; // Provide a default path or icon for non-image files
        }
      }
    });
  }

  isImage(file: File): boolean {
    return file.type.startsWith('image/');
  }

  onRemoveFile(file: File) {
    delete this.previews[file.name];
    this.removeFile.emit(file);
  }
}
