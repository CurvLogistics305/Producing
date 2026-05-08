export interface FileJacketTemplateDataDto {
    // ================= HEADER =================
    invoiceNumber: string;
    fileNumber: string;
    workOrderAdjDate: string;

    // ================= PARTIES =================
    soldToName: string;
    soldToAddress: string;

    // ⚠️ Optional now (multi-vendor reality)
    shipToName: string;
    shipToAddress: string;

    // ================= TRANSPORT =================
    transportationCarrier: string;
    freightBilling: string;
    freightRate: string;
    freightType: string;
    shipVia: string;
    poNumber: string;

    vehicleId: string;
    shipDate: string;
    timeOut: string;
    freightMethod: string;
    freightTerms: string;
    salesPerson: string;
    terms: string;

    // ================= CORE CHANGE =================
    vendorGroups: FileJacketVendorGroupDto[];

    // ================= TOTALS =================
    totalRebateFreight: string;
    totalAmount: string;
    grandTotal: string;
    grandTotalAmount: string;

    // ================= FOOTER =================
    printedDate: string;
}

export interface FileJacketVendorGroupDto {
    vendorId?: number;
    vendorName: string;
    vendorAddress: string;

    items: FileJacketItemDto[];

    // keep as string (matches backend + PDF expectations)
    totalQuantity: string;
    totalCost: string;
    totalSaleBkg: string;
    netProfit: string;
}

export interface FileJacketItemDto {
    pickupNumber: string;
    quantity: number;
    description: string;

    rpt: string;

    // ⚠️ IMPORTANT → strings (to match backend + PDF)
    cost: string;
    price: string;

    bkg: string;
    inv: string;
    percentPB: string;
    contract: string;

    totalCost: string;
    totalSaleBkg: string;
    netProfit: string;
}