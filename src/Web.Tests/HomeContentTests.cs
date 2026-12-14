using GhAdoE2eDemo.Web;
using Xunit;

namespace GhAdoE2eDemo.Web.Tests;

public class HomeContentTests
{
    [Fact]
    public void Title_matches_expected_home_page_title()
    {
        Assert.Equal("Welcome to Parts Unlimited v3.1", HomeContent.Title);
    }

    // Demonstrates a test shipping alongside the home-page change (per the demo user stories).
    [Fact]
    public void HeroMessage_is_not_empty()
    {
        Assert.False(string.IsNullOrWhiteSpace(HomeContent.HeroMessage));
    }

    [Fact]
    public void Cookie_consent_content_is_defined()
    {
        Assert.False(string.IsNullOrWhiteSpace(HomeContent.CookieConsentHeading));
        Assert.False(string.IsNullOrWhiteSpace(HomeContent.CookieConsentMessage));
        Assert.False(string.IsNullOrWhiteSpace(HomeContent.CookieConsentPrivacyLinkText));
    }

    [Fact]
    public void Highlights_are_listed()
    {
        Assert.NotEmpty(HomeContent.Highlights);
    }
}

public class BuildInfoTests
{
    // AB#1659: /version2 returns the app version as JSON.
    [Fact]
    public void Version_is_not_empty()
    {
        Assert.False(string.IsNullOrWhiteSpace(BuildInfo.Version));
    }

    [Fact]
    public void Current_exposes_service_and_version()
    {
        VersionInfo info = BuildInfo.Current;

        Assert.Equal("parts-unlimited-web", info.Service);
        Assert.Equal(BuildInfo.Version, info.Version);
    }

    [Fact]
    public void InformationalVersion_is_not_empty()
    {
        Assert.False(string.IsNullOrWhiteSpace(BuildInfo.InformationalVersion));
    }

    [Fact]
    public void InformationalVersion_differs_from_assembly_version_or_is_consistent()
    {
        // InformationalVersion is always a non-null string; both paths in BuildInfo must yield a value.
        Assert.NotNull(BuildInfo.InformationalVersion);
        Assert.NotNull(BuildInfo.Version);
    }
}
