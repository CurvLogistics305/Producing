export interface CreateOrderPhytoCertificateDto {
  orderId: number;
  updatedById: string;

  // Phytosanitary Certificate
  inspectionDate?: string | null;
  inspectionTime?: string | null;
  transportMethod?: string | null;
  loadingPort?: string | null;
  countryOfDest?: string | null;
  portOfEntry?: string | null;
  inspectionCo?: string | null;
  commentsAndCustomDescription?: string | null;

  // Customs Certificate
  origin?: string | null;
  fda?: string | null;
  exportCarrier?: string | null;
  flightNumber?: string | null;
  irsNumber?: string | null;
  portOfEntryCustoms?: string | null;
  customs?: string | null;
}
