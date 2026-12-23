namespace Upkeep.Models;

/// <summary>An open task together with the category and asset it belongs to.</summary>
public sealed record MaintenanceReminder(Category Category, SubCategory SubCategory, LogEntry Entry);
