namespace BobaShop.Application.Common.Exceptions;

public sealed class ValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("Dữ liệu không hợp lệ.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
