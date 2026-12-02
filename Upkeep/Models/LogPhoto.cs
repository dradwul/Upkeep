namespace Upkeep.Models;

public sealed class LogPhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = "image/jpeg";

    public string DataUrl { get; set; } = string.Empty;
}
