namespace Application.Exceptions;

public sealed class ProductLookupValidationException(string reason) : Exception(reason);
