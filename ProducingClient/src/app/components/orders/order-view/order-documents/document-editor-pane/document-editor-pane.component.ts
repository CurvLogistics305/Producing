import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { BolGeneratorComponent } from 'src/app/components/documents/template-generators/bol-generator/bol-generator.component';
import { BuyerConfirmationGeneratorComponent } from 'src/app/components/documents/template-generators/buyer-confirmation-generator/buyer-confirmation-generator.component';
import { CanadianConfirmationGeneratorComponent } from 'src/app/components/documents/template-generators/canadian-confirmation-generator/canadian-confirmation-generator.component';
import { DeliveryConfirmationGeneratorComponent } from 'src/app/components/documents/template-generators/delivery-confirmation-generator/delivery-confirmation-generator.component';
import { FileJacketGeneratorComponent } from 'src/app/components/documents/template-generators/file-jacket-generator/file-jacket-generator.component';
import { InvoiceGeneratorComponent } from 'src/app/components/documents/template-generators/invoice-generator/invoice-generator.component';
import { PassingGeneratorComponent } from 'src/app/components/documents/template-generators/passing-generator/passing-generator.component';
import { ShipperConfirmationGeneratorComponent } from 'src/app/components/documents/template-generators/shipper-confirmation-generator/shipper-confirmation-generator.component';
import { TruckManifestGeneratorComponent } from 'src/app/components/documents/template-generators/truck-manifest-generator/truck-manifest-generator.component';
import { DocumentMode } from 'src/app/components/shared/types/document-mode.type';

@Component({
  selector: 'app-document-editor-pane',
  standalone: true,
  imports: [
    CommonModule,
    BolGeneratorComponent,
    InvoiceGeneratorComponent,
    PassingGeneratorComponent,
    ShipperConfirmationGeneratorComponent,
    TruckManifestGeneratorComponent,
    BuyerConfirmationGeneratorComponent,
    DeliveryConfirmationGeneratorComponent,
    CanadianConfirmationGeneratorComponent,
    FileJacketGeneratorComponent,
  ],
  templateUrl: './document-editor-pane.component.html',
  styleUrl: './document-editor-pane.component.css'
})
export class DocumentEditorPaneComponent {
  @Input() mode: DocumentMode | null = null;
  @Input() orderId!: number;

  /** Whatever prefill model the parent passes for the active mode */
  @Input() prefill: any;

  @Output() cancel = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  onCancel() {
    this.cancel.emit();
  }

  onGenerated() {
    this.generated.emit();
  }
}
