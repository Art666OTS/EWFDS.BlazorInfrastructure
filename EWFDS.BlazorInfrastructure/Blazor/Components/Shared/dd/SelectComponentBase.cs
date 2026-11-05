using Csla;
using Microsoft.AspNetCore.Components;

namespace EWFDS.BlazorInfrastructure.Blazor.Components.Shared.dd;

/// <summary>
/// Abstract base class for dropdown select components.
/// Handles common loading, error handling, and selection logic.
/// </summary>
/// <typeparam name="TItem">The type of entity being selected</typeparam>
public abstract class SelectComponentBase<TItem> : ComponentBase
{
    #region Injected Services

    [Microsoft.AspNetCore.Components.Inject]
    protected IDataPortalFactory DataPortalFactory { get; set; } = default!;

    #endregion Injected Services

    #region Parameters

    /// <summary>
    /// The selected key value. Two-way bindable.
    /// </summary>
    [Parameter]
    public int SelectedKey { get; set; }

    /// <summary>
    /// Event callback invoked when the selected key changes.
    /// </summary>
    [Parameter]
    public EventCallback<int> SelectedKeyChanged { get; set; }

    /// <summary>
    /// When true, the component renders as read-only display text once a value
    /// is selected. When false (default), the dropdown always remains editable
    /// so the user can change their selection.
    /// </summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    #endregion Parameters

    #region Computed State

    /// <summary>
    /// Indicates whether the component should render as display-only plain text
    /// instead of an editable dropdown. Only true when explicitly in read-only
    /// mode and a value has been selected.
    /// </summary>
    protected bool ShowAsPlainText => ReadOnly && SelectedKey > 0;

    #endregion Computed State

    #region Protected Fields (for use in derived .razor files)

    /// <summary>
    /// The list of options for the dropdown.
    /// </summary>
    protected List<SelectOption> Options { get; set; } = [];

    /// <summary>
    /// The currently selected value as a string (for TelerikDropDownList binding).
    /// </summary>
    protected string SelectedValue { get; set; } = string.Empty;

    /// <summary>
    /// The display text for the selected item (shown when SelectedKey > 0).
    /// </summary>
    protected string DisplayText { get; set; } = string.Empty;

    /// <summary>
    /// Error message to display if loading fails.
    /// </summary>
    protected string? ErrorMessage { get; set; }

    /// <summary>
    /// Indicates whether data is currently being loaded.
    /// </summary>
    protected bool IsLoading { get; set; } = true;

    #endregion Protected Fields (for use in derived .razor files)

    #region Abstract Members (must be implemented by derived classes)

    /// <summary>
    /// Gets the default text to display in the dropdown when no item is selected.
    /// </summary>
    protected abstract string DefaultText { get; }

    /// <summary>
    /// Gets a user-friendly name for error messages (e.g., "companies", "suppliers").
    /// </summary>
    protected abstract string EntityName { get; }

    /// <summary>
    /// Loads the items from the data source.
    /// </summary>
    /// <returns>The collection of items, or null if loading fails.</returns>
    protected abstract Task<IEnumerable<TItem>?> LoadItemsAsync();

    /// <summary>
    /// Gets the key value from an item.
    /// </summary>
    protected abstract int GetKey(TItem item);

    /// <summary>
    /// Gets the display text from an item.
    /// </summary>
    protected abstract string GetText(TItem item);

    #endregion Abstract Members (must be implemented by derived classes)

    #region Lifecycle Methods

    protected override async Task OnInitializedAsync()
    {
        await LoadData();
    }

    protected override void OnParametersSet()
    {
        // Sync the dropdown selection when the parent sets/updates SelectedKey
        // (e.g. after an existing record is loaded asynchronously).
        SyncSelection();
    }

    #endregion Lifecycle Methods

    #region Data Loading

    /// <summary>
    /// Loads data and populates the options list.
    /// </summary>
    protected virtual async Task LoadData()
    {
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var items = await LoadItemsAsync();

            if (items == null || !items.Any())
            {
                Options = [];
                DisplayText = string.Empty;
                return;
            }

            // Convert items to SelectOption list
            Options = items
                .Select(item => new SelectOption(GetKey(item).ToString(), GetText(item)))
                .ToList();

            // Sync the selected value/display text now that options are available.
            SyncSelection();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading {EntityName}: {ex.Message}";
            Options = [];
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Synchronizes the dropdown's selected value and display text with the
    /// current SelectedKey parameter. Safe to call before options are loaded.
    /// </summary>
    private void SyncSelection()
    {
        if (SelectedKey > 0)
        {
            SelectedValue = SelectedKey.ToString();
            var match = Options.FirstOrDefault(o => o.Value == SelectedValue);
            if (match != null)
            {
                DisplayText = match.Text;
            }
        }
        else
        {
            SelectedValue = string.Empty;
            DisplayText = string.Empty;
        }
    }

    #endregion Data Loading

    #region Event Handlers

    /// <summary>
    /// Handles value changes from the dropdown.
    /// </summary>
    protected async Task OnValueChanged(string val)
    {
        SelectedValue = val;

        if (int.TryParse(val, out int key))
        {
            // Set DisplayText so it shows when SelectedKey > 0
            var match = Options.FirstOrDefault(o => o.Value == val);
            DisplayText = match?.Text ?? string.Empty;

            await SelectedKeyChanged.InvokeAsync(key);
        }
        else
        {
            DisplayText = string.Empty;
            await SelectedKeyChanged.InvokeAsync(0);
        }
    }

    #endregion Event Handlers

    #region Models

    /// <summary>
    /// Dropdown option record for TelerikDropDownList binding.
    /// </summary>
    protected sealed record SelectOption(string Value, string Text);

    #endregion Models
}
