namespace Api.Models;

public class Device
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string OperatingSystem { get; set; } = string.Empty;
}