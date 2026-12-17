using System.ComponentModel.DataAnnotations;

namespace MovieCatalog.Models;

// Власний серверний атрибут: рік або дата не можуть бути в майбутньому.
public sealed class NotInFutureAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value switch
    {
        null => true,
        int year => year <= DateTime.Today.Year,
        DateTime date => date.Date <= DateTime.Today,
        _ => false
    };
}
