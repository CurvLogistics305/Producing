export interface CanadianConfirmationTemplateDataDto {
    // ------------------ 1. Vendor (Static) ------------------
    vendorName: string;
    vendorAddress: string;

    // ------------------ 2. Purchaser (Backend) ---------------
    purchaserName: string;
    purchaserAddress: string;

    // ------------------ 3. Exporter (UI-only) ----------------
    exporterName: string;
    exporterAddress: string;

    // ------------------ 4. Consignee (UI-only) ---------------
    consigneeName: string;
    consigneeAddress: string;

    // ------------------ 5(a–d) Transport ---------------------
    carrierName: string;
    placeOfDirectShipmentToCanada: string;
    conveyanceIdentificationNo: string;
    transportationMode: string;

    // ------------------ 6(a–b) Dates -------------------------
    dateDirectShipmentToCanada: string;
    datePurchased: string;

    // ------------------ 7. Country of Transhipment -----------
    countryOfTranshipment: string;

    // ------------------ 8. How Sold --------------------------
    howSold: string;

    // ------------------ 9. Sale Made -------------------------
    saleMade: string;

    // ------------------ 10. Currency -------------------------
    currencyOfSettlement: string;

    // ------------------ 11–17 Items --------------------------
    items: CanadianConfirmationItemDto[];

    totalNetWeight: number;
    totalGrossWeight: number;
    totalCostAllCommodities: number;

    // ------------------ 18–19 References ---------------------
    purchaserOrderNumber: string;
    commercialInvoiceNumber: string;

    // ------------------ 22 Special Charges -------------------
    brokerage: number;
    palletCount: number;
    palletsCharge: number;
    airBagsCharge: number;
    coolingCharge: number;
    iceCharge: number;
    miscellaneousCharge: number;
    gassingCharge: number;
    inspectionCharge: number;
    tectrolCharge: number;
    recorderCharge: number;

    cfiaOrDrcNumber: string;
    inspectOrComment: string;
    spinachStatement: string;
    recorderNumber: string;

    brokerageToBePaidTo: string;

    // ------------------ 23–26 Footer -------------------------
    dateOfDeliveryIfDeliveredSale: string;

    // Section 24
    transportFromAmount: number;
    transportFromIncludedIn21: boolean;
    transportFromNotIncludedIn21: boolean;

    // Section 25
    transportToAmount: number;
    transportToIncludedIn21: boolean;
    transportToNotIncludedIn21: boolean;

    // Section 26 – Cross-over
    crossOverAmount: number;
    crossOverIncludedIn21: boolean;
    crossOverNotIncludedIn21: boolean;

    // ------------------ 27 Signature --------------------------
    representing: string;
}

export interface CanadianConfirmationItemDto {
    harmonizedCode: string;
    specification: string;
    countryOfOrigin: string;
    netWeight: number;
    numberOfPackages: number;
    pricePerPackage: number;
    totalCost: number;
}