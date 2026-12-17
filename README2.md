# LabelStock UI v2: new fields, box buttons, Edit screen

Unzip inside the solution folder and overwrite when asked. Folder names match the solution.

## Files in this zip
- LabelStock.Core: `Models/LabelSummary.cs`, `Abstractions/ILabelService.cs`, `Services/LabelService.cs`
- LabelStock.Desktop: `ViewModels/*`, `Views/*` (new: `EditLabelView`, `LabelFormFields`), `Demo/*`

## 3 things to do by hand (I did not overwrite these, you changed them)
1. Delete `LabelStock.Core/Models/LabelKind.cs` (Fruit/Vegetable is gone), and any other use of it.
2. In `App.axaml.cs`, next to the other view models, add:
   `services.AddTransient<EditLabelViewModel>();`
3. In `Views/MainWindow.axaml`, inside `<Window.DataTemplates>`, add:
   ```xml
   <DataTemplate DataType="vm:EditLabelViewModel">
       <views:EditLabelView />
   </DataTemplate>
   ```
If you no longer use the in-memory demo, delete the `Demo/` folder from the zip after unzipping.

## Check these (I could not see your StockEntry, and could not compile here)
- `StockEntry` needs the properties `Id, LabelId, Barcode, Customer, Description, Stock, BoxUnits, UpdatedAt`
  and the 7-argument constructor you already use.
- `LabelService.UpdateAsync` sets `UpdatedAt` with `DateTime.UtcNow`. If it is a `DateTimeOffset`, use `DateTimeOffset.UtcNow`.
- `LabelSummary` no longer has `CreatedAt` (the screens do not use it) but now has `Customer`.

## Changes I made to your LabelService
- Duplicate check: a label without a barcode used to count as a duplicate of every other label without one
  (`Barcode == null` matches null). It now only checks values that are filled in, for both ID and barcode.
- Exact match now also works for an ID.
- Search uses `EF.Functions.Like` (case-insensitive on SQLite; `Contains` is case-sensitive there) and also searches Customer.
- Queries use one `Expression` mapping, so SQL only reads the columns needed.
- New `UpdateAsync` for the Edit screen. Validation also lives in the service as a safety net.

## Behaviour
- Units per box is required (1 or more). The box buttons add or remove that many.
- New/Edit label: at least one of ID and Barcode, plus Description, Customer, Units per box. Stock may be left empty (= 0).
- Admin > Edit opens the Edit screen; saving returns to Admin.
