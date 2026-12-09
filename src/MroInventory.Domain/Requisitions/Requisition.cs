namespace MroInventory.Domain.Requisitions;

public class Requisition
{

    private int _lineCount;

    public RequisitionStatus Status { get; private set; } = RequisitionStatus.Draft;

    public void AddLine(int partId, decimal qty)
    {
        _lineCount++;
    }

    public void Submit()
    {
        if (_lineCount == 0)
        {
            throw new InvalidOperationException("Requisition must have at least one line.");
        }

        Status = RequisitionStatus.Submitted;
    }
}