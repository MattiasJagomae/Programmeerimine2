using System.IO;
using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.features.Asset
{
    public class AddFileCommandValidator : AbstractValidator<AddFileCommand>
    {
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public AddFileCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.AssetId)
                .GreaterThan(0).WithMessage("Vara ID peab olema suurem kui 0.")
                .MustAsync(async (id, ct) => await context.Assets.AnyAsync(a => a.Id == id, ct))
                .WithMessage("Sellist vara andmebaasis ei leitud.");

            RuleFor(x => x.File)
                .NotNull().WithMessage("Fail on kohustuslik.")
                .Must(file => file != null && file.Length > 0)
                .WithMessage("Fail ei tohi olla tühi.")
                .Must(file => file == null || file.Length <= MaxFileSizeBytes)
                .WithMessage("Faili suurus ei tohi ületada 5 MB.")
                .Must(file => file == null || (!string.IsNullOrWhiteSpace(file.FileName) && Path.GetFileName(file.FileName) == file.FileName))
                .WithMessage("Faili nimi on vigane.");
        }
    }
}