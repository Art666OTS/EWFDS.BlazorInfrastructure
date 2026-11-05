using EWFDSBL8.Library.PickPack.Services;
using EWFDSBL8.Library.Shared;
using Microsoft.AspNetCore.Components;

namespace EWFDS.BlazorInfrastructure.Blazor.Components.Shared.dd;

/// <summary>
/// Bin Type dropdown component using SelectComponentBase.
/// </summary>
public partial class BinTypeSelect : SelectComponentBase<LookupOption>
{
    [Inject]
    private IBinLocFormService BinLocFormService { get; set; } = default!;

    protected override string DefaultText => "Select Type";
    protected override string EntityName => "bin types";
    protected override int GetKey(LookupOption item) => int.TryParse(item.Value, out var key) ? key : 0;
    protected override string GetText(LookupOption item) => item.Text;

    protected override async Task<IEnumerable<LookupOption>?> LoadItemsAsync()
    {
        return await BinLocFormService.GetBinTypesAsync();
    }
}
