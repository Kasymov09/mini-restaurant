using System.ComponentModel.DataAnnotations;
using ValidationResult = Application.Common.Validations.ValidationResult;

namespace Application.Interfaces;

public interface IValidator<in T>
{
    ValidationResult Validate(T item);
}