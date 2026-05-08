namespace ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.DTOs
{
    public class CanadianConfirmationTemplateDataDto
    {
        // ------------------ 1. Vendor (Static) ------------------
        public string VendorName { get; set; } = "Producing Inc.";
        public string VendorAddress { get; set; } = "10720 Caribbean Blvd #400\nCutler Bay, FL 33189";

        // ------------------ 2. Purchaser (Backend) ---------------
        public string PurchaserName { get; set; } = string.Empty;
        public string PurchaserAddress { get; set; } = string.Empty;

        // ------------------ 3. Exporter (UI-only) ----------------
        public string ExporterName { get; set; } = string.Empty;
        public string ExporterAddress { get; set; } = string.Empty;

        // ------------------ 4. Consignee (UI-only) ---------------
        public string ConsigneeName { get; set; } = string.Empty;
        public string ConsigneeAddress { get; set; } = string.Empty;

        // ------------------ 5(a–d) Transport ---------------------
        public string CarrierName { get; set; } = string.Empty;                  // Prefilled but editable
        public string PlaceOfDirectShipmentToCanada { get; set; } = string.Empty; // UI
        public string ConveyanceIdentificationNo { get; set; } = string.Empty;     // UI
        public string TransportationMode { get; set; } = string.Empty;            // UI

        // ------------------ 6(a–b) Dates -------------------------
        public string DateDirectShipmentToCanada { get; set; } = string.Empty;   // UI
        public string DatePurchased { get; set; } = string.Empty;                // Backend

        // ------------------ 7. Country of Transhipment -----------
        public string CountryOfTranshipment { get; set; } = string.Empty;

        // ------------------ 8. How Sold --------------------------
        public string HowSold { get; set; } = string.Empty;   // UI

        // ------------------ 9. Sale Made -------------------------
        public string SaleMade { get; set; } = string.Empty;  // Backend-prefill, UI-editable

        // ------------------ 10. Currency -------------------------
        public string CurrencyOfSettlement { get; set; } = "U.S. Dollars";

        // ------------------ 11–17 Items --------------------------
        public List<CanadianConfirmationItemDto> Items { get; set; } = new();

        public decimal TotalNetWeight { get; set; }           // Backend
        public decimal TotalGrossWeight { get; set; }         // UI-only
        public decimal TotalCostAllCommodities { get; set; }  // Backend

        // ------------------ 18–19 References ---------------------
        public string PurchaserOrderNumber { get; set; } = string.Empty;
        public string CommercialInvoiceNumber { get; set; } = string.Empty;

        // ------------------ 22 Special Charges -------------------
        public decimal Brokerage { get; set; }
        public decimal PalletCount { get; set; }
        public decimal PalletsCharge { get; set; }
        public decimal AirBagsCharge { get; set; }
        public decimal CoolingCharge { get; set; }
        public decimal IceCharge { get; set; }
        public decimal MiscellaneousCharge { get; set; }
        public decimal GassingCharge { get; set; }
        public decimal InspectionCharge { get; set; }
        public decimal TectrolCharge { get; set; }
        public decimal RecorderCharge { get; set; }

        public string CfiaOrDrcNumber { get; set; } = string.Empty;
        public string InspectOrComment { get; set; } = string.Empty;
        public string SpinachStatement { get; set; } = string.Empty;
        public string RecorderNumber { get; set; } = string.Empty;

        public string BrokerageToBePaidTo { get; set; } = "Producing Inc."; // static

        // ------------------ 23–26 Footer -------------------------
        public string DateOfDeliveryIfDeliveredSale { get; set; } = string.Empty;

        // Section 24
        public decimal TransportFromAmount { get; set; }
        public bool TransportFromIncludedIn21 { get; set; }
        public bool TransportFromNotIncludedIn21 { get; set; }

        // Section 25
        public decimal TransportToAmount { get; set; }
        public bool TransportToIncludedIn21 { get; set; }
        public bool TransportToNotIncludedIn21 { get; set; }

        // Section 26 – Cross-over
        public decimal CrossOverAmount { get; set; }
        public bool CrossOverIncludedIn21 { get; set; }
        public bool CrossOverNotIncludedIn21 { get; set; }

        // ------------------ 27 Signature --------------------------
        public string Representing { get; set; } = "Producing Inc."; // printed only, no signature stored
    }

    public class CanadianConfirmationItemDto
    {
        public string HarmonizedCode { get; set; } = string.Empty;  // UI
        public string Specification { get; set; } = string.Empty;   // Product.Name
        public string CountryOfOrigin { get; set; } = string.Empty; // Product.Country
        public decimal NetWeight { get; set; }                      // Backend
        public int NumberOfPackages { get; set; }                   // Backend
        public decimal PricePerPackage { get; set; }                // Backend
        public decimal TotalCost { get; set; }                      // Backend
    }
}
