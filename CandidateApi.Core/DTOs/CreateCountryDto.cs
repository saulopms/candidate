using System.Collections.Generic;

namespace CandidateApi.Core.DTOs;

public class CreateCountryDto
{
    public string Name { get; set; } = null!;
    public string? IsoCode { get; set; }   
}