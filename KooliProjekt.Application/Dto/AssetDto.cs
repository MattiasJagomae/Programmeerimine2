namespace KooliProjekt.Application.DTOs
{
    public class AssetDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Symbol { get; set; }
        public string Currency { get; set; }
        public int AssetClassId { get; set; }
        public string AssetClassName { get; set; }
        public bool IsActive { get; set; }
    }
}