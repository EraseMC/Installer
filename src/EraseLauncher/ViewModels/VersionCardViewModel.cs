using EraseLauncher.Models;

namespace EraseLauncher.ViewModels;

public sealed class VersionCardViewModel(MinecraftVersion version) : ObservableObject
{
    private bool _isInstalled;

    public MinecraftVersion Version { get; } = version;
    public string Id => Version.Id;
    public string Artwork => "pack://application:,,,/Assets/" + (Id switch
    {
        "1.16.100" => "practice.jpg",
        "1.18.12" => "anarchy.jpg",
        "1.21.50" => "camp.jpg",
        _ => "night.jpg",
    });
    public string DisplayName => Version.DisplayName;
    public bool IsGdk => Version.Format == PackageFormat.Msixvc;

    public string Subtitle
    {
        get
        {
            var name = DisplayName.EndsWith(" " + Id, StringComparison.OrdinalIgnoreCase)
                ? DisplayName[..^(Id.Length + 1)].TrimEnd()
                : DisplayName;
            if (string.IsNullOrWhiteSpace(name) || name == Id) name = "Minecraft Bedrock";
            return IsGdk ? $"{name} · Requires a Minecraft licence and Gaming Services" : name;
        }
    }

    public string ActionLabel => $"{ActionText} Minecraft {Id}";
    public long DownloadSize => Version.Package.Size + Version.Dependencies.Sum(dependency => dependency.Size);
    public string SizeText => Format.Bytes(DownloadSize);

    public bool IsInstalled
    {
        get => _isInstalled;
        set
        {
            if (SetProperty(ref _isInstalled, value))
            {
                OnPropertyChanged(nameof(ActionText));
                OnPropertyChanged(nameof(ActionLabel));
            }
        }
    }

    public string ActionText => IsInstalled ? "Reinstall" : "Install";
}
