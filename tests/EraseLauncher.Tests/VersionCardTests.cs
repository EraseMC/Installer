using EraseLauncher.Models;
using EraseLauncher.ViewModels;

namespace EraseLauncher.Tests;

public sealed class VersionCardTests
{
    private static VersionCardViewModel Card(string name, PackageFormat format = PackageFormat.Appx) =>
        new(new MinecraftVersion
        {
            Id = "1.21.50",
            DisplayName = name,
            Format = format,
            Package = new DownloadArtifact { FileName = "game.appx", Sha256 = new string('0', 64) }
        });

    [Theory]
    [InlineData("Minecraft Bedrock 1.21.50", "Minecraft Bedrock")]
    [InlineData("1.21.50", "Minecraft Bedrock")]
    [InlineData("Custom build", "Custom build")]
    [InlineData("Experimental 1.21.50 preview", "Experimental 1.21.50 preview")]
    public void SubtitleOnlyRemovesRedundantVersionSuffix(string name, string expected) =>
        Assert.Equal(expected, Card(name).Subtitle);

    [Fact]
    public void GdkRequirementsRemainVisible()
    {
        var card = Card("Minecraft Bedrock 1.21.50", PackageFormat.Msixvc);
        Assert.Contains("licence", card.Subtitle);
        Assert.Contains("Gaming Services", card.Subtitle);
    }

    [Fact]
    public void AccessibleActionTracksInstalledVersion()
    {
        var card = Card("Minecraft Bedrock");
        var changes = new List<string?>();
        card.PropertyChanged += (_, e) => changes.Add(e.PropertyName);
        Assert.Equal("Install Minecraft 1.21.50", card.ActionLabel);
        card.IsInstalled = true;
        Assert.Contains(nameof(card.ActionLabel), changes);
        Assert.Equal("Reinstall Minecraft 1.21.50", card.ActionLabel);
    }
}
