namespace LabelStock.Core.Models;

/// <summary>
/// A label together with its current stock, as the screens show it.
/// This is a read model for the UI; it is separate from the database entity.
/// Only one of <paramref name="LabelId"/> and <paramref name="Barcode"/> has to be filled in.
/// </summary>
/// <param name="BoxUnits">How many units are in one full box (always 1 or more).</param>
public sealed record LabelSummary(
    int Id,
    string? LabelId,
    string? Barcode,
    string Description,
    string Customer,
    int Stock,
    int BoxUnits);
