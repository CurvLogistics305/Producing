using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Core.Services.Caches.ReportDataSetCache;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Infrastructure.Database;
using System.Data;
using System.Text;
using System.Text.Json;

namespace ProducingAPI.Core.Services.Entities.ReportsSQLBuilder
{
    public interface IReportExecutionService
    {
        Task<ReportDefinitionModel> ExecuteAsync(
            int reportId,
            string executedById,
            IDictionary<string, object?> runtimeParams, // e.g. date range
            CancellationToken ct = default);

        Task<ReportDefinitionModel> PreviewDefinitionAsync(
            int reportId,
            ReportQueryDefinition def,
            string userId);
    }

    public sealed class ReportExecutionService(
        ApplicationDbContext db,
        ILogger<ReportExecutionService> log,
        IFileService fileService,  // reuse for optional export
        IReportDataSetCache reportDataSetCache
        ) : IReportExecutionService
    {
        private readonly ApplicationDbContext _db = db;
        private readonly ILogger<ReportExecutionService> _log = log;
        private readonly IFileService _fileService = fileService;
        private readonly IReportDataSetCache _reportDataSetCache = reportDataSetCache;

        // Whitelists: keep them small and explicit
        private static readonly HashSet<string> AllowedTables =
        [
            "Users",
            "Orders",
            "OrderTypes",
            "OrderStatuses",
            "Invoices",
            "Customers",
            "CustomerStatuses",
            "Commissions",
            "CommissionUsers",
            "Carriers",
            "CarrierStatuses",
            "BusinessClaims",
            "Vendors",
            "Shipments",
            "ShipmentStatuses",
            "ShipmentStartDates",
            "ShipmentEndDates",
            "Margins",
            "Transportations",
            "Trackings",
            "Lanes",
            "ContactInfos",
            "Addresses",
            "Countries",
            "Emails",
            "Phones"
        ];

        //private static readonly HashSet<string> AllowedFields =
        //[
        //    "i.InvoiceNumber", "i.ShipDate", "i.Sale", "i.Cost", "i.NetProfit",
        //"i.SalespersonId", "u.UserId", "u.FirstName", "u.LastName",
        //"c.CustomerId", "c.Name",
        //"s.ShipDate"
        //// add more
        //];

        //V2
        public async Task<ReportDefinitionModel> ExecuteAsync(
            int reportId,
            string executedById,
            IDictionary<string, object?> runtimeParams,
            CancellationToken ct = default)
        {
            // 1️ Load report + version
            var report = await _db.Reports
                .Include(r => r.Versions.OrderByDescending(v => v.VersionNumber))
                .FirstOrDefaultAsync(r => r.ReportId == reportId, ct)
                ?? throw new Exception("Report not found.");

            var version = report.Versions.FirstOrDefault()
                ?? throw new Exception("No version defined for report.");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var def = JsonSerializer.Deserialize<ReportQueryDefinition>(version.DefinitionSnapshotJson, options)
                ?? throw new Exception("Invalid query definition.");

            // 2️ Validate allowlists
            Validate(def);

            // 3️ Build SQL and parameters
            var (sql, parameters, colMetas) = BuildSql(def, runtimeParams);

            // 4️ Execute SQL if dataset not already cached
            var cacheKey = $"{reportId}:{executedById}";
            DataTable? existingTable = null;

            // Try reusing dataset from cache (useful for repeated filtering/previews)
            if (runtimeParams.TryGetValue("datasetId", out var rawDatasetId) &&
                rawDatasetId is Guid datasetId &&
                _reportDataSetCache.TryGet(executedById, datasetId, out existingTable))
            {
                _log.LogInformation("Reusing cached dataset {DatasetId} for report {ReportId}", datasetId, reportId);
            }

            DataTable table;

            if (existingTable != null)
            {
                table = existingTable;
            }
            else
            {
                await using var conn = (SqlConnection)_db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open) await conn.OpenAsync(ct);

                using var cmd = conn.CreateCommand();
                cmd.CommandText =
                    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; " +
                    "SET ARITHABORT ON; " +
                    sql + " OPTION (RECOMPILE)";
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 90;

                foreach (var p in parameters)
                    cmd.Parameters.Add(p);

                var rows = new List<object?[]>();

                try
                {
                    await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, ct);
                    while (await reader.ReadAsync(ct))
                    {
                        var row = new object?[colMetas.Count];
                        for (int i = 0; i < colMetas.Count; i++)
                        {
                            row[i] = await reader.IsDBNullAsync(i, ct) ? null : reader.GetValue(i);
                        }
                        rows.Add(row);
                    }

                    // Convert to DataTable
                    table = new DataTable();
                    foreach (var col in colMetas)
                        table.Columns.Add(col.Name);
                    foreach (var row in rows)
                        table.Rows.Add(row);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Report execution failed for ReportId={ReportId}", reportId);
                    throw;
                }
            }

            // 5️ Compute totals
            var rowsList = table.AsEnumerable().Select(r => r.ItemArray).ToList();
            var totals = ComputeTotals(colMetas, rowsList);

            // 6️ Store dataset in cache (new key)
            var newDatasetId = _reportDataSetCache.Store(executedById, table);

            // 7️ Return response
            return new ReportDefinitionModel
            {
                ReportId = report.ReportId,
                ReportName = report.Name,
                ExecutedById = executedById,
                ExecutedOn = DateTime.UtcNow,
                Columns = colMetas,
                Rows = rowsList,
                Totals = totals,
                FileId = newDatasetId, // dataset key
                FileName = "cached_dataset",
                ContentType = "application/json"
            };
        }

        private static void Validate(ReportQueryDefinition def)
        {
            if (!AllowedTables.Contains(def.From))
                throw new Exception($"From not allowed: {def.From}");

            foreach (var j in def.Joins)
            {
                if (!AllowedTables.Contains(j.Table))
                    throw new Exception($"Join not allowed: {j.Table}");
                // Optional: validate ON expression (tokenize and ensure only allowed fields)
            }

            //foreach (var s in def.Select)
            //{
            //    // basic expression validation — keep Expr simple (e.g., field or CONCAT)
            //    // for safety: if Expr contains a token that isn’t in AllowedFields, reject.
            //    TokenCheck(s.Expr);
            //}

            //foreach (var w in def.Where) TokenCheck(w.Field);
            //foreach (var g in def.GroupBy) TokenCheck(g);
            //foreach (var o in def.OrderBy) TokenCheck(o.Field);

            //NOTE: KQYRE MA VONE
            //static void TokenCheck(string expr)
            //{
            //    // very small, conservative validator: split by non-word chars and check tokens
            //    foreach (var tok in expr.Split([' ', '+', '-', '*', '/', '(', ')', '=', '.', ','], StringSplitOptions.RemoveEmptyEntries))
            //    {
            //        if (tok.Contains('.')) // looks like a field "i.Sale"
            //        {
            //            if (!AllowedFields.Contains(tok))
            //                throw new Exception($"Field not allowed: {tok}");
            //        }
            //    }
            //}
        }

        private static (string sql, List<SqlParameter> parameters, List<ReportColumnDto> columns) BuildSql(
            ReportQueryDefinition def,
            IDictionary<string, object?> runtimeParams)
        {
            var sb = new StringBuilder();
            var parms = new List<SqlParameter>();
            var cols = new List<ReportColumnDto>();

            // SELECT
            sb.Append("SELECT ");
            if (def.Top is not null)
                sb.Append("TOP ").Append(def.Top.Value).Append(' ');

            for (int i = 0; i < def.Select.Count; i++)
            {
                var s = def.Select[i];
                if (i > 0) sb.Append(", ");

                // Ensure fully qualified fields like "Orders.CustomerId"
                var field = string.IsNullOrWhiteSpace(s.Expr)
                    ? "''" // fallback safe empty column
                    : (s.Expr.Contains('.') ? s.Expr : $"{def.From}.{s.Expr}");

                // Ensure alias fallback
                var alias = string.IsNullOrWhiteSpace(s.Alias)
                    ? s.Expr.Replace('.', '_') // use field name as alias
                    : s.Alias;

                sb.Append(field).Append(" AS [").Append(alias).Append(']');
                cols.Add(new ReportColumnDto
                {
                    Name = alias,
                    Field = field,
                    DataType = "sql",
                    Format = s.Format
                });
            }

            // FROM
            sb.Append(" FROM ").Append(def.From);

            // JOINS (with smart ON clause fallback)
            foreach (var j in def.Joins)
            {
                if (string.IsNullOrWhiteSpace(j.Table)) continue;

                var joinType = string.IsNullOrWhiteSpace(j.Type) ? "LEFT" : j.Type.ToUpperInvariant();

                // Try to infer a sensible ON clause if missing
                string onClause;
                if (!string.IsNullOrWhiteSpace(j.On))
                {
                    onClause = j.On;
                }
                else
                {
                    // Fallback heuristics (simple guess by naming)
                    // e.g. Orders.CustomerId = Customers.CustomerId
                    onClause = $"{def.From}.{j.Table}Id = {j.Table}.Id";

                    // if reversed naming fits better, e.g. Customers.CustomerId = Orders.CustomerId
                    if (j.Table.EndsWith("s") && def.From.EndsWith("s"))
                    {
                        var singularJoin = j.Table.TrimEnd('s');
                        var singularFrom = def.From.TrimEnd('s');
                        onClause = $"{def.From}.{singularJoin}Id = {j.Table}.Id";
                    }
                }

                sb.Append(' ')
                  .Append(joinType)
                  .Append(" JOIN ")
                  .Append(j.Table)
                  .Append(" ON ")
                  .Append(onClause);
            }

            // WHERE (parameterized)
            if (def.Where?.Count > 0)
            {
                sb.Append(" WHERE ");
                for (int i = 0; i < def.Where.Count; i++)
                {
                    var w = def.Where[i];
                    if (i > 0) sb.Append(" AND ");
                    if (string.IsNullOrWhiteSpace(w.Field)) { sb.Append("1=1"); continue; }

                    var field = w.Field.Contains('.') ? w.Field : $"{def.From}.{w.Field}";

                    switch (w.Op.ToLowerInvariant())
                    {
                        case "between":
                            {
                                var p1 = new SqlParameter($"@p{i}_from", GetParamValue(runtimeParams, w, "from"));
                                var p2 = new SqlParameter($"@p{i}_to", GetParamValue(runtimeParams, w, "to"));
                                parms.AddRange([p1, p2]);
                                sb.Append($"{field} BETWEEN {p1.ParameterName} AND {p2.ParameterName}");
                                break;
                            }
                        case "in":
                            {
                                var arr = (GetScalar(w, runtimeParams) as IEnumerable<object?>)?.ToArray() ?? Array.Empty<object?>();
                                if (arr.Length == 0)
                                    sb.Append("1=0");
                                else
                                {
                                    var names = new List<string>(arr.Length);
                                    for (int k = 0; k < arr.Length; k++)
                                    {
                                        var p = new SqlParameter($"@p{i}_{k}", arr[k] ?? DBNull.Value);
                                        parms.Add(p);
                                        names.Add(p.ParameterName);
                                    }
                                    sb.Append($"{field} IN (").Append(string.Join(",", names)).Append(')');
                                }
                                break;
                            }
                        case "like":
                            {
                                var p = new SqlParameter($"@p{i}", GetScalar(w, runtimeParams));
                                parms.Add(p);
                                sb.Append($"{field} LIKE {p.ParameterName}");
                                break;
                            }
                        default:
                            {
                                var p = new SqlParameter($"@p{i}", GetScalar(w, runtimeParams));
                                parms.Add(p);
                                sb.Append($"{field} {w.Op} {p.ParameterName}");
                                break;
                            }
                    }
                }
            }

            // GROUP BY
            if (def.GroupBy?.Count > 0)
                sb.Append(" GROUP BY ").Append(string.Join(", ", def.GroupBy.Select(f => f.Contains('.') ? f : $"{def.From}.{f}")));

            // ORDER BY
            if (def.OrderBy?.Count > 0)
                sb.Append(" ORDER BY ")
                  .Append(string.Join(", ", def.OrderBy.Select(o =>
                      $"{(o.Field.Contains('.') ? o.Field : $"{def.From}.{o.Field}")} {o.Dir}")));

            return (sb.ToString(), parms, cols);

            // Helper methods
            static object? GetParamValue(IDictionary<string, object?> runtime, FilterDef w, string key)
            {
                if (runtime.TryGetValue($"{w.Field}:{key}", out var val)) return val;
                if (w.Value is JsonElement je && je.ValueKind == JsonValueKind.Object && je.TryGetProperty(key, out var sub))
                {
                    return sub.ValueKind switch
                    {
                        JsonValueKind.String => sub.GetString(),
                        JsonValueKind.Number => sub.GetDecimal(),
                        _ => sub.ToString()
                    };
                }
                return DBNull.Value;
            }

            static object? GetScalar(FilterDef w, IDictionary<string, object?> runtime)
            {
                if (runtime.TryGetValue(w.Field, out var val)) return val;
                return w.Value;
            }
        }

        private static Dictionary<string, decimal>? ComputeTotals(List<ReportColumnDto> cols, List<object?[]> rows)
        {
            var totals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            for (int c = 0; c < cols.Count; c++)
            {
                var isNumeric = cols[c].Format is "currency" or "percent" || cols[c].DataType is "money" or "decimal" or "numeric" or "int" or "bigint" or "float" or "real";
                if (!isNumeric) continue;

                decimal sum = 0;
                foreach (var r in rows)
                {
                    if (r[c] is null) continue;
                    try { sum += Convert.ToDecimal(r[c]); } catch { /* ignore non numeric */ }
                }
                totals[cols[c].Name] = sum;
            }
            return totals.Count > 0 ? totals : null;
        }

        public async Task<ReportDefinitionModel> PreviewDefinitionAsync(
            int reportId,
            ReportQueryDefinition def,
            string userId)
        {
            // Auto-add required joins based on referenced tables
            def = AutoAttachJoins(def);

            // Use the incoming definition directly (not from ReportVersion)
            // and rebuild SQL fresh every time

            var (sql, parameters, colMetas) = BuildSql(def, new Dictionary<string, object?>());

            await using var conn = (SqlConnection)_db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; " +
                "SET ARITHABORT ON; " +
                sql + " OPTION (RECOMPILE)";
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 90;

            foreach (var p in parameters)
                cmd.Parameters.Add(p);

            var table = new DataTable();
            try
            {
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    table.Load(reader);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }


            var datasetId = _reportDataSetCache.Store(userId, table);

            return new ReportDefinitionModel
            {
                ReportId = reportId,
                ReportName = "Preview",
                ExecutedById = userId,
                ExecutedOn = DateTime.UtcNow,
                Columns = colMetas,
                Rows = [.. table.AsEnumerable().Select(r => r.ItemArray)],
                FileId = datasetId,
                FileName = "preview.json"
            };
        }

        private static ReportQueryDefinition AutoAttachJoins(ReportQueryDefinition def)
        {
            if (string.IsNullOrWhiteSpace(def.From))
                return def;

            // ✅ Map of known join relationships (minimal metadata)
            var joinMap = new Dictionary<string, List<(string Table, string On, string Type)>>()
            {
                ["Orders"] = new()
                {
                    ("Customers", "Orders.CustomerId = Customers.CustomerId", "INNER"),
                    ("Carriers", "Orders.CarrierId = Carriers.CarrierId", "LEFT"),
                    ("Vendors", "Orders.VendorId = Vendors.VendorId", "LEFT"),
                    ("OrderTypes", "Orders.OrderTypeId = OrderTypes.OrderTypeId", "LEFT"),
                    ("OrderStatuses", "Orders.OrderStatusId = OrderStatuses.OrderStatusId", "LEFT"),
                    ("Users", "Orders.CreatedById = Users.UserId", "LEFT")
                },
                ["Carriers"] = new()
                {
                    ("CarrierStatuses", "Carriers.CarrierStatusId = CarrierStatuses.CarrierStatusId", "LEFT"),
                    ("BusinessClaims", "Carriers.ClaimId = BusinessClaims.ClaimId", "LEFT"),
                    ("Orders", "Orders.CarrierId = Carriers.CarrierId", "INNER")
                },
                ["Customers"] = new()
                {
                    ("CustomerStatuses", "Customers.CustomerStatusId = CustomerStatuses.CustomerStatusId", "LEFT"),
                    ("Orders", "Customers.CustomerId = Orders.CustomerId", "LEFT")
                },
                ["Users"] = new()
                {
                    ("ContactInfos", "Users.ContactInfoId = ContactInfos.ContactInfoId", "LEFT")
                },
                ["ContactInfos"] = new()
                {
                    ("Emails", "ContactInfos.ContactInfoId = Emails.ContactInfoId", "LEFT"),
                    ("Phones", "ContactInfos.ContactInfoId = Phones.ContactInfoId", "LEFT"),
                    ("Addresses", "ContactInfos.ContactInfoId = Addresses.ContactInfoId", "LEFT")
                },
                ["Vendors"] = new()
                {
                    ("ContactInfos", "Vendors.ContactInfoId = ContactInfos.ContactInfoId", "LEFT")
                },
                ["Invoices"] = new()
                {
                    ("Orders", "Invoices.OrderId = Orders.OrderId", "INNER"),
                    ("Customers", "Orders.CustomerId = Customers.CustomerId", "LEFT")
                }
            };

            var baseTable = def.From;
            var referencedTables = def.Select
                .Select(s => s.Expr.Split('.')[0])
                .Distinct()
                .Where(t => !string.Equals(t, baseTable, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!joinMap.ContainsKey(baseTable))
                return def; // no join map defined for this base table

            var availableJoins = joinMap[baseTable];

            foreach (var refTable in referencedTables)
            {
                // already joined? skip
                if (def.Joins.Any(j => string.Equals(j.Table, refTable, StringComparison.OrdinalIgnoreCase)))
                    continue;

                // known join from base table?
                var joinMeta = availableJoins.FirstOrDefault(j => string.Equals(j.Table, refTable, StringComparison.OrdinalIgnoreCase));
                if (joinMeta.Table != null)
                {
                    def.Joins.Add(new JoinDef
                    {
                        Table = joinMeta.Table,
                        Type = joinMeta.Type,
                        On = joinMeta.On
                    });
                }
                else
                {
                    // fallback heuristic: simple ID match
                    def.Joins.Add(new JoinDef
                    {
                        Table = refTable,
                        Type = "LEFT",
                        On = $"{baseTable}.{refTable}Id = {refTable}.{refTable}Id"
                    });
                }
            }

            return def;
        }

        private static string BuildSql(ReportQueryDefinition def)
        {
            string select = def.Select?.Any() == true
                ? string.Join(", ", def.Select.Select(s => $"{s.Expr} AS [{s.Alias}]"))
                : "*";

            string joins = def.Joins?.Any() == true
                ? string.Join(" ", def.Joins.Select(j => $"{j.Type} JOIN {j.Table} ON {j.On}"))
                : "";

            return $"SELECT {select} FROM {def.From} {joins}";
        }
    }
}

//public async Task<ReportDefinitionModel> PreviewDefinitionAsyncOLD(
//    int reportId,
//    ReportQueryDefinition def,
//    string userId)
//{
//    // Build SQL from definition (you likely already have something like this)
//    var sql = BuildSql(def);

//    using var conn = _db.Database.GetDbConnection();
//    await conn.OpenAsync();

//    using var cmd = conn.CreateCommand();
//    cmd.CommandText = sql;

//    using var reader = await cmd.ExecuteReaderAsync();

//    // Convert to a DataTable (adjust to DTOs)
//    var table = new DataTable();
//    table.Load(reader);

//    // Cache dataset in memory (integrate the MemoryCache part next)
//    var datasetId = Guid.NewGuid();

//    return new ReportDefinitionModel
//    {
//        ReportId = reportId,
//        ReportName = "Preview",
//        ExecutedById = userId,
//        ExecutedOn = DateTime.UtcNow,
//        Columns = [.. table.Columns.Cast<DataColumn>().Select(c => new ReportColumnDto
//                {
//                    Name = c.ColumnName,
//                    Field = c.ColumnName,
//                    DataType = c.DataType.Name
//                })],
//        Rows = [.. table.AsEnumerable().Select(r => r.ItemArray)],
//        FileId = datasetId,
//        FileName = "preview.json"
//    };
//}

//V1
//public async Task<ReportDefinitionModel> ExecuteAsync(
//    int reportId,
//    string executedById,
//    IDictionary<string, object?> runtimeParams,
//    CancellationToken ct = default)
//{
// 1) Load definition + last active version with QueryJson
//var report = await _db.Reports
//    .Include(r => r.Versions.OrderByDescending(v => v.VersionNumber))
//    .FirstOrDefaultAsync(r => r.ReportId == reportId, ct)
//    ?? throw new Exception("Report not found.");

//var version = report.Versions.FirstOrDefault()
//    ?? throw new Exception("No version defined for report.");

//var def = JsonSerializer.Deserialize<ReportQueryDefinition>(version.DefinitionSnapshotJson)
//    ?? throw new Exception("Invalid query definition.");

// 2) Validate allowlists
//Validate(def);

// 3) Build SQL + params
//var (sql, parameters, colMetas) = BuildSql(def, runtimeParams);

// 4) Execute with low-locking, timeout, async streaming
//await using var conn = (SqlConnection)_db.Database.GetDbConnection();
//if (conn.State != ConnectionState.Open) await conn.OpenAsync(ct);

//using var cmd = conn.CreateCommand();
//cmd.CommandText =
//    "SET TRANSACTION ISOLATION LEVEL READ COMMITTED; " + // rely on RCSI if enabled
//    "SET ARITHABORT ON; " +
//    sql + " OPTION (RECOMPILE)"; // avoid parameter sniffing cache
//cmd.CommandType = CommandType.Text;
//cmd.CommandTimeout = 90; // seconds

//foreach (var p in parameters) cmd.Parameters.Add(p);

//var rows = new List<object?[]>();

//try
//{
//    await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess, ct);

// If you didn’t know the columns at build time, you can read metadata here:
// var columnCount = reader.FieldCount;

//    while (await reader.ReadAsync(ct))
//    {
//        var row = new object?[colMetas.Count];
//        for (int i = 0; i < colMetas.Count; i++)
//        {
//            row[i] = await reader.IsDBNullAsync(i, ct) ? null : reader.GetValue(i);
//        }
//        rows.Add(row);
//    }
//}
//catch (Exception ex)
//{
//    _log.LogError(ex, "Report execution failed. ReportId={ReportId}", reportId);
//    throw;
//}

// 5) Optional: compute totals (currency columns etc.)
//var totals = ComputeTotals(colMetas, rows);

// 6) (Optional) generate file right here (CSV/PDF) and register via FileService
// var (fileId, fileName, contentType) = await GenerateCsvAndStore(report, colMetas, rows, executedById, ct);
// after executing SQL and getting rows:
//(Guid fileId, string fileName, string contentType) = await GenerateCsvAndStore(
//    report,
//    colMetas,
//    rows,
//    executedById,
//    ct
//);
//var (fileId, fileName, contentType) = await GenerateCsvAndStore(
//    report,
//    colMetas,
//    rows,
//    executedById,
//    ct
//);

// 5) Optional: compute totals (currency columns etc.)
//var totals = ComputeTotals(colMetas, rows);

// 6) Cache the dataset for preview/filtering
//var table = new DataTable();
//foreach (var col in colMetas)
//    table.Columns.Add(col.Name);

//foreach (var row in rows)
//    table.Rows.Add(row);

//var datasetId = _reportDataSetCache.Store(executedById, table);

// 7) Return DTO
//return new ReportDefinitionModel
//{
//    ReportId = report.ReportId,
//    ReportName = report.Name,

//    ExecutedById = executedById,
//    ExecutedOn = DateTime.UtcNow,

//    Columns = colMetas,
//    Rows = rows,
//    Totals = totals,

//    FileId = datasetId, // ✅ this links backend cache and UI session
//    FileName = "cached_dataset",
//    ContentType = "application/json"
//};

//return new ReportDefinitionModel
//{
//    ReportId = report.ReportId,
//    ReportName = report.Name,
//    ExecutedById = executedById,
//    ExecutedOn = DateTime.UtcNow,
//    Columns = colMetas,
//    Rows = rows,
//    Totals = totals,
//    FileId = fileId,
//    FileName = fileName,
//    ContentType = contentType
//};

//return new ReportResultDto
//{
//    ReportId = report.ReportId,
//    ReportName = report.Name,
//    ExecutedById = executedById,
//    ExecutedOn = DateTime.UtcNow,
//    Columns = colMetas,
//    Rows = rows,
//    Totals = totals,
//    // FileId = fileId, FileName = fileName, ContentType = contentType
//};
//}

// Optional CSV generator (wire to FileService if you want the run to produce a file immediately)
//private async Task<(Guid fileId, string fileName, string contentType)> GenerateCsvAndStore(
//    Report report, List<ReportColumnDto> cols, List<object?[]> rows, string userId, CancellationToken ct)
//{
//    var sb = new StringBuilder();
//    sb.AppendLine(string.Join(",", cols.Select(c => Quote(c.Name))));

//    foreach (var row in rows)
//    {
//        var cells = row.Select(v => Quote(v?.ToString() ?? string.Empty));
//        sb.AppendLine(string.Join(",", cells));
//    }

//    static string Quote(string s) => "\"" + s.Replace("\"", "\"\"") + "\"";

//    var csvBytes = Encoding.UTF8.GetBytes(sb.ToString());
//    await using var ms = new MemoryStream(csvBytes);


//    var file = await _fileService.UploadFile(
//        file: new FormFile(ms, 0, csvBytes.Length, "report", $"{report.Name}-{DateTime.UtcNow:yyyyMMddHHmmss}.csv"),
//        type: "Report",
//        identifier: userId,
//        documentId: null);

//    return (file.FileId, file.FileName, file.ContentType);
//}



//private static (string sql, List<SqlParameter> parameters, List<ReportColumnDto> columns) BuildSqlOLD(
//    ReportQueryDefinition def,
//    IDictionary<string, object?> runtimeParams)
//{
//    var sb = new StringBuilder();
//    var parms = new List<SqlParameter>();
//    var cols = new List<ReportColumnDto>();

//    // SELECT
//    sb.Append("SELECT ");
//    if (def.Top is not null)
//        sb.Append("TOP ").Append(def.Top.Value).Append(' ');

//    for (int i = 0; i < def.Select.Count; i++)
//    {
//        var s = def.Select[i];
//        if (i > 0) sb.Append(", ");
//        sb.Append(s.Expr).Append(" AS [").Append(s.Alias).Append(']');
//        cols.Add(new ReportColumnDto { Name = s.Alias, Field = s.Expr, DataType = "sql", Format = s.Format });
//    }

//    // FROM
//    sb.Append(" FROM ").Append(def.From);

//    // JOINS
//    foreach (var j in def.Joins)
//    {
//        sb.Append(' ').Append(j.Type).Append(" JOIN ").Append(j.Table).Append(" ON ").Append(j.On);
//    }

//    // WHERE (parameterized)
//    if (def.Where.Count > 0)
//    {
//        sb.Append(" WHERE ");
//        for (int i = 0; i < def.Where.Count; i++)
//        {
//            var w = def.Where[i];
//            if (i > 0) sb.Append(" AND ");

//            switch (w.Op.ToLowerInvariant())
//            {
//                case "between":
//                    {
//                        var p1 = new SqlParameter($"@p{i}_from", GetParamValue(runtimeParams, w, "from"));
//                        var p2 = new SqlParameter($"@p{i}_to", GetParamValue(runtimeParams, w, "to"));
//                        parms.AddRange([p1, p2]);
//                        sb.Append($"{w.Field} BETWEEN {p1.ParameterName} AND {p2.ParameterName}");
//                        break;
//                    }
//                case "in":
//                    {
//                        var arr = (GetScalar(w, runtimeParams) as IEnumerable<object?>)?.ToArray() ?? [];//Array.Empty<object?>()
//                        if (arr.Length == 0) sb.Append("1=0"); // nothing selected
//                        else
//                        {
//                            var names = new List<string>(arr.Length);
//                            for (int k = 0; k < arr.Length; k++)
//                            {
//                                var p = new SqlParameter($"@p{i}_{k}", arr[k] ?? DBNull.Value);
//                                parms.Add(p);
//                                names.Add(p.ParameterName);
//                            }
//                            sb.Append($"{w.Field} IN (").Append(string.Join(",", names)).Append(')');
//                        }
//                        break;
//                    }
//                case "like":
//                    {
//                        var p = new SqlParameter($"@p{i}", GetScalar(w, runtimeParams));
//                        parms.Add(p);
//                        sb.Append($"{w.Field} LIKE {p.ParameterName}");
//                        break;
//                    }
//                default: // "=", ">=", "<=", ">"
//                    {
//                        var p = new SqlParameter($"@p{i}", GetScalar(w, runtimeParams));
//                        parms.Add(p);
//                        sb.Append($"{w.Field} {w.Op} {p.ParameterName}");
//                        break;
//                    }
//            }
//        }
//    }

//    // GROUP BY
//    if (def.GroupBy?.Count > 0)
//    {
//        sb.Append(" GROUP BY ").Append(string.Join(", ", def.GroupBy));
//    }

//    // ORDER BY
//    if (def.OrderBy?.Count > 0)
//    {
//        sb.Append(" ORDER BY ");
//        sb.Append(string.Join(", ", def.OrderBy.Select(o => $"{o.Field} {o.Dir}")));
//    }

//    return (sb.ToString(), parms, cols);

//    static object? GetParamValue(IDictionary<string, object?> runtime, FilterDef w, string key)
//    {
//        // prefer runtime override: e.g. createdDateFrom/from UI
//        if (runtime.TryGetValue($"{w.Field}:{key}", out var val)) return val;
//        if (w.Value is JsonElement je && je.ValueKind == JsonValueKind.Object && je.TryGetProperty(key, out var sub))
//            return sub.ValueKind switch
//            {
//                JsonValueKind.String => sub.GetString(),
//                JsonValueKind.Number => sub.GetDecimal(),
//                _ => sub.ToString()
//            };
//        return DBNull.Value;
//    }

//    static object? GetScalar(FilterDef w, IDictionary<string, object?> runtime)
//    {
//        if (runtime.TryGetValue(w.Field, out var val)) return val;
//        return w.Value;
//    }
//}

//private async Task<(Guid fileId, string fileName, string contentType)> GenerateCsvAndStore(
//    Report report,
//    List<ReportColumnDto> cols,
//    List<object?[]> rows,
//    string userId,
//    CancellationToken ct)
//{
//    // 1️⃣ Build CSV text
//    var sb = new StringBuilder();
//    sb.AppendLine(string.Join(",", cols.Select(c => QuoteCsv(c.Name))));

//    foreach (var row in rows)
//    {
//        var csvRow = string.Join(",", row.Select(v => QuoteCsv(v?.ToString() ?? string.Empty)));
//        sb.AppendLine(csvRow);
//    }

//    var csvBytes = Encoding.UTF8.GetBytes(sb.ToString());
//    await using var ms = new MemoryStream(csvBytes);

//    // 2️⃣ Build an in-memory IFormFile with explicit ContentType
//    var fileName = $"{report.Name}-{DateTime.UtcNow:yyyyMMddHHmmss}.csv";

//    var formFile = new FormFile(ms, 0, csvBytes.Length, "report", fileName)
//    {
//        Headers = new HeaderDictionary(),
//        ContentType = "text/csv"
//    };

//    // 3️⃣ Upload the file via your FileService (type = "Report")
//    var file = await _fileService.UploadFile(
//        formFile,
//        type: "Report",
//        userId,
//        documentId: null
//    );

//    // 4️⃣ Return result
//    return (file.FileId, file.FileName, file.ContentType ?? "text/csv");
//}

//// Helper to safely quote CSV fields
//private static string QuoteCsv(string input)
//{
//    if (string.IsNullOrEmpty(input))
//        return string.Empty;

//    // Escape double quotes by doubling them
//    if (input.Contains('"'))
//        input = input.Replace("\"", "\"\"");

//    // If contains commas or line breaks, wrap in quotes
//    if (input.Contains(',') || input.Contains('\n'))
//        return $"\"{input}\"";

//    return input;
//}