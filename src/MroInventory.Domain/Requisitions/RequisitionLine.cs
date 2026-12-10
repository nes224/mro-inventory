namespace MroInventory.Domain.Requisitions;

public class RequisitionLine
{
    public RequisitionLine(int partId, decimal qty)
    {
        if (qty <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(qty), "Quantity must be greater than zero.");
        }

        PartId = partId;
        Qty = qty;
    }

    public int PartId { get; }
    public decimal Qty { get; }
}