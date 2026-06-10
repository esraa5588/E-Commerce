using E_Commerce.Common;
using FluentValidation.Results;

namespace E_Commerce.BLL
{
    public static class ValidationHelper
    {
        public static Dictionary<string, List<Errors>> errors(this ValidationResult validationResult)
        {
            return validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => new Errors
                    {
                        Code = e.ErrorCode,
                        Description = e.ErrorMessage
                    }).ToList()
                );
        }
    }
}
