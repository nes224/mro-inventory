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

    [Fact]
    public void Submit_WithOneLine_ChangesStatusToSubmitted()
    {
        var requisition = new Requisition();
        requisition.AddLine(partId: 1, qty: 2);

        requisition.Submit();

        Assert.Equal(RequisitionStatus.Submitted, requisition.Status);
    }
}