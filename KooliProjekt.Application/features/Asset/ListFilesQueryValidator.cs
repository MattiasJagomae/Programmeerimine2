using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.features.Asset
{
    public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
    {
        public ListFilesQueryValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.AssetId)
                .GreaterThan(0).WithMessage("Vara ID peab olema suurem kui 0.")
                .MustAsync(async (id, ct) => await context.Assets.AnyAsync(a => a.Id == id, ct))
                .WithMessage("Sellist vara andmebaasis ei leitud.");
        }
    }
}