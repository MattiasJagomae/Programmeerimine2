using System;

namespace KooliProjekt.Application.Dto
{
    public class AssetMonthlyDto
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public int AssetId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Quantity { get; set; }
        public decimal Value { get; set; }
        public decimal UnitValue { get; set; }
    }
}