using MroInventory.Domain.Requisitions;

namespace MroInventory.Tests.Requisitions;

public class RequisitionTests
{
    [Fact]
    public void Submit_WhenNoLines_Throws()
    {
        var requisition = new Requisition();
        var act = () => requisition.Submit();
        Assert.Throws<InvalidOperationException>(act);
    }
}