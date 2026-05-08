namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL
{
    public sealed class ReportDefinitionModel
    {
        public required int ReportId { get; init; }
        public required string ReportName { get; init; }
        public required string ExecutedById { get; init; }
        public required DateTime ExecutedOn { get; init; }

        // Table-like data
        public required List<ReportColumnDto> Columns { get; init; } = [];
        public required List<object?[]> Rows { get; init; } = [];

        // Optional: precomputed aggregates / group totals
        public Dictionary<string, decimal>? Totals { get; init; }

        // If you also generated a file in this run
        public Guid? FileId { get; init; }
        public string? FileName { get; init; }
        public string? ContentType { get; init; }
    }

    public sealed class ReportColumnDto
    {
        public required string Name { get; init; }      // e.g. "Salesperson"
        public required string Field { get; init; }     // e.g. "Salesperson" or "u.FullName"
        public required string DataType { get; init; }  // e.g. "nvarchar", "int", "money", "datetime"
        public string? Format { get; init; }            // e.g. "currency", "percent", "date"
    }

    //NOTE: might become an entity later on
    public class ReportParameter
    {
        public int ReportParameterId { get; set; }
        public int ReportId { get; set; }
        public string Name { get; set; }          // "i.ShipDate"
        public string Label { get; set; }         // "Ship Date"
        public string Type { get; set; }          // "date" | "text" | "number" | "select"
        public string Operator { get; set; }      // "between", "=", "in", etc.
        public bool Required { get; set; }
    }

    public sealed class ReportQueryDefinition
    {
        public required string From { get; init; } = string.Empty;            // e.g. "Invoices i"
        public List<JoinDef> Joins { get; init; } = [];       // allowed joins
        public List<SelectDef> Select { get; init; } = [];    // columns
        public List<FilterDef> Where { get; init; } = [];     // filters -> parameters
        public List<string> GroupBy { get; init; } = [];      // optional
        public List<OrderDef> OrderBy { get; init; } = [];    // optional
        public int? Top { get; init; }                         // optional
    }

    public sealed class JoinDef
    {
        public required string Type { get; init; }   // "INNER" | "LEFT"
        public required string Table { get; init; }  // "Customers c"
        public required string On { get; init; } = default!;     // "i.CustomerId = c.CustomerId"
    }

    public sealed class SelectDef
    {
        public required string Expr { get; init; }   // "u.FirstName + ' ' + u.LastName"
        public required string Alias { get; init; }  // "Salesperson"
        public string? Format { get; init; }         // "currency" | "percent" | "date"
    }

    public sealed class FilterDef
    {
        public required string Field { get; init; }      // "i.ShipDate"
        public required string Op { get; init; }         // "=" | ">=" | "<=" | "between" | "in" | "like"
        public object? Value { get; init; }              // scalar or { from, to } or array
    }

    public sealed class OrderDef
    {
        public required string Field { get; init; }
        public required string Dir { get; init; }        // "ASC" | "DESC"
    }
}
