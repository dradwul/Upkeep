using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Stil.Blazor;
using Stil.Blazor.Components;
using Upkeep.Components;
using Upkeep.Models;

namespace Upkeep.Pages;

/// <summary>The debts on the overview: what I owe others, and what others owe me.</summary>
public partial class Home
{
    private const int MaxDebts = 2000;
    private List<Debt> debts = [];

    [Inject]
    private IStilDialogService Dialogs { get; set; } = null!;

    private List<Debt> GetDueDebts(DateOnly today) => SortDebts(debts.Where(debt => debt.IsDue(today)));

    private List<Debt> GetWaitingDebts(DateOnly today, DebtDirection direction) =>
        SortDebts(debts.Where(debt => !debt.IsPaid && !debt.IsDue(today) && debt.Direction == direction));

    private List<Debt> GetPaidDebts() =>
        debts.Where(debt => debt.IsPaid).OrderByDescending(debt => debt.PaidDate).ToList();

    private decimal GetOpenDebtTotal(DebtDirection direction) =>
        debts.Where(debt => !debt.IsPaid && debt.Direction == direction).Sum(debt => debt.Amount);

    private static List<Debt> SortDebts(IEnumerable<Debt> source) =>
        source
            .OrderByDescending(debt => debt.Priority)
            .ThenBy(debt => debt.ReminderDate ?? DateOnly.MaxValue)
            .ThenBy(debt => debt.CreatedDate)
            .ToList();

    private Task OpenAddDebt() => OpenDebtForm(null);

    private Task OpenDebtForm(Debt? debt) =>
        Dialogs.OpenAsync<DebtForm>(debt is null ? "Ny skuld" : "Ändra skuld", new Dictionary<string, object?>
        {
            [nameof(DebtForm.Debt)] = debt,
            [nameof(DebtForm.People)] = debts
                .Select(item => item.Person)
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .Order(StringComparer.CurrentCultureIgnoreCase)
                .ToList(),
            [nameof(DebtForm.Save)] = (Func<Debt, Task<bool>>)(changed => SaveDebts(debts
                .Where(item => item.Id != changed.Id)
                .Append(changed)
                .ToList()))
        });

    /// <summary>Asks first: a debt is only marked as paid after a yes.</summary>
    private async Task PayDebt(Debt debt)
    {
        var confirmed = await Dialogs.ConfirmAsync("Är skulden betald?", DebtText.PaidQuestion(debt),
            new StilConfirmOptions { ConfirmText = "Ja, betald", CancelText = "Inte än" });
        if (confirmed)
        {
            await ChangeDebt(debt, changed => changed.PaidDate = DateOnly.FromDateTime(DateTime.Today));
        }
    }

    private Task ReopenDebt(Debt debt) => ChangeDebt(debt, changed => changed.PaidDate = null);

    private Task PostponeDebt(Debt debt) =>
        ChangeDebt(debt, changed => changed.ReminderDate = DateOnly.FromDateTime(DateTime.Today).AddDays(7));

    private async Task DeleteDebt(Debt debt)
    {
        var confirmed = await Dialogs.ConfirmAsync("Ta bort skulden?", $"{DebtText.Title(debt)}. Den försvinner helt och går inte att få tillbaka.",
            new StilConfirmOptions { ConfirmText = "Ta bort", CancelText = "Avbryt", ConfirmVariant = StilVariant.Danger });
        if (confirmed && !await SaveDebts(debts.Where(item => item.Id != debt.Id).ToList()))
        {
            ShowDebtError();
        }
    }

    private async Task ChangeDebt(Debt debt, Action<Debt> change)
    {
        var changed = new Debt
        {
            Id = debt.Id,
            Direction = debt.Direction,
            Person = debt.Person,
            Amount = debt.Amount,
            Note = debt.Note,
            Priority = debt.Priority,
            CreatedDate = debt.CreatedDate,
            ReminderDate = debt.ReminderDate,
            PaidDate = debt.PaidDate
        };
        change(changed);
        if (!await SaveDebts(debts.Select(item => item.Id == debt.Id ? changed : item).ToList()))
        {
            ShowDebtError();
        }
    }

    /// <summary>Saves the new list and shows it only if it could be stored.</summary>
    private async Task<bool> SaveDebts(List<Debt> changed)
    {
        try
        {
            await LogService.SaveDebtsAsync(changed);
        }
        catch (JSException)
        {
            return false;
        }

        debts = changed;
        StateHasChanged();
        return true;
    }

    private void ShowDebtError()
    {
        SetBackupMessage("Skulden kunde inte sparas. Kontrollera lagringsutrymmet och försök igen.", true);
        StateHasChanged();
    }

    private static void ValidateDebts(List<Debt>? restored)
    {
        if (restored is null)
        {
            return;
        }

        var ids = new HashSet<Guid>();
        if (restored.Count > MaxDebts || restored.Any(debt =>
                debt is null || debt.Id == Guid.Empty || !ids.Add(debt.Id) ||
                string.IsNullOrWhiteSpace(debt.Person) || debt.Person.Length > 60 ||
                debt.Note is null || debt.Note.Length > 200 ||
                debt.Amount is <= 0 or > 100000000 ||
                !Enum.IsDefined(debt.Direction) || !Enum.IsDefined(debt.Priority)))
        {
            throw new InvalidDataException("Säkerhetskopian innehåller ogiltiga skulder.");
        }
    }
}
