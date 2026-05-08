using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Services;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Services;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Services;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Services;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.Services;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.Services;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.DTOs;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Services;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents;
using System.Text.Json;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Documents
{
    #region NOTE FOR FUTURE MERGE/UPDATE UTILITY
//    📌 DOCUMENT DATA MERGE / UPDATE UTILITY — Developer Notes
//🎯 Purpose

//Whenever a document generator runs:

//The Builder provides system/default values(Order, Customer, Transport…).

//The User edits data in the UI(Terms, FileNumber, Comments, etc.).

//The system should merge UI values back into the Builder’s output
//without breaking defaults,
//without rewriting the builder,
//without relying on 20 different “special cases.”

//Eventually, this merged result should also allow us to update the Order, if desired.

//🧠 High-Level Idea

//We introduce a small utility:

//MergedDto = Merge(UserInputDto, BuilderDefaultDto)


//Where the rules are:

//If the user changed something → use user value

//If user left it empty → keep builder/system default

//Do NOT lose backend-calculated fields (Totals, Extensions, etc.)

//Do NOT mutate the builder

//Optionally: persist back to Order or related entities

//This is extremely similar to a JSON patch merge or a partial update pattern.

//🧩 Pseudo-Code Template
//function MergeDocumentData(userDto, builderDto):

//    merged = new Dto()

//    for each property P in builderDto:

//        if userDto.hasValue(P):
//            merged.P = userDto.P   // user override wins
//        else:
//            merged.P = builderDto.P // fallback to system/default
    
//    return merged

//📌 "hasValue" Rules

//Define what counts as a “real” override:

//function hasValue(value):
//    return value != null
//        and value != ""
//        and value != default
//        and value is not an empty array

//🧱 Handling Complex Objects (Items, Address, Transport)
//if property is a simple scalar (string, number, date):
//    apply normal override logic

//if property is a complex nested object:
//    recursively merge it (Merge(user.child, builder.child))

//if property is a list(items[]):
//    - match by index OR PickupNumber
//    - merge each item recursively

//🏷️ Optional: Persist Back To System

//Later, if the business decides that document edits should update System Order fields:

//function ApplyMergedToOrder(mergedDto, order):
//    if mergedDto.Terms != order.PaymentTerms:
//         order.PaymentTerms = mergedDto.Terms

//    if mergedDto.VehicleNumber != order.Transportation.VehicleNumber:
//         order.Transportation.VehicleNumber = mergedDto.VehicleNumber

//    ...etc.


//This creates a controlled flow instead of writing random updates all over.

//📦 Using dataJson — When & Why

//dataJson is perfect for:

//👍 1. Versioned Storage

//Store the exact state of the document at the moment of creation.
//This makes documents reproducible.

//👍 2. Later Editing / Re-Generating

//If user wants to edit an already generated doc:

//Load stored dataJson

//Merge with new builder defaults

//Allow editing again

//👍 3. Persisting “non-domain” fields

//Fields that do not belong in Order(like Comments, FileNumber…)
//can still be stored inside dataJson only, not in the DB.

//🧠 Why Not Use dataJson For Everything?

//Because:

//It mixes domain data with document-only data

//It becomes “another database inside a single field”

//No validation

//No constraints

//No type guarantees

//Use it strategically, not for primary data storage.

//🗂️ Recommended Future Architecture (simple)
//Builder → provides System/Order defaults

//UI → edits user-friendly fields

//MergeUtility → blends UI and System data into a final Dto

//DocumentService → generates PDF using merged dto

//DataJson → stores final result for history/re-generation

//(Optional)
//DomainUpdater → writes back to Order if configured

//🧩 Notes To Future Lorik

//Do NOT modify builders to support UI overrides.
//Builders produce ONLY default/system data.

//All user-overrides must remain outside the builder.

//Merge utility is the real “smart layer”.

//Always store the final merged dto in dataJson.

//When implementing edits later, merge → then re-render.
    #endregion
    public class DocumentInstanceService(
        IDocumentInstanceRepository documentInstanceRepository,
        IDocumentTemplateRepository documentTemplateRepository,
        IFileService fileService,

        IInvoiceDocumentService invoiceDocumentService,
        IInvoiceDataBuilder invoiceDataBuilder,

        IBillOfLadingDocumentService billOfLadingDocumentService,
        IBillOfLadingDataBuilder billOfLadingDataBuilder,

        IPassingDocumentService passingDocumentService,
        IPassingDocumentDataBuilder passingDocumentDataBuilder,

        IBuyerConfirmationDocumentService buyerConfirmationDocumentService,
        IBuyerConfirmationDataBuilder buyerConfirmationDataBuilder,

        ICanadianConfirmationDocumentService canadianConfirmationDocumentService,
        ICanadianConfirmationDataBuilder canadianConfirmationDataBuilder,

        IDeliveryConfirmationDocumentService deliveryConfirmationDocumentService,
        IDeliveryConfirmationDataBuilder deliveryConfirmationDataBuilder,

        IFileJacketDocumentService fileJacketDocumentService,
        IFileJacketDataBuilder fileJacketDataBuilder,

        IShipperConfirmationDocumentService shipperConfirmationDocumentService,
        IShipperConfirmationDataBuilder shipperConfirmationDataBuilder,

        ITruckManifestDocumentService truckManifestDocumentService,
        ITruckManifestDataBuilder truckManifestDataBuilder,

        ICustomerCreditApplicationDocumentService customerCreditApplicationDocumentService,
        ICustomerCreditApplicationBuilder customerCreditApplicationBuilder,

        ICustomerCreditAchDocumentService customerCreditAchDocumentService,
        ICustomerCreditAchBuilder customerCreditAchBuilder,

        ApplicationDbContext context) : IDocumentInstanceService
    {
        private readonly IDocumentInstanceRepository _documentInstanceRepository = documentInstanceRepository;
        private readonly IDocumentTemplateRepository _documentTemplateRepository = documentTemplateRepository;
        private readonly IFileService _fileService = fileService;


        private readonly IInvoiceDocumentService _invoiceDocumentService = invoiceDocumentService;
        private readonly IInvoiceDataBuilder _invoiceDataBuilder = invoiceDataBuilder;

        private readonly IBillOfLadingDocumentService _billOfLadingDocumentService = billOfLadingDocumentService;
        private readonly IBillOfLadingDataBuilder _billOfLadingDataBuilder = billOfLadingDataBuilder;

        private readonly IPassingDocumentService _passingDocumentService = passingDocumentService;
        private readonly IPassingDocumentDataBuilder _passingDocumentDataBuilder = passingDocumentDataBuilder;

        private readonly IBuyerConfirmationDocumentService _buyerConfirmationDocumentService = buyerConfirmationDocumentService;
        private readonly IBuyerConfirmationDataBuilder _buyerConfirmationDataBuilder = buyerConfirmationDataBuilder;

        private readonly ICanadianConfirmationDocumentService _canadianConfirmationDocumentService = canadianConfirmationDocumentService;
        private readonly ICanadianConfirmationDataBuilder _canadianConfirmationDataBuilder = canadianConfirmationDataBuilder;

        private readonly IDeliveryConfirmationDocumentService _deliveryConfirmationDocumentService = deliveryConfirmationDocumentService;
        private readonly IDeliveryConfirmationDataBuilder _deliveryConfirmationDataBuilder = deliveryConfirmationDataBuilder;

        private readonly IFileJacketDocumentService _fileJacketDocumentService = fileJacketDocumentService;
        private readonly IFileJacketDataBuilder _fileJacketDataBuilder = fileJacketDataBuilder;

        private readonly IShipperConfirmationDocumentService _shipperConfirmationDocumentService = shipperConfirmationDocumentService;
        private readonly IShipperConfirmationDataBuilder _shipperConfirmationDataBuilder = shipperConfirmationDataBuilder;

        private readonly ITruckManifestDocumentService _truckManifestDocumentService = truckManifestDocumentService;
        private readonly ITruckManifestDataBuilder _truckManifestDataBuilder = truckManifestDataBuilder;

        ICustomerCreditApplicationDocumentService _customerCreditApplicationDocumentService = customerCreditApplicationDocumentService;
        ICustomerCreditApplicationBuilder _customerCreditApplicationBuilder = customerCreditApplicationBuilder;

        ICustomerCreditAchDocumentService _customerCreditAchDocumentService = customerCreditAchDocumentService;
        ICustomerCreditAchBuilder _customerCreditAchBuilder = customerCreditAchBuilder;

        private readonly ApplicationDbContext _context = context;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        //NOTE: REFACTOR LATER USING:
        //private async Task<T> ResolveDataAsync<T>(
        //    int? orderId,
        //    string? dataJson,
        //    Func<int, Task<T>> builder)
        //{
        //    if (orderId != null && string.IsNullOrWhiteSpace(dataJson))
        //        return await builder(orderId.Value);

        //    return JsonSerializer.Deserialize<T>(dataJson!, _jsonOptions)
        //           ?? throw new Exception($"Invalid {typeof(T).Name}");
        //}

        public async Task<byte[]> GeneratePdfFromTemplateAsync(CreateDocumentInstanceDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new Exception("Document title is required.");

            switch (dto.Mode)
            {
                // ------------------ BILL OF LADING ------------------
                case "bol":
                    {
                        BillOfLadingTemplateDataDto data;

                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            data = await _billOfLadingDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            data = JsonSerializer.Deserialize<BillOfLadingTemplateDataDto>(
                                dto.DataJson, _jsonOptions)
                                ?? throw new Exception("Invalid BOL data model");
                        
                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _billOfLadingDocumentService.GenerateBOLAsync(data);
                    }

                // ----------------------- INVOICE -----------------------
                case "invoice":
                    {
                        InvoiceTemplateDataDto data;

                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            data = await _invoiceDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            data = JsonSerializer.Deserialize<InvoiceTemplateDataDto>(
                                dto.DataJson, _jsonOptions)
                                ?? throw new Exception("Invalid Invoice data model");
                        
                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _invoiceDocumentService.GenerateInvoiceAsync(data);
                    }

                // ----------------------- PASSING -----------------------
                case "passing":
                    {
                        PassingTemplateDataDto data;

                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            data = await _passingDocumentDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            data = JsonSerializer.Deserialize<PassingTemplateDataDto>(dto.DataJson, _jsonOptions)
                                   ?? throw new Exception("Invalid Passing data model");

                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _passingDocumentService.GeneratePassingAsync(data);
                    }

                // ---------------- BUYER CONFIRMATION -------------------
                case "buyerConfirmation":
                    {
                        BuyerConfirmationTemplateDataDto data;

                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            data = await _buyerConfirmationDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            data = JsonSerializer.Deserialize<BuyerConfirmationTemplateDataDto>(dto.DataJson, _jsonOptions)
                                   ?? throw new Exception("Invalid Buyer Confirmation data model");

                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _buyerConfirmationDocumentService.GenerateBuyerConfirmationAsync(data);
                    }

                // ---------------- CANADIAN CONFIRMATION -----------------
                case "canadianConfirmation":
                    {
                        CanadianConfirmationTemplateDataDto data;

                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            // First time opening the document → use builder defaults
                            data = await _canadianConfirmationDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            // UI edited version → use user-modified JSON
                            data = JsonSerializer.Deserialize<CanadianConfirmationTemplateDataDto>(dto.DataJson, _jsonOptions)
                                   ?? throw new Exception("Invalid Canadian Confirmation data model");

                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _canadianConfirmationDocumentService.GenerateCanadianConfirmationAsync(data);
                    }

                // ---------------- DELIVERY CONFIRMATION -----------------
                case "deliveryConfirmation":
                    {
                        DeliveryConfirmationTemplateDataDto data;

                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            data = await _deliveryConfirmationDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            data = JsonSerializer.Deserialize<DeliveryConfirmationTemplateDataDto>(dto.DataJson, _jsonOptions)
                                   ?? throw new Exception("Invalid Delivery Confirmation data model");

                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _deliveryConfirmationDocumentService.GenerateDeliveryConfirmationAsync(data);
                    }

                // -------------------- FILE JACKET ------------------------
                case "fileJacket":
                    {
                        FileJacketTemplateDataDto data;

                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            data = await _fileJacketDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            data = JsonSerializer.Deserialize<FileJacketTemplateDataDto>(dto.DataJson, _jsonOptions)
                                   ?? throw new Exception("Invalid File Jacket data model");

                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _fileJacketDocumentService.GenerateFileJacketAsync(data);
                    }

                // ------------------- SHIPPER CONFIRMATION ----------------
                case "shipperConfirmation":
                    {
                        ShipperConfirmationTemplateDataDto data;

                        //if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                        //    data = await _shipperConfirmationDataBuilder.BuildAsync(dto.OrderId.Value);
                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            throw new Exception(
                                "Shipper Confirmation must be generated via CreateShipperConfirmationsAsync (multi-vendor flow)."
                            );
                        else
                            data = JsonSerializer.Deserialize<ShipperConfirmationTemplateDataDto>(
                                dto.DataJson, _jsonOptions)
                                ?? throw new Exception("Invalid Shipper Confirmation data model");
                        
                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _shipperConfirmationDocumentService.GenerateShipperConfirmationAsync(data);
                    }

                // --------------------- TRUCK MANIFEST ---------------------
                case "truckManifest":
                    {
                        TruckManifestTemplateDataDto data;

                        // ---------------------
                        if (dto.OrderId != null && string.IsNullOrWhiteSpace(dto.DataJson))
                            data = await _truckManifestDataBuilder.BuildAsync(dto.OrderId.Value);
                        else
                            data = JsonSerializer.Deserialize<TruckManifestTemplateDataDto>(dto.DataJson, _jsonOptions)
                                   ?? throw new Exception("Invalid Truck Manifest data model");

                        dto.DataJson = JsonSerializer.Serialize(data);
                        return await _truckManifestDocumentService.GenerateTruckManifestAsync(data);
                    }
                // --------------------- CUSTOMER CREDIT APPLICATION---------------------
                case "customerCreditApplication":
                    {
                        if (dto.CustomerCreditApplicationId == null)
                            throw new Exception("CustomerCreditApplicationId is required.");

                        var data = await _customerCreditApplicationBuilder
                            .BuildAsync(dto.CustomerCreditApplicationId.Value);

                        dto.DataJson = JsonSerializer.Serialize(data);

                        return await _customerCreditApplicationDocumentService
                            .GenerateCustomerCreditApplicationAsync(data);
                    }
                // --------------------- CUSTOMER CREDIT ACH ---------------------
                case "customerCreditAch":
                    {
                        if (dto.CustomerCreditApplicationId == null)
                            throw new Exception("CustomerCreditApplicationId is required.");

                        // Always build from credit application
                        var data = await _customerCreditAchBuilder
                            .BuildAsync(dto.CustomerCreditApplicationId.Value);

                        // Persist snapshot
                        dto.DataJson = JsonSerializer.Serialize(data);

                        return await _customerCreditAchDocumentService
                            .GenerateCustomerCreditAchAsync(data);
                    }
                // ---------------------- UNSUPPORTED -----------------------
                default:
                    throw new Exception($"Unsupported document type: {dto.Title}");
            }
        }

        public async Task<int> CreateAsync(CreateDocumentInstanceDto dto)
        {
            try
            {
                var pdfBytes = await GeneratePdfFromTemplateAsync(dto);

                var fileName = $"{dto.Title}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
                var savedFile = await _fileService.UploadFileBytes(
                    pdfBytes,
                    fileName,
                    "application/pdf",
                    "Document",
                    dto.UserId ?? "system"
                );

                var instance = new DocumentInstance
                {
                    Title = dto.Title,
                    DataJson = dto.DataJson,
                    FileId = savedFile.FileId,
                    RenderedHtml = null,
                    OrderId = dto.OrderId,
                    ShipmentId = dto.ShipmentId,
                    CustomerId = dto.CustomerId,
                    CustomerCreditApplicationId = dto.CustomerCreditApplicationId,
                    UserId = dto.UserId,
                    Status = "Generated",
                    CreatedDate = DateTime.UtcNow,
                    Mode = dto.Mode
                };

                await _documentInstanceRepository.AddAsync(instance);
                return instance.DocumentInstanceId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DocumentInstanceService] CreateAsync failed: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateAsync(int id, UpdateDocumentInstanceDto dto)
        {
            var instance = await _documentInstanceRepository.GetByIdAsync(id)
                ?? throw new Exception("Instance not found");

            if (!string.IsNullOrWhiteSpace(dto.Title))
                instance.Title = dto.Title;

            if (!string.IsNullOrWhiteSpace(dto.DataJson))
            {
                instance.DataJson = dto.DataJson;

                // Rebuild updated PDF using the same logic
                var pdfBytes = await GeneratePdfFromTemplateAsync(new CreateDocumentInstanceDto
                {
                    Title = instance.Title,
                    DataJson = instance.DataJson,
                    UserId = instance.UserId,
                    Mode = instance.Mode
                });

                var fileName = $"{instance.Title}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
                var updatedFile = await _fileService.UploadFileBytes(
                    pdfBytes,
                    fileName,
                    "application/pdf",
                    "Document",
                    instance.UserId ?? "system"
                );

                instance.FileId = updatedFile.FileId;
            }

            if (!string.IsNullOrWhiteSpace(dto.Status))
                instance.Status = dto.Status;

            await _documentInstanceRepository.UpdateAsync(instance);
        }

        public Task DeleteAsync(int id) => _documentInstanceRepository.DeleteAsync(id);

        public async Task<GetDocumentInstanceDto> GetAsync(int id)
        {
            var instance = await _context.DocumentInstances.Include(i => i.File)
                .FirstOrDefaultAsync(i => i.DocumentInstanceId == id)
                ?? throw new Exception("Instance not found");

            // UPDATE last accessed timestamp
            instance.LastAccessedAt = DateTime.UtcNow;
            await _documentInstanceRepository.UpdateAsync(instance);

            return Map(instance);
        }

        public async Task<PaginatedResult<GetDocumentInstanceDto>> GetInstancesPaginatedAsync(DocumentInstanceQueryParameters parameters)
        {
            return await _documentInstanceRepository.GetInstancesPaginatedAsync(parameters);
        }

        public async Task<List<GetDocumentInstanceDto>> GetByTemplateAsync(int templateId)
        {
            var list = await _documentInstanceRepository.GetByTemplateAsync(templateId);
            return [.. list.Select(Map)];
        }

        public async Task<List<GetDocumentInstanceDto>> GetByOrderAsync(int orderId)
        {
            var list = await _documentInstanceRepository.GetByOrderAsync(orderId);
            return [.. list.Select(Map)];
        }

        public async Task<List<GetDocumentInstanceDto>> GetByCustomerCreditApplicationAsync(
            int creditApplicationId)
        {
            var list = await _documentInstanceRepository
                .GetByCustomerCreditApplicationAsync(creditApplicationId);

            return [.. list.Select(Map)];
        }

        public async Task<string> PreviewHtmlAsync(int templateId, string dataJson)
        {
            // Ignore templateId, using title keywords now
            // For preview, send Title + DataJson from frontend
            var mockDto = new CreateDocumentInstanceDto
            {
                Title = "Invoice Preview", // default fallback
                DataJson = dataJson
            };

            var pdfBytes = await GeneratePdfFromTemplateAsync(mockDto);
            return Convert.ToBase64String(pdfBytes);
        }

        public async Task<Guid> GeneratePdfAsync(int instanceId)
        {
            var inst = await _context.DocumentInstances
                .FirstOrDefaultAsync(i => i.DocumentInstanceId == instanceId)
                ?? throw new Exception("Instance not found");

            var pdfBytes = await GeneratePdfFromTemplateAsync(new CreateDocumentInstanceDto
            {
                Title = inst.Title,
                DataJson = inst.DataJson,
                UserId = inst.UserId,
                Mode = inst.Mode
            });

            var fileName = $"{inst.Title}.pdf";
            var userId = inst.UserId ?? "system";

            var appFile = await _fileService.UploadFileBytes(
                pdfBytes, fileName, "application/pdf", "Document", userId);

            inst.FileId = appFile.FileId;
            inst.Status = "Final";

            await _documentInstanceRepository.UpdateAsync(inst);

            return appFile.FileId;
        }

        //SHIPPER SPECIFIC
        public async Task<List<int>> CreateShipperConfirmationsAsync(CreateShipperConfirmationsRequestDto dto)
        {
            if (dto.Models == null || !dto.Models.Any())
                throw new Exception("No shipper confirmation models provided.");

            var createdIds = new List<int>();

            foreach (var data in dto.Models)
            {
                var json = JsonSerializer.Serialize(data);

                var singleDto = new CreateDocumentInstanceDto
                {
                    Title = $"Shipper Confirmation - {data.VendorName}",
                    DataJson = json,
                    UserId = dto.UserId,
                    OrderId = dto.OrderId,
                    Mode = "shipperConfirmation"
                };

                var id = await CreateAsync(singleDto);
                createdIds.Add(id);
            }

            return createdIds;
        }

        //Unused
        public async Task<string> PreviewPdfAsync(int templateId, string dataJson)
        {
            var data = System.Text.Json.JsonSerializer.Deserialize<InvoiceTemplateDataDto>(dataJson)
                ?? throw new Exception("Invalid data");

            var pdfBytes = await _invoiceDocumentService.GenerateInvoiceAsync(data);
            return Convert.ToBase64String(pdfBytes);
        }

        public async Task<Guid> RegeneratePdfAsync(int instanceId)
        {
            var inst = await _context.DocumentInstances
                .FirstOrDefaultAsync(i => i.DocumentInstanceId == instanceId)
                ?? throw new Exception("Instance not found");

            var pdfBytes = await GeneratePdfFromTemplateAsync(new CreateDocumentInstanceDto
            {
                Title = inst.Title,
                DataJson = inst.DataJson,
                UserId = inst.UserId,
                Mode = inst.Mode
            });

            var fileName = $"{inst.Title}.pdf";

            var appFile = await _fileService.UploadFileBytes(
                pdfBytes, fileName, "application/pdf", "Document", inst.UserId ?? "system");

            inst.FileId = appFile.FileId;
            inst.Status = "Final";
            await _documentInstanceRepository.UpdateAsync(inst);

            return appFile.FileId;
        }

        private static GetDocumentInstanceDto Map(DocumentInstance x) =>
            new()
            {
                DocumentInstanceId = x.DocumentInstanceId,
                //DocumentTemplateId = x.DocumentTemplateId,
                Title = x.Title,
                DataJson = x.DataJson,
                RenderedHtml = x.RenderedHtml,
                FileId = x.FileId,
                FilePath = x.File?.FilePath,
                Status = x.Status,
                OrderId = x.OrderId,
                ShipmentId = x.ShipmentId,
                CustomerId = x.CustomerId,
                CustomerCreditApplicationId = x.CustomerCreditApplicationId,
                UserId = x.UserId,
                Mode = x.Mode,
                LastAccessedAt = x.LastAccessedAt
            };
    }
}

//public async Task<byte[]> GeneratePdfFromTemplateAsyncORIGINAL(CreateDocumentInstanceDto dto)
//{
//    if (string.IsNullOrWhiteSpace(dto.Title))
//        throw new Exception("Document title is required to determine document type.");

//    var titleLower = dto.Title.ToLowerInvariant();

//    // --- Invoice ---
//    if (titleLower.Contains("invoice"))
//    {
//        var dataObj = JsonSerializer.Deserialize<InvoiceTemplateDataDto>(dto.DataJson, _jsonOptions)
//            ?? throw new Exception("Invalid Invoice data model");

//        return await _invoiceDocumentService.GenerateInvoiceAsync(dataObj);
//    }

//    // --- Bill of Lading ---
//    if (titleLower.Contains("bill of lading") || titleLower.Contains("bol"))
//    {
//        var dataObj = JsonSerializer.Deserialize<BillOfLadingTemplateDataDto>(dto.DataJson, _jsonOptions)
//            ?? throw new Exception("Invalid Bill of Lading data model");

//        return await _billOfLadingDocumentService.GenerateBOLAsync(dataObj);
//    }

//    // --- Passing ---
//    if (titleLower.Contains("passing"))
//    {
//        var dataObj = JsonSerializer.Deserialize<PassingTemplateDataDto>(dto.DataJson, _jsonOptions)
//            ?? throw new Exception("Invalid Passing data model");

//        return await _passingDocumentService.GeneratePassingAsync(dataObj);
//    }

//    // --- Fallback ---
//    throw new Exception($"Unsupported document type: {dto.Title}");
//}