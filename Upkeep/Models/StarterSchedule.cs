namespace Upkeep.Models;

/// <summary>A suggested task: what to do, how often, and when it is first due.</summary>
public sealed record StarterTask(string Title, decimal Interval, RepeatIntervalUnit Unit, string Notes)
{
    /// <summary>Days from today to the first date, for tasks that do not belong to a season.</summary>
    public int StartsInDays { get; init; }

    /// <summary>The day of the year for seasonal tasks, as month and day.</summary>
    public (int Month, int Day)? Season { get; init; }

    /// <summary>False for tasks that only suit some homes or cars.</summary>
    public bool IsSelected { get; init; } = true;

    public DateOnly FirstDate(DateOnly today)
    {
        if (Season is not var (month, day))
        {
            return today.AddDays(StartsInDays);
        }

        var date = new DateOnly(today.Year, month, day);
        return date < today ? date.AddYears(1) : date;
    }

    public LogEntry ToEntry(DateOnly firstDate)
    {
        var entry = new LogEntry
        {
            Title = Title,
            Notes = Notes,
            IsTask = true,
            FollowUpDate = firstDate,
            RepeatIntervalValue = Interval,
            RepeatIntervalUnit = Unit,
            IsSampleData = false
        };
        entry.RecurrenceSeriesId = entry.Id;
        return entry;
    }
}

/// <summary>Ready-made maintenance for one kind of asset.</summary>
public sealed record StarterSchedule(
    AssetType AssetType, string Label, string AssetName, string CategoryName, string CategoryIcon, IReadOnlyList<StarterTask> Tasks)
{
    private const RepeatIntervalUnit Months = RepeatIntervalUnit.Months;
    private const RepeatIntervalUnit Years = RepeatIntervalUnit.Years;

    public static readonly StarterSchedule Home = new(AssetType.Property, "Hus", "Huset", "Bostäder", "house",
    [
        new("Testa brandvarnarna", 1, Months, "Tryck på testknappen på varje brandvarnare. Boverket rekommenderar en gång i månaden.") { StartsInDays = 3 },
        new("Testa jordfelsbrytaren", 6, Months, "Tryck på knappen märkt T. Strömmen ska brytas direkt. Gör den inte det, kontakta en elinstallatör. Elsäkerhetsverket rekommenderar minst två gånger om året.") { StartsInDays = 7 },
        new("Rengör köksfläktens filter", 3, Months, "Fett i filtret gör fläkten sämre och ökar brandrisken.") { StartsInDays = 14 },
        new("Rensa golvbrunnarna", 3, Months, "Ta upp gallret och vattenlåset och spola rent.") { StartsInDays = 21 },
        new("Byt eller rengör ventilationsfilter", 6, Months, "Gäller hus med till exempel FTX eller frånluftsvärmepump. Följ tillverkarens anvisning.") { StartsInDays = 30 },
        new("Motionera avstängningsventilerna", 1, Years, "Vrid huvudkranen och kranarna vid diskho och toalett fram och tillbaka så att de inte kärvar.") { StartsInDays = 45 },
        new("Frosta av frysen", 1, Years, "Enklast en kall vinterdag när maten kan stå ute.") { Season = (1, 20) },
        new("Kontrollera vinden", 1, Years, "Titta efter fukt, mögel och spår av läckage, särskilt runt genomföringar.") { Season = (2, 15) },
        new("Kontrollera taket", 1, Years, "Titta från marken, gärna med kikare, efter trasiga pannor och lös plåt. Anlita någon om du behöver upp på taket.") { Season = (4, 25) },
        new("Kontrollera fasad och fönster", 1, Years, "Titta efter sprickor, flagnande färg och mjukt trä.") { Season = (5, 15) },
        new("Kontrollera värmesystemet", 1, Years, "Läs av trycket och lufta elementen innan det blir kallt.") { Season = (9, 15) },
        new("Stäng av och töm utekranen", 1, Years, "Vattnet kan annars frysa och spränga röret.") { Season = (10, 15) },
        new("Rensa hängrännor och stuprör", 1, Years, "Vänta tills löven har fallit.") { Season = (11, 5) },
        new("Jämför el och hemförsäkring", 1, Years, "Kontrollera pris, bindningstid och att försäkringen stämmer med huset.") { StartsInDays = 90 },
        new("Boka sotning", 1, Years, "För hus med eldstad. Kommunen bestämmer hur ofta, så ändra intervallet efter ditt protokoll.") { Season = (9, 1), IsSelected = false },
        new("Mät radon", 10, Years, "Rekommenderas minst vart tionde år och efter ombyggnad. Mät under eldningssäsongen. Sätt datumet till tio år efter din senaste mätning.") { Season = (10, 10), IsSelected = false }
    ]);

    public static readonly StarterSchedule Car = new(AssetType.Vehicle, "Bil", "Bilen", "Bilar", "car-front",
    [
        new("Boka besiktning", 14, Months, "Ändra till bilens eget datum. En nyare bil har längre tid på sig: första besiktningen inom 36 månader och den andra inom 24.") { StartsInDays = 30 },
        new("Kontrollera däcktrycket", 3, Months, "Mät när däcken är kalla. Rätt tryck står i instruktionsboken och ofta i dörrkarmen.") { StartsInDays = 7 },
        new("Kontrollera lampor och spolarvätska", 3, Months, "Gå runt bilen med ljuset på.") { StartsInDays = 14 },
        new("Lämna bilen på service", 1, Years, "Följ servicebokens tid och miltal om de säger något annat.") { StartsInDays = 60 },
        new("Byt kupéfilter", 1, Years, "Följ serviceboken om den säger något annat.") { StartsInDays = 120 },
        new("Byt till sommardäck", 1, Years, "Vänta tills vinterväglaget är över. Kontrollera mönsterdjupet.") { Season = (4, 10) },
        new("Byt torkarblad", 1, Years, "Byt tidigare om de lämnar ränder.") { Season = (10, 1) },
        new("Byt till vinterdäck", 1, Years, "Krävs vid vinterväglag 1 december–31 mars. Kontrollera mönsterdjupet.") { Season = (11, 15) },
        new("Jämför bilförsäkringen", 1, Years, "Kontrollera pris, självrisk och körsträcka.") { StartsInDays = 90 },
        new("Byt bromsvätska", 2, Years, "Vanligt intervall, men följ serviceboken.") { StartsInDays = 180, IsSelected = false },
        new("Kontrollera rostskyddet", 2, Years, "Titta i hjulhus, balkar och dörrkanter.") { Season = (5, 20), IsSelected = false }
    ]);

    public static readonly IReadOnlyList<StarterSchedule> All = [Home, Car];
}

/// <summary>What was chosen in the form: the tasks with their first dates, and the asset they belong to.</summary>
public sealed record StarterChoice(StarterSchedule Schedule, Guid? AssetId, string AssetName, IReadOnlyList<LogEntry> Entries);
