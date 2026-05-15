namespace Pintacaritas.WebApi.Catalog;

public sealed record Product(
    string Id,
    string Name,
    string Description,
    string Category,
    decimal Price,
    string Currency,
    string ColorHex,
    string Emoji,
    int Stock);
