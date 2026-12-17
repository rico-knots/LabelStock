using System.ComponentModel.DataAnnotations;
using Foolproof;

namespace LabelStock.Core.Models;

public class StockEntry
{
	public int Id { get; set; }
	
	[RequiredIf("Barcode", null), StringLength(50)]
	public string? LabelId { get; set; }
	
	[RequiredIf("LabelId", null), StringLength(120)]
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
}