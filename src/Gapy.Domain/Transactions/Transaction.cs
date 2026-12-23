namespace Gapy.Domain.Transactions;

public sealed record Transaction(
    Guid Id,
    DateOnly PostedOn,
    Money Amount,
    string OriginalDescription,
    Guid? CategoryId);
