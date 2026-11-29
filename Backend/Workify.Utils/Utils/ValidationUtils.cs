using Workify.Utils.Exceptions;

namespace Workify.Utils.Utils;

public static class ValidationUtils
{
    public static void ThrowIfAny(IDictionary<string, string[]> errors)
    {
        if (errors.Any())
            throw new RequestValidationException(errors);
    }
}