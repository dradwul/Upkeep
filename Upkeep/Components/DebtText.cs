using System.Globalization;
using Upkeep.Models;

namespace Upkeep.Components;

/// <summary>How debts are written, on the overview, in questions and in the calendar file.</summary>
public static class DebtText
{
    private static readonly CultureInfo SwedishCulture = CultureInfo.GetCultureInfo("sv-SE");

    public static string Amount(decimal amount) =>
        amount.ToString(decimal.Truncate(amount) == amount ? "N0" : "N2", SwedishCulture) + " kr";

    public static string Title(Debt debt) => debt.Direction == DebtDirection.IOwe
        ? $"Jag är skyldig {debt.Person} {Amount(debt.Amount)}"
        : $"{debt.Person} är skyldig mig {Amount(debt.Amount)}";

    public static string PaidQuestion(Debt debt) => debt.Direction == DebtDirection.IOwe
        ? $"Har du betalat tillbaka {Amount(debt.Amount)} till {debt.Person}?"
        : $"Har {debt.Person} betalat tillbaka {Amount(debt.Amount)} till dig?";

    public static string Date(DateOnly date, DateOnly today) =>
        date.ToString(date.Year == today.Year ? "d MMM" : "d MMM yyyy", SwedishCulture);
}
