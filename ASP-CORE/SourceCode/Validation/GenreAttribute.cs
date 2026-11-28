using System.ComponentModel.DataAnnotations;
using _31241026992_HaQuynhNhu.Data;
namespace _31241026992_HaQuynhNhu.Validation;

public class GenreAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (!int.TryParse(value?.ToString(), out int genreID))
            return new ValidationResult(ErrorMessage ?? "Genre không hợp lệ");

        var context = (ApplicationDbContext)validationContext.GetService(typeof(ApplicationDbContext));
        if (context.Genres.Any(genre => genre.ID == genreID))
            return ValidationResult.Success;
        return new ValidationResult(ErrorMessage ?? "Genre không tồn tại");
    }
}
