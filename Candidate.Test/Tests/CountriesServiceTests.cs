using CandidateApi.Core.Data;
using CandidateApi.Core.Repositories;
using CandidateApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class CountriesServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var ctx = new AppDbContext(options);
        ctx.Users.Add(new CandidateApi.Core.Domain.User { Username = "test", Password = "p", Role = "User" });
        ctx.Countries.Add(new CandidateApi.Core.Domain.Country { Name = "Testland", IsoCode = "TL" });
        ctx.SaveChanges();
        return ctx;
    }

    [Fact]
    public async Task GetAll_ReturnsData()
    {
        using var ctx = CreateContext();
        var repo = new CandidateApi.Core.Repositories.CountryRepository(ctx);
        var service = new CandidateApi.Services.CountryService(repo);
        var list = await service.GetAllAsync();
        Assert.NotEmpty(list);
    }
}