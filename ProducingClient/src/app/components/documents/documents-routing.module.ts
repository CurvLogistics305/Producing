import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DocumentsComponent } from './documents.component';
import { DocumentEditorComponent } from './document-editor/document-editor.component';
import { DocumentTemplatesComponent } from './document-templates/document-templates.component';
import { DocumentViewerComponent } from './document-viewer/document-viewer.component';
import { DocumentInstancesComponent } from './document-instances/document-instances.component';
import { CreateDocumentTemplateComponent } from './document-templates/create-document-template/create-document-template.component';
import { CreateDocumentComponent } from './create-document/create-document.component';
import { DocumentDetailComponent } from './document-detail/document-detail.component';

const routes: Routes = [
  {
    path: '',
    component: DocumentsComponent // LIST PAGE
  },
  {
    path: 'templates',
    component: DocumentTemplatesComponent
  },
  {
    path: 'templates/create',
    component: CreateDocumentTemplateComponent
  },
  { path: 'create', component: CreateDocumentComponent },
  { path: 'view/:documentId', component: DocumentDetailComponent },
  { path: 'edit/:documentId', component: DocumentDetailComponent },
  {
    path: 'editor/:templateId',
    component: DocumentEditorComponent
  },
  {
    path: 'instances',
    component: DocumentInstancesComponent
  },
  {
    path: 'viewer/:fileId',
    component: DocumentViewerComponent
  }

  // {
  //   path: '',
  //   component: DocumentsComponent,
  //   children: [
  //     { path: '', redirectTo: 'templates', pathMatch: 'full' },
  //     { path: 'templates', component: DocumentTemplatesComponent },
  //     { path: 'templates/create', component: CreateDocumentTemplateComponent },
  //     { path: 'editor/:templateId', component: DocumentEditorComponent },
  //     { path: 'instances', component: DocumentInstancesComponent },
  //     { path: 'viewer/:fileId', component: DocumentViewerComponent },
  //   ],
  // },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class DocumentsRoutingModule { }
