using Entities;
using Services.Dtos.JobOffers;
using Services.Exceptions;
using Services.JobOffers;
using Services.UserJobOffers;
using Services.UserSkills;

namespace Services.Tests;

public class JobOfferFlowTests : IDisposable
{
    // Skill ids seeded by AppDbContext.
    private const int CSharp = 1;
    private const int Sql = 3;
    private const int Python = 6;

    private readonly TestDb _db = new();
    private readonly JobOfferService _offers;
    private readonly UserSkillService _userSkills;
    private readonly UserJobOfferService _applications;
    private readonly int _companyId;
    private readonly int _userId;

    public JobOfferFlowTests()
    {
        _offers = new JobOfferService(_db.Context);
        _userSkills = new UserSkillService(_db.Context);
        _applications = new UserJobOfferService(_db.Context);

        var company = new Company { Name = "Acme", Website = "https://acme.com", Email = "jobs@acme.com" };
        var user = new User { Name = "Ana", Surname = "Pérez", Email = "ana@example.com", PasswordHash = "x", RoleId = Role.CandidateId };
        _db.Context.AddRange(company, user);
        _db.Context.SaveChanges();

        _companyId = company.CompanyId;
        _userId = user.UserId;
    }

    public void Dispose() => _db.Dispose();

    private Task<JobOfferResponseDto> CreateOffer(string position, params int[] skillIds) =>
        _offers.AddAsync(new JobOfferCreateDto
        {
            CompanyId = _companyId,
            Position = position,
            Description = "Description",
            SkillIds = skillIds.ToList()
        });

    [Fact]
    public async Task AddOffer_ReturnsCompanyAndSkills()
    {
        var offer = await CreateOffer("Backend .NET", CSharp, Sql);

        Assert.Equal("Acme", offer.CompanyName);
        Assert.Equal(new[] { "C#", "SQL" }, offer.Skills.OrderBy(s => s));
    }

    [Fact]
    public async Task AddOffer_WithUnknownSkill_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => CreateOffer("Backend .NET", CSharp, 999));
    }

    [Fact]
    public async Task AddOffer_DuplicatePositionForSameCompany_Throws()
    {
        await CreateOffer("Backend .NET", CSharp);

        await Assert.ThrowsAsync<BusinessException>(() => CreateOffer("backend .net", Sql));
    }

    [Fact]
    public async Task MatchingOffers_ReturnsOnlyOffersSharingAUserSkill()
    {
        await CreateOffer("Backend .NET", CSharp, Sql);
        await CreateOffer("Data Engineer", Python);
        await _userSkills.AddSkillAsync(_userId, CSharp);

        var matches = await _applications.GetOffersMatchingUserSkillsAsync(_userId);

        Assert.Equal("Backend .NET", Assert.Single(matches).Position);
    }

    [Fact]
    public async Task AddSkill_Twice_IsIdempotent()
    {
        await _userSkills.AddSkillAsync(_userId, CSharp);
        await _userSkills.AddSkillAsync(_userId, CSharp);

        Assert.Single(await _userSkills.GetSkillsByUserAsync(_userId));
    }

    [Fact]
    public async Task Apply_Twice_Throws()
    {
        var offer = await CreateOffer("Backend .NET", CSharp);
        await _applications.ApplyAsync(_userId, offer.JobOfferId);

        await Assert.ThrowsAsync<BusinessException>(() => _applications.ApplyAsync(_userId, offer.JobOfferId));
        Assert.Single(await _applications.GetUserJobOffersAsync(_userId));
    }

    [Fact]
    public async Task Apply_ToUnknownOffer_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _applications.ApplyAsync(_userId, 999));
    }
}
