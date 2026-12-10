namespace MroInventory.Domain.Requisitions;

public class RequisitionLine
{
    public RequisitionLine(int partId, decimal qty)
    {
        PartId = partId;
        Qty = qty;
    }

    public int PartId { get; }
    public decimal Qty { get; }
}