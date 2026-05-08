using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportVersion;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Core.Services.Caches.ReportDataSetCache;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;
using System.Data;
using System.Text.Json;

namespace ProducingAPI.Core.Services.Entities.Implementations.Reports
{
    public class ReportVersionService(IReportVersionRepository versionRepository,
        IReportDataSetCache reportDataSetCache) : IReportVersionService
    {
        private readonly IReportVersionRepository _versionRepository = versionRepository;
        private readonly IReportDataSetCache _reportDataSetCache = reportDataSetCache;

        public async Task<GetReportVersionDto> GetByIdAsync(int id)
        {
            var version = await _versionRepository.GetByIdAsync(id)
                ?? throw new Exception("Report version not found");

            return new GetReportVersionDto
            {
                ReportVersionId = version.ReportVersionId,
                ReportId = version.ReportId,
                VersionNumber = version.VersionNumber,
                DefinitionSnapshotJson = version.DefinitionSnapshotJson,
                CreatedById = version.CreatedById,
                UpdatedById = version.UpdatedById,
                CreatedDate = version.CreatedDate,
                LastUpdatedOn = version.LastUpdatedOn
            };
        }

        public async Task<IEnumerable<GetReportVersionDto>> GetByReportIdAsync(int reportId)
        {
            var versions = await _versionRepository.FindAsync(v => v.ReportId == reportId);
            return versions.Select(v => new GetReportVersionDto
            {
                ReportVersionId = v.ReportVersionId,
                ReportId = v.ReportId,
                VersionNumber = v.VersionNumber,
                DefinitionSnapshotJson = v.DefinitionSnapshotJson,
                CreatedById = v.CreatedById,
                UpdatedById = v.UpdatedById,
                CreatedDate = v.CreatedDate,
                LastUpdatedOn = v.LastUpdatedOn
            });
        }

        public async Task<int> CreateAsync(CreateReportVersionDto dto)
        {
            var version = new ReportVersion
            {
                ReportId = dto.ReportId,
                VersionNumber = dto.VersionNumber,
                DefinitionSnapshotJson = dto.DefinitionSnapshotJson,
                CreatedDate = DateTime.UtcNow
            };

            await _versionRepository.AddAsync(version);
            return version.ReportVersionId;
        }

        public async Task UpdateAsync(int id, UpdateReportVersionDto dto)
        {
            var version = await _versionRepository.GetByIdAsync(id)
                ?? throw new Exception("Report version not found");

            version.VersionNumber = dto.VersionNumber;
            version.DefinitionSnapshotJson = dto.DefinitionSnapshotJson;

            version.UpdatedById = dto.UpdatedById;

            await _versionRepository.UpdateAsync(version);
        }

        public async Task DeleteAsync(int id)
        {
            await _versionRepository.DeleteAsync(id);
        }

        public ReportDefinitionModel ApplyFilters(string userId, Guid datasetId, List<FilterDef> filters)
        {
            if (!_reportDataSetCache.TryGet(userId, datasetId, out var table))
                throw new Exception("Dataset not found or expired");

            var filtered = table.AsEnumerable();

            foreach (var f in filters)
                filtered = filtered.Where(row => Evaluate(row, f));

            return new ReportDefinitionModel
            {
                ReportId = 0,
                ReportName = "Filtered Dataset",
                ExecutedById = userId,
                ExecutedOn = DateTime.UtcNow,
                Columns = [.. table.Columns.Cast<DataColumn>().Select(c => new ReportColumnDto
                {
                    Name = c.ColumnName,
                    Field = c.ColumnName,
                    DataType = c.DataType.Name
                })],
                Rows = [.. filtered.Select(r => r.ItemArray)]
            };
        }

        //private bool Evaluate(DataRow row, FilterDef f)
        //{
        //    //if (!row.Table.Columns.Contains(f.Field)) return true;
        //    if (!row.Table.Columns.Contains(f.Field))
        //    {
        //        // fallback: strip table prefix (Orders.CustomId -> CustomId)
        //        var plain = f.Field.Contains('.') ? f.Field.Split('.').Last() : f.Field;

        //        // or also try underscore style (Orders_CustomId)
        //        var underscored = f.Field.Replace('.', '_');

        //        if (row.Table.Columns.Contains(plain))
        //            f.Field = plain;
        //        else if (row.Table.Columns.Contains(underscored))
        //            f.Field = underscored;
        //        else
        //            return true; // still no match
        //    }

        //    var value = row[f.Field];

        //    return f.Op switch
        //    {
        //        "=" => value?.ToString() == f.Value?.ToString(),
        //        "like" => value?.ToString()?.Contains(f.Value?.ToString(), StringComparison.OrdinalIgnoreCase) == true,
        //        ">=" => Compare(value, f.Value) >= 0,
        //        "<=" => Compare(value, f.Value) <= 0,
        //        ">" => Compare(value, f.Value) > 0,
        //        "<" => Compare(value, f.Value) < 0,
        //        _ => true
        //    };
        //}
        private bool Evaluate(DataRow row, FilterDef f)
        {
            if (string.IsNullOrWhiteSpace(f.Field))
                return true;

            // try to find matching column (qualified, plain, or underscored)
            string? colName = null;
            if (row.Table.Columns.Contains(f.Field))
                colName = f.Field;
            else
            {
                var plain = f.Field.Contains('.') ? f.Field.Split('.').Last() : f.Field;
                var underscored = f.Field.Replace('.', '_');

                if (row.Table.Columns.Contains(plain))
                    colName = plain;
                else if (row.Table.Columns.Contains(underscored))
                    colName = underscored;
            }

            if (colName == null)
                return true; // field not found → skip filter

            var value = row[colName];
            if (value is DBNull)
                value = null;

            // normalize both sides for comparison
            string? valStr = value?.ToString();
            string? filterStr = f.Value?.ToString();

            // apply operation
            return f.Op.ToLowerInvariant() switch
            {
                "=" => string.Equals(valStr, filterStr, StringComparison.OrdinalIgnoreCase),
                "!=" => !string.Equals(valStr, filterStr, StringComparison.OrdinalIgnoreCase),

                "like" => valStr?.Contains(filterStr ?? "", StringComparison.OrdinalIgnoreCase) == true,

                ">" => Compare(value, f.Value) > 0,
                "<" => Compare(value, f.Value) < 0,
                ">=" => Compare(value, f.Value) >= 0,
                "<=" => Compare(value, f.Value) <= 0,

                "between" => IsBetween(value, f.Value),
                "in" => IsIn(value, f.Value),

                _ => true
            };
        }

        private static int Compare(object? a, object? b)
        {
            try
            {
                var da = Convert.ToDecimal(a);
                var db = Convert.ToDecimal(b);

                return da.CompareTo(db);
            }
            catch
            {
                return 0;
            }
        }

        private static bool IsBetween(object? value, object? val)
        {
            if (value == null || val is not JsonElement elem || elem.ValueKind != JsonValueKind.Object)
                return true;

            if (!elem.TryGetProperty("from", out var fromElem) || !elem.TryGetProperty("to", out var toElem))
                return true;

            try
            {
                decimal v = Convert.ToDecimal(value);
                decimal from = Convert.ToDecimal(fromElem.GetDecimal());
                decimal to = Convert.ToDecimal(toElem.GetDecimal());
                return v >= from && v <= to;
            }
            catch
            {
                return true;
            }
        }

        private static bool IsIn(object? value, object? val)
        {
            if (val is JsonElement je && je.ValueKind == JsonValueKind.Array)
            {
                var list = je.EnumerateArray().Select(x => x.ToString()).ToList();
                return list.Contains(value?.ToString(), StringComparer.OrdinalIgnoreCase);
            }

            if (val is IEnumerable<object?> listObj)
                return listObj.Any(v => string.Equals(v?.ToString(), value?.ToString(), StringComparison.OrdinalIgnoreCase));

            // comma-separated string list
            if (val is string s)
            {
                var parts = s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                return parts.Contains(value?.ToString(), StringComparer.OrdinalIgnoreCase);
            }

            return true;
        }
    }
}
