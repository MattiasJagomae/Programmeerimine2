using System;

namespace KooliProjekt.Application.Dto
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public string PortfolioName { get; set; }
        public string AssetName { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }
}