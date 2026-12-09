namespace MroInventory.Domain.Requisitions;

public class Requisition
{
    public void Submit()
    {
        throw new InvalidOperationException("Requisition must have at least one line.");
    }
}