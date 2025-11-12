using System.Collections.Generic;

namespace CandidateApi.Core.DTOs;

public class CountryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? IsoCode { get; set; }
}