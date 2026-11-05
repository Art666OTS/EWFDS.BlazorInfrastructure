using EWFDSBL8BusinessLibrary;

namespace EWFDS.BlazorInfrastructure.Blazor.Components.Shared.dd;

/// <summary>
/// Sub Inventory dropdown component using SelectComponentBase.
/// Key is the SubInventory ID; display value is the Code.
/// </summary>
public partial class SubInventorySelect : SelectComponentBase<SubInventoryInfo>
{
    protected override string DefaultText => "Select Sub Inventory";
    protected override string EntityName => "sub inventories";
    protected override int GetKey(SubInventoryInfo item) => item.ID;
    protected override string GetText(SubInventoryInfo item) => item.Code;

    protected override async Task<IEnumerable<SubInventoryInfo>?> LoadItemsAsync()
    {
        var portal = DataPortalFactory.GetPortal<SubInventoryList>();
        return await portal.FetchAsync();
    }
}