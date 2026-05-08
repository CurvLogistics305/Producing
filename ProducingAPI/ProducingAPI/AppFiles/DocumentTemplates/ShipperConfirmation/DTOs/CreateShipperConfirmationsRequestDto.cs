namespace ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.DTOs
{
    public class CreateShipperConfirmationsRequestDto
    {
        public int OrderId { get; set; }
        public string UserId { get; set; } = "";
        public string? TitlePrefix { get; set; }
        public List<ShipperConfirmationTemplateDataDto> Models { get; set; } = [];
    }
}