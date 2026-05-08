using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Core.Services.Mail;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Accounting
{
    public class AccountingService(
        IOrderService orderService,
        IOrderProductService orderProductService,
        ICustomerService customerService,
        IInvoiceService invoiceService,
        IPaymentService paymentService,
        ITransportationService transportationService,
        IShipperConfirmationDataBuilder shipperConfirmationDataBuilder,
        IDocumentInstanceService documentInstanceService,
        IFileService fileService,
        IMailService mailService
    ) : IAccountingService
    {
        private readonly IOrderService _orderService = orderService;
        private readonly IOrderProductService _orderProductService = orderProductService;
        private readonly ICustomerService _customerService = customerService;
        private readonly IInvoiceService _invoiceService = invoiceService; //dont use it
        private readonly IPaymentService _paymentService = paymentService; //dont use it
        private readonly ITransportationService _transportationService = transportationService; //dont use it
        private readonly IShipperConfirmationDataBuilder _shipperConfirmationDataBuilder = shipperConfirmationDataBuilder;
        private readonly IDocumentInstanceService _documentInstanceService = documentInstanceService;
        private readonly IFileService _fileService = fileService;
        private readonly IMailService _mailService = mailService;

        public async Task<AccountingDashboardDto> GetDashboardAsync()
        {
            var receivablesFlat = await _orderProductService.GetReceivablesFlatAsync();
            var payablesFlat = await _orderProductService.GetVendorPayablesFlatAsync();

            return new AccountingDashboardDto
            {
                PendingOrders    = receivablesFlat.Count,
                ReceivablesDue   = receivablesFlat.Sum(x => Math.Max(0, x.TotalAmount - (x.AmountReceived ?? 0m) - (x.ReceivedDiscount ?? 0m))),
                PayablesDue      = payablesFlat.Sum(x => Math.Max(0, x.OriginalAmount - (x.AmountPaid ?? 0m) - (x.Discount ?? 0m))),
                PaidOrdersCount  = receivablesFlat.Count(x => x.IsReceived)
            };
        }

        public async Task<PaginatedResult<AgingCustomerGroupDto>> GetArAgingPaginatedAsync(AgingQueryParameters parameters)
        {
            // A/R Aging: per-order totals (Price * Qty), grouped by BuyerCustomer, outstanding only
            var allFlat = await _orderProductService.GetReceivablesFlatAsync();
            var today = DateTime.UtcNow.Date;

            var filtered = allFlat.Where(x => !x.IsReceived);

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.ToLower();
                filtered = filtered.Where(x => x.BuyerCustomerName.ToLower().Contains(term));
            }

            var groups = filtered
                .GroupBy(x => new { CustomerId = x.BuyerCustomerId ?? 0, x.BuyerCustomerName })
                .Select(g => BuildAgingGroup(
                    customerId: g.Key.CustomerId,
                    groupName: g.Key.BuyerCustomerName,
                    rows: g.Select(x => (
                        OrderId: x.OrderId,
                        PickupNumber: (string?)null,
                        LegacyPO: x.LegacyPO,
                        ShipDate: x.ShipDate,
                        PaymentTerms: x.PaymentTerms,
                        Amount: x.TotalAmount - (x.AmountReceived ?? 0m) - (x.ReceivedDiscount ?? 0m),
                        CustomerPONumber: x.CustomerPONumber
                    )),
                    today: today
                ))
                .OrderBy(g => g.CustomerName)
                .ToList();

            return Paginate(groups, parameters);
        }

        public async Task<PaginatedResult<AgingCustomerGroupDto>> GetApAgingAsync(AgingQueryParameters parameters)
        {
            // A/P Aging: per-line amounts (Cost * Qty), grouped by Vendor, outstanding only
            var allFlat = await _orderProductService.GetVendorPayablesFlatAsync();
            var today = DateTime.UtcNow.Date;

            var filtered = allFlat.Where(x => !x.IsPaid);

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.ToLower();
                filtered = filtered.Where(x => x.VendorName.ToLower().Contains(term));
            }

            var groups = filtered
                .GroupBy(x => new { VendorId = x.VendorId ?? 0, x.VendorName })
                .Select(g => BuildAgingGroup(
                    customerId: g.Key.VendorId,
                    groupName: g.Key.VendorName,
                    rows: g.Select(x => (
                        OrderId: x.OrderId,
                        PickupNumber: x.PickupNumber,
                        LegacyPO: x.DocumentNumber,
                        ShipDate: x.ShipDate,
                        PaymentTerms: x.PaymentTerms,
                        Amount: x.OriginalAmount - (x.AmountPaid ?? 0m) - (x.Discount ?? 0m),
                        CustomerPONumber: (string?)null
                    )),
                    today: today
                ))
                .OrderBy(g => g.CustomerName)
                .ToList();

            return Paginate(groups, parameters);
        }

        private static AgingCustomerGroupDto BuildAgingGroup(
            int customerId,
            string groupName,
            IEnumerable<(int OrderId, string? PickupNumber, int? LegacyPO, DateTime ShipDate, string? PaymentTerms, decimal Amount, string? CustomerPONumber)> rows,
            DateTime today)
        {
            decimal t0_30 = 0, t31_45 = 0, t46_60 = 0, t61_90 = 0, t91 = 0;

            var rowList = rows.Select(x =>
            {
                var termsDays = ParsePaymentTermsDays(x.PaymentTerms);
                var dueDate = x.ShipDate.Date.AddDays(termsDays);
                var daysOld = (today - dueDate).Days;

                var row = new AgingRowDto
                {
                    OrderId = x.OrderId,
                    PickupNumber = x.PickupNumber,
                    LegacyPO = x.LegacyPO,
                    CustomerPONumber = x.CustomerPONumber,
                    ShipDate = x.ShipDate,
                    Amount = x.Amount,
                    DaysOld = daysOld
                };

                if (daysOld <= 30) { row.Bucket_0_30    = x.Amount; t0_30  += x.Amount; }
                else if (daysOld <= 45) { row.Bucket_31_45   = x.Amount; t31_45 += x.Amount; }
                else if (daysOld <= 60) { row.Bucket_46_60   = x.Amount; t46_60 += x.Amount; }
                else if (daysOld <= 90) { row.Bucket_61_90   = x.Amount; t61_90 += x.Amount; }
                else { row.Bucket_91_Plus  = x.Amount; t91    += x.Amount; }

                return row;
            })
            .OrderBy(r => r.ShipDate)
            .ToList();

            return new AgingCustomerGroupDto
            {
                CustomerId = customerId,
                CustomerName = groupName,
                Rows = rowList,
                Total_0_30 = t0_30,
                Total_31_45 = t31_45,
                Total_46_60 = t46_60,
                Total_61_90 = t61_90,
                Total_91_Plus = t91,
                TotalOutstanding = t0_30 + t31_45 + t46_60 + t61_90 + t91
            };
        }

        /// <summary>
        /// Extracts the number of days from a payment terms string.
        /// Handles "NET30", "NET 30", "Net30", "30", "30 Days", etc.
        /// Returns 0 if no number found (due = ship date).
        /// </summary>
        private static int ParsePaymentTermsDays(string? terms)
        {
            if (string.IsNullOrWhiteSpace(terms)) return 0;
            var match = System.Text.RegularExpressions.Regex.Match(terms, @"\d+");
            return match.Success ? int.Parse(match.Value) : 0;
        }

        private static PaginatedResult<AgingCustomerGroupDto> Paginate(List<AgingCustomerGroupDto> groups, AgingQueryParameters parameters)
        {
            return new PaginatedResult<AgingCustomerGroupDto>
            {
                Items = groups
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToList(),
                TotalCount = groups.Count
            };
        }

        public async Task<List<CommissionGroupDto>> GetCommissionsAsync()
        {
            var flat = await _orderProductService.GetCommissionFlatAsync();

            // 1. GROUP BY ORDER
            var orderGroups = flat
                .GroupBy(x => x.OrderId)
                .Select(g =>
                {
                    var first = g.First();

                    var totalSale = g.Sum(x => x.Price * x.Quantity);
                    var totalCost = g.Sum(x => x.Cost * x.Quantity);
                    var profit = totalSale - totalCost;

                    var commissionAmount = profit * (first.CommissionRate / 100m);

                    return new CommissionRowDto
                    {
                        OrderId = first.OrderId,
                        DocumentNumber = first.LegacyPO,
                        ShipDate = first.ShipDate,

                        SalesPersonId = first.SalesPersonId,
                        SalesPersonName = first.SalesPersonName,

                        CustomerId = first.CustomerId,
                        CustomerName = first.CustomerName,

                        TotalSale = totalSale,
                        TotalCost = totalCost,

                        CommissionRate = first.CommissionRate,
                        CommissionAmount = commissionAmount
                    };
                })
                .ToList();

            // 2. GROUP BY SALESPERSON
            var grouped = orderGroups
                .GroupBy(x => x.SalesPersonId)
                .Select(g =>
                {
                    var rows = g
                        .OrderBy(x => x.ShipDate)
                        .ToList();

                    decimal running = 0;

                    foreach (var row in rows)
                    {
                        running += row.CommissionAmount;
                        row.RunningTotal = running;
                    }

                    return new CommissionGroupDto
                    {
                        SalesPersonId = g.Key,
                        SalesPersonName = rows.First().SalesPersonName,
                        Rows = rows,
                        TotalCommission = rows.Sum(x => x.CommissionAmount)
                    };
                })
                .OrderBy(g => g.SalesPersonName)
                .ToList();

            return grouped;
        }

        public async Task<List<VendorPayableGroupDto>> GetVendorPayablesAsync()
        {
            var flat = await _orderProductService.GetVendorPayablesFlatAsync();

            var grouped = flat
                .GroupBy(x => x.VendorId)
                .Select(g =>
                {
                    // Secondary group by PickupNumber so same-vendor same-pickup lines appear as one debt
                    var rows = g
                        .GroupBy(x => x.PickupNumber)
                        .Select(pg =>
                        {
                            var first = pg.First();
                            var constituentIds = pg.Select(x => x.OrderProductId).ToList();
                            return new VendorPayableRowDto
                            {
                                OrderId                    = first.OrderId,
                                OrderProductId             = pg.Min(x => x.OrderProductId),
                                ConstituentOrderProductIds = constituentIds,
                                DocumentNumber             = first.DocumentNumber,
                                ShipDate                   = first.ShipDate,
                                VendorId                   = first.VendorId,
                                VendorName                 = first.VendorName,
                                ReferenceNumber            = first.PickupNumber,
                                Amount                     = pg.Sum(x => x.Amount),
                                OriginalAmount             = pg.Sum(x => x.OriginalAmount),
                                DueDate                    = first.DueDate,
                                Description                = first.Description,
                                IsPaid                     = pg.All(x => x.IsPaid),
                                CheckNumber                = first.CheckNumber,
                                PaidDate                   = first.PaidDate,
                                Discount                   = pg.Sum(x => x.Discount ?? 0m),
                                AmountPaid                 = pg.Sum(x => x.AmountPaid ?? 0m),
                                Payments                   = pg
                                    .SelectMany(x => x.Payments)
                                    .GroupBy(p => p.PaymentId)
                                    .Select(pp => pp.First())
                                    .OrderBy(p => p.PaidDate)
                                    .ToList()
                            };
                        })
                        .ToList();

                    var totalOriginal  = rows.Sum(r => r.OriginalAmount);
                    var totalPaid      = rows.Sum(r => r.AmountPaid ?? 0m);
                    var totalRemaining = totalOriginal - totalPaid - rows.Sum(r => r.Discount ?? 0m);

                    return new VendorPayableGroupDto
                    {
                        VendorId       = g.Key,
                        VendorName     = rows.First().VendorName,
                        Rows           = rows,
                        TotalAmount    = rows.Sum(r => r.Amount),
                        TotalOriginal  = totalOriginal,
                        TotalPaid      = totalPaid,
                        TotalRemaining = totalRemaining
                    };
                })
                .OrderBy(g => g.VendorName)
                .ToList();

            return grouped;
        }

        public async Task<List<ReceivableCustomerGroupDto>> GetReceivablesAsync()
        {
            var flat = await _orderProductService.GetReceivablesFlatAsync();

            return flat
                .GroupBy(x => x.BuyerCustomerId)
                .Select(g =>
                {
                    var rows = g.Select(x => new ReceivableRowDto
                    {
                        OrderId = x.OrderId,
                        LegacyPO = x.LegacyPO,
                        ShipDate = x.ShipDate,
                        BuyerCustomerId = x.BuyerCustomerId,
                        BuyerCustomerName = x.BuyerCustomerName,
                        TotalAmount = x.TotalAmount,
                        IsReceived = x.IsReceived,
                        ReceivedCheckNumber = x.ReceivedCheckNumber,
                        ReceivedDate = x.ReceivedDate,
                        ReceivedDiscount = x.ReceivedDiscount,
                        AmountReceived = x.AmountReceived,
                        Payments = x.Payments
                    })
                    .OrderBy(r => r.ShipDate)
                    .ToList();

                    var totalOriginal = rows.Sum(r => r.TotalAmount);
                    var totalReceived = rows.Sum(r => r.AmountReceived ?? 0m);
                    var totalOutstanding = rows.Sum(r => Math.Max(0, r.TotalAmount - (r.AmountReceived ?? 0m) - (r.ReceivedDiscount ?? 0m)));

                    return new ReceivableCustomerGroupDto
                    {
                        CustomerId = g.Key,
                        CustomerName = rows.First().BuyerCustomerName,
                        Rows = rows,
                        TotalAmount = totalOriginal,
                        TotalOriginal = totalOriginal,
                        TotalReceived = totalReceived,
                        TotalOutstanding = totalOutstanding
                    };
                })
                .OrderBy(g => g.CustomerName)
                .ToList();
        }

        public async Task UpdatePayableRowAsync(int orderProductId, UpdatePayableRowDto dto)
        {
            await _orderProductService.UpdatePayableRowAsync(orderProductId, dto);
        }

        public async Task BatchPayVendorAsync(BatchPayVendorDto dto)
        {
            await _orderProductService.BatchPayVendorAsync(dto);
        }

        public async Task UpdateReceivableRowAsync(int orderId, UpdateReceivableRowDto dto)
        {
            await _orderService.UpdateReceivableRowAsync(orderId, dto);
        }

        public async Task BatchReceiveCustomerAsync(BatchReceiveCustomerDto dto)
        {
            await _orderService.BatchReceiveCustomerAsync(dto);
        }

        public async Task<FinancialReportDto> GetFinancialReportAsync(FinancialQueryParameters p)
        {
            var commAll = await _orderProductService.GetCommissionFlatAsync();
            var recvAll = await _orderProductService.GetReceivablesFlatAsync();
            var payAll  = await _orderProductService.GetVendorPayablesFlatAsync();

            // Apply date filter
            var comm = Filter(commAll, p, x => x.ShipDate);
            var recv = Filter(recvAll, p, x => x.ShipDate);
            var pay  = Filter(payAll,  p, x => x.ShipDate);

            // ── SUMMARY ─────────────────────────────────────────────────────
            var revenue = comm.Sum(x => x.Price * x.Quantity);
            var cogs = comm.Sum(x => x.Cost  * x.Quantity);
            var gp = revenue - cogs;

            var periodBreakdown = comm
                .GroupBy(x => new { x.ShipDate.Year, x.ShipDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g =>
                {
                    var rev = g.Sum(x => x.Price * x.Quantity);
                    var c   = g.Sum(x => x.Cost  * x.Quantity);
                    return new PeriodPnlRowDto
                    {
                        Period = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                        OrderCount = g.Select(x => x.OrderId).Distinct().Count(),
                        Revenue = rev,
                        COGS = c,
                        GrossProfit = rev - c,
                        GrossMarginPct = rev > 0 ? Math.Round((rev - c) / rev * 100, 1) : 0m
                    };
                })
                .ToList();

            var summary = new FinancialSummaryDto
            {
                TotalRevenue = revenue,
                TotalCOGS = cogs,
                GrossProfit = gp,
                GrossMarginPct = revenue > 0 ? Math.Round(gp / revenue * 100, 1) : 0m,
                OrderCount = comm.Select(x => x.OrderId).Distinct().Count(),
                TotalReceivables = recv.Sum(x => x.TotalAmount),
                TotalCollected = recv.Sum(x => x.AmountReceived ?? 0m),
                TotalPayables = pay.Sum(x => x.OriginalAmount),
                TotalPaid = pay.Sum(x => x.AmountPaid ?? 0m),
                PeriodBreakdown = periodBreakdown
            };

            // ── SALES PERFORMANCE ────────────────────────────────────────────
            var salesPerformance = comm
                .GroupBy(x => x.SalesPersonId)
                .Select(g =>
                {
                    var rev = g.Sum(x => x.Price * x.Quantity);
                    var cost = g.Sum(x => x.Cost  * x.Quantity);
                    var profit = rev - cost;
                    var rate = g.First().CommissionRate;
                    return new SalesPerformanceRowDto
                    {
                        SalesPersonId = g.Key,
                        SalesPersonName = g.First().SalesPersonName,
                        OrderCount = g.Select(x => x.OrderId).Distinct().Count(),
                        Revenue = rev,
                        COGS = cost,
                        GrossProfit = profit,
                        GrossMarginPct = rev > 0 ? Math.Round(profit / rev * 100, 1) : 0m,
                        CommissionRate = rate,
                        CommissionAmount = Math.Round(profit * (rate / 100m), 2)
                    };
                })
                .OrderByDescending(x => x.Revenue)
                .ToList();

            // ── CUSTOMER PERFORMANCE ─────────────────────────────────────────
            var creditByCustomer = recvAll
                .GroupBy(x => x.BuyerCustomerId ?? 0)
                .ToDictionary(g => g.Key, g => g.First().CreditBalance);

            var commByCustomer = comm.GroupBy(x => x.CustomerId).ToDictionary(g => g.Key);
            var recvByCustomer = recv.GroupBy(x => x.BuyerCustomerId ?? 0).ToDictionary(g => g.Key);

            var allCustomerIds = commByCustomer.Keys.Union(recvByCustomer.Keys).ToList();

            var customerPerformance = allCustomerIds.Select(customerId =>
            {
                var commGroup = commByCustomer.GetValueOrDefault(customerId);
                var recvGroup = recvByCustomer.GetValueOrDefault(customerId);

                var rev = commGroup?.Sum(x => x.Price * x.Quantity) ?? 0m;
                var cost = commGroup?.Sum(x => x.Cost  * x.Quantity) ?? 0m;
                var profit = rev - cost;

                var outstanding = recvGroup?
                    .Where(x => !x.IsReceived)
                    .Sum(x => Math.Max(0m, x.TotalAmount - (x.AmountReceived ?? 0m) - (x.ReceivedDiscount ?? 0m)))
                    ?? 0m;

                var receivedOrders = recvGroup?
                    .Where(x => x.IsReceived && x.ReceivedDate.HasValue)
                    .ToList();

                decimal? avgDays = receivedOrders?.Count > 0
                    ? Math.Round((decimal)receivedOrders.Average(x => (x.ReceivedDate!.Value - x.ShipDate).TotalDays), 1)
                    : null;

                var name = commGroup?.First().CustomerName
                        ?? recvGroup?.First().BuyerCustomerName
                        ?? "Unknown";

                return new CustomerPerformanceRowDto
                {
                    CustomerId = customerId,
                    CustomerName = name,
                    OrderCount = commGroup?.Select(x => x.OrderId).Distinct().Count() ?? 0,
                    Revenue = rev,
                    GrossProfit = profit,
                    GrossMarginPct = rev > 0 ? Math.Round(profit / rev * 100, 1) : 0m,
                    OutstandingBalance = outstanding,
                    AvgDaysToCollect = avgDays,
                    CreditBalance = creditByCustomer.GetValueOrDefault(customerId)
                };
            })
            .OrderByDescending(x => x.Revenue)
            .ToList();

            // ── VENDOR SPEND ─────────────────────────────────────────────────
            var vendorSpend = pay
                .GroupBy(x => x.VendorId)
                .Select(g =>
                {
                    var paidLines = g.Where(x => x.IsPaid && x.PaidDate.HasValue).ToList();
                    decimal? avgDays = paidLines.Count > 0
                        ? Math.Round((decimal)paidLines.Average(x => (x.PaidDate!.Value - x.ShipDate).TotalDays), 1)
                        : null;

                    return new VendorSpendRowDto
                    {
                        VendorId = g.Key,
                        VendorName = g.First().VendorName,
                        LineCount = g.Count(),
                        TotalCost = g.Sum(x => x.OriginalAmount),
                        TotalPaid = g.Sum(x => x.AmountPaid ?? 0m),
                        TotalOutstanding = g.Sum(x => Math.Max(0m, x.OriginalAmount - (x.AmountPaid ?? 0m) - (x.Discount ?? 0m))),
                        AvgDaysToPay = avgDays
                    };
                })
                .OrderByDescending(x => x.TotalCost)
                .ToList();

            return new FinancialReportDto
            {
                Summary = summary,
                SalesPerformance = salesPerformance,
                CustomerPerformance = customerPerformance,
                VendorSpend = vendorSpend
            };
        }

        private static List<T> Filter<T>(List<T> source, FinancialQueryParameters p, Func<T, DateTime> dateSelector)
        {
            var result = source.AsEnumerable();
            if (p.DateFrom.HasValue) result = result.Where(x => dateSelector(x).Date >= p.DateFrom.Value.Date);
            if (p.DateTo.HasValue)   result = result.Where(x => dateSelector(x).Date <= p.DateTo.Value.Date);
            return [.. result];
        }

        public async Task<SalesPersonSummaryDto> GetSalesPersonSummaryAsync(string userId, DateTime? dateFrom, DateTime? dateTo)
        {
            var all = await _orderProductService.GetCommissionFlatAsync();

            var rows = all.Where(r => r.SalesPersonId == userId);
            if (dateFrom.HasValue) rows = rows.Where(r => r.ShipDate.Date >= dateFrom.Value.Date);
            if (dateTo.HasValue)   rows = rows.Where(r => r.ShipDate.Date <= dateTo.Value.Date);
            var filtered = rows.ToList();

            var revenue    = filtered.Sum(r => r.Price * r.Quantity);
            var cogs       = filtered.Sum(r => r.Cost  * r.Quantity);
            var gp         = revenue - cogs;
            var margin     = revenue > 0 ? Math.Round(gp / revenue * 100m, 2) : 0m;
            var rate       = filtered.FirstOrDefault()?.CommissionRate ?? 0m;
            var commission = Math.Round(gp * (rate / 100m), 2);

            var periodBreakdown = filtered
                .GroupBy(r => new { r.ShipDate.Year, r.ShipDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g =>
                {
                    var pRev = g.Sum(r => r.Price * r.Quantity);
                    var pCogs = g.Sum(r => r.Cost  * r.Quantity);
                    var pGp   = pRev - pCogs;
                    return new SalesPersonPeriodRowDto
                    {
                        Period         = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                        OrderCount     = g.Select(r => r.OrderId).Distinct().Count(),
                        Revenue        = pRev,
                        COGS           = pCogs,
                        GrossProfit    = pGp,
                        GrossMarginPct = pRev > 0 ? Math.Round(pGp / pRev * 100m, 2) : 0m
                    };
                })
                .ToList();

            var topCustomers = filtered
                .GroupBy(r => r.CustomerId)
                .Select(g =>
                {
                    var cRev = g.Sum(r => r.Price * r.Quantity);
                    var cGp  = g.Sum(r => r.Price * r.Quantity) - g.Sum(r => r.Cost * r.Quantity);
                    return new SalesPersonCustomerRowDto
                    {
                        CustomerId      = g.Key,
                        CustomerName    = g.First().CustomerName,
                        OrderCount      = g.Select(r => r.OrderId).Distinct().Count(),
                        Revenue         = cRev,
                        GrossProfit     = cGp,
                        GrossMarginPct  = cRev > 0 ? Math.Round(cGp / cRev * 100m, 2) : 0m
                    };
                })
                .OrderByDescending(c => c.Revenue)
                .ToList();

            var totalOrderCount  = await _orderService.CountByCreatedByAsync(userId);
            var sharedOrderCount = await _orderService.CountByShareUserAsync(userId);

            return new SalesPersonSummaryDto
            {
                Revenue          = revenue,
                COGS             = cogs,
                GrossProfit      = gp,
                GrossMarginPct   = margin,
                CommissionEarned = commission,
                PostedOrderCount = filtered.Select(r => r.OrderId).Distinct().Count(),
                TotalOrderCount  = totalOrderCount,
                SharedOrderCount = sharedOrderCount,
                PeriodBreakdown  = periodBreakdown,
                TopCustomers     = topCustomers
            };
        }

        public Task<PaginatedResult<SalesPersonOrderRowDto>> GetSalesPersonOrdersAsync(SalesPersonOrderQueryParameters p) =>
            _orderService.GetSalesPersonOrdersPagedAsync(p);

        public async Task<List<SalesPersonTeamStatsDto>> GetSalesPersonTeamStatsAsync()
        {
            var stats = await _orderService.GetOrderStatusCountsByCreatedByAsync();

            foreach (var s in stats)
            {
                var total = s.TotalOrderCount;
                s.LossRatePct = total > 0
                    ? Math.Round((decimal)(s.VoidedCount + s.CancelledCount) / total * 100m, 1)
                    : 0m;
            }

            return stats
                .OrderByDescending(s => s.LossRatePct)
                .ToList();
        }

        public async Task<GetDocumentInstanceDto> GenerateShipperConfirmationForVendorAsync(int orderId, int vendorCustomerId, string userId)
        {
            var models = await _shipperConfirmationDataBuilder.BuildAsync(orderId);

            var vendorModel = models.FirstOrDefault(m => m.VendorCustomerId == vendorCustomerId)
                ?? throw new Exception($"No shipper confirmation data found for vendor {vendorCustomerId} in order {orderId}.");

            var createdIds = await _documentInstanceService.CreateShipperConfirmationsAsync(
                new CreateShipperConfirmationsRequestDto
                {
                    OrderId = orderId,
                    UserId = userId,
                    TitlePrefix = null,
                    Models = [vendorModel]
                });

            var createdId = createdIds.FirstOrDefault();
            return await _documentInstanceService.GetAsync(createdId);
        }

        public async Task SendShipperConfirmationEmailAsync(SendShipperConfirmationEmailDto dto)
        {
            var subject = $"Shipper Confirmation — {dto.VendorName}";
            var encodedMessage = System.Net.WebUtility.HtmlEncode(dto.Message)
                .Replace("&#10;", "<br/>")
                .Replace("\n", "<br/>");
            var htmlBody = $"<p>{encodedMessage}</p>";

            var cc = dto.CcEmails.Count > 0 ? dto.CcEmails : null;

            if (dto.DocumentInstanceId.HasValue)
            {
                var instance = await _documentInstanceService.GetAsync(dto.DocumentInstanceId.Value);

                if (instance.FileId == null)
                    throw new Exception("Selected document has no file attached.");

                var base64Content = await _fileService.ConvertFileToBase64(instance.FileId.Value);
                var attachmentName = $"{instance.Title}.pdf";

                await _mailService.SendEmailToManyAsync(dto.ToEmails, cc, subject, htmlBody, base64Content, attachmentName, dto.ReplyToEmail);
            }
            else
            {
                await _mailService.SendEmailToManyAsync(dto.ToEmails, cc, subject, htmlBody, dto.ReplyToEmail);
            }
        }
    }
}
//public async Task<DetailedAgingDto> GetDetailedAgingAsync()
//{
//    var orders = await _orderService.GetOrdersByStatusAsync(6);

//    var today = DateTime.UtcNow.Date;

//    var groups = orders
//        .Where(o => o.BuyerCustomer != null)
//        .GroupBy(o => new
//        {
//            o.BuyerCustomerId,
//            o.BuyerCustomer.Name
//        })
//        .Select(g =>
//        {
//            var rows = new List<AgingRowDto>();

//            decimal total0_30 = 0;
//            decimal total31_45 = 0;
//            decimal total46_60 = 0;
//            decimal total61_90 = 0;
//            decimal total91Plus = 0;

//            foreach (var order in g)
//            {
//                var shipDate = order.ShipDate; //?? order.CreatedDate;

//                foreach (var product in order.OrderProducts)
//                {
//                    var amount = product.Price * product.OrderedQuantity;

//                    var daysOld = (today - shipDate.Date).Days;

//                    var row = new AgingRowDto
//                    {
//                        OrderId = order.OrderId,
//                        InvoiceNumber = string.IsNullOrWhiteSpace(product.PickupNumber)
//                            ? "NO-REF"
//                            : product.PickupNumber,

//                        LegacyPO = order.LegacyPO,
//                        ShipDate = shipDate,

//                        Amount = amount,
//                        DaysOld = daysOld
//                    };

//                    if (daysOld <= 30)
//                    {
//                        row.Bucket_0_30 = amount;
//                        total0_30 += amount;
//                    }
//                    else if (daysOld <= 45)
//                    {
//                        row.Bucket_31_45 = amount;
//                        total31_45 += amount;
//                    }
//                    else if (daysOld <= 60)
//                    {
//                        row.Bucket_46_60 = amount;
//                        total46_60 += amount;
//                    }
//                    else if (daysOld <= 90)
//                    {
//                        row.Bucket_61_90 = amount;
//                        total61_90 += amount;
//                    }
//                    else
//                    {
//                        row.Bucket_91_Plus = amount;
//                        total91Plus += amount;
//                    }

//                    rows.Add(row);
//                }
//            }

//            return new AgingCustomerGroupDto
//            {
//                CustomerId = g.Key.BuyerCustomerId,
//                CustomerName = g.Key.Name,

//                Rows = rows
//                    .OrderBy(r => r.ShipDate)
//                    .ThenBy(r => r.InvoiceNumber)
//                    .ToList(),

//                Total_0_30 = total0_30,
//                Total_31_45 = total31_45,
//                Total_46_60 = total46_60,
//                Total_61_90 = total61_90,
//                Total_91_Plus = total91Plus,

//                TotalOutstanding = total0_30 + total31_45 + total46_60 + total61_90 + total91Plus
//            };
//        })
//        .OrderBy(g => g.CustomerName)
//        .ToList();

//    return new DetailedAgingDto
//    {
//        AsOfDate = today,
//        Customers = groups
//    };
//}