using TS.App.Shared.DTOs;

namespace TS.App.RequestLogic.DTOs;

public class DriverCandidateInfo
{
    public Guid Id { get; set; }
    public int Price { get; init; }
    public double? Rating { get; init; }
    public CarInfo? Car { get; init; }
    public string? FirstName { get; init; }
    public string? SecondName { get; init; }
    public bool? IsMe {get; init;}
}