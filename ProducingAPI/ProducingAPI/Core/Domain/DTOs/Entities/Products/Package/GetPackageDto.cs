namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Package
{
    public class GetPackageDto
    {
        public int PackageId { get; set; }
        public double Height { get; set; }
        public double Width { get; set; }
        public double Length { get; set; }
        public string Unit { get; set; }
        public string PackageUnit { get; set; }
        public int Qty { get; set; }
        public int Ti { get; set; }
        public int High { get; set; }
        public bool IsBaseUnit { get; set; }
        public bool IsStackable { get; set; }
        public int MaxStackCount { get; set; }
        public string Nmfc { get; set; }
        public string NmfcSub { get; set; }
        public string FreightClass { get; set; }

        // Injected related entities
        public int PackageValueId { get; set; }
        public int TemperatureId { get; set; }
        public int PackageVolumeId { get; set; }

        //NOTE: qeto dyja nuk po dihen
        public ICollection<int> ProductDetailIds { get; set; }
        public ICollection<int> WeightIds { get; set; }

        public bool Deleted { get; set; }
    }
}
