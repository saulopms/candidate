using System.Collections.Generic;

namespace CandidateApi.Core.Domain;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? IsoCode { get; set; }    
}