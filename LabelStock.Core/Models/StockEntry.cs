using System.ComponentModel.DataAnnotations;

namespace LabelStock.Core.Models;

public class StockEntry : IValidatableObject
{
	public int Id { get; set; }
	
	[StringLength(50)]
	public string? LabelId { get; set; }
	
	[StringLength(120)]
	public string? Barcode { get; set; }
	
	[Required, StringLength(50)]
	public string Customer { get; set; }
	
	[Required, StringLength(50)]
	public string Description { get; set; }
	public int Stock { get; set; }
	
	[Required]
	public int BoxUnits { get; private set; }
	public bool Locked { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public StockEntry(string? labelId, string? barcode, string customer, string description, int stock, int boxUnits, bool locked)
    {
	    LabelId = labelId;
	    Barcode = barcode;
	    Customer = customer;
	    Description = description;
        Stock = stock;
        BoxUnits = boxUnits;
        Locked = locked;
    }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
	    if (string.IsNullOrWhiteSpace(LabelId) && string.IsNullOrWhiteSpace(Barcode))
	    {
		    yield return new ValidationResult(
			    "Either LabelId or Barcode must be provided.",
			    new[] { nameof(LabelId), nameof(Barcode) });
	    }
    }
}