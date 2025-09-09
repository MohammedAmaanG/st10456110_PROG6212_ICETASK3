using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookLibrary
{
    public static class ValidationHelper
    {
        public static List<ValidationResult> Validate(object obj)
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(obj);
            Validator.TryValidateObject(obj, context, validationResults, true);
            return validationResults;
        }
    }
}