using System;

namespace KooliProjekt.Application.Dto
{
    public class PortfolioDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public decimal InitialValue { get; set; }
        public decimal CurrentValue { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}