using System.IO;
using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.features.Asset
{
    public class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
    {
        public DeleteFileCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.AssetId)
                .GreaterThan(0).WithMessage("Vara ID peab olema suurem kui 0.")
                .MustAsync(async (id, ct) => await context.Assets.AnyAsync(a => a.Id == id, ct))
                .WithMessage("Sellist vara andmebaasis ei leitud.");

            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("Faili nimi on kohustuslik.")
                .Must(name => !string.IsNullOrWhiteSpace(name) && Path.GetFileName(name) == name)
                .WithMessage("Vigane faili nimi.");
        }
    }
}