namespace MroInventory.Domain.Requisitions;

public class Requisition
{
    private readonly List<RequisitionLine> _lines = new();
    public RequisitionStatus Status { get; private set; } = RequisitionStatus.Draft;
    public IReadOnlyList<RequisitionLine> Lines => _lines;

    public void AddLine(int partId, decimal qty)
    {

        _lines.Add(new RequisitionLine(partId, qty));
    }

    public void Submit()
    {
        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("Requisition must have at least one line.");
        }

        Status = RequisitionStatus.Submitted;
    }
}