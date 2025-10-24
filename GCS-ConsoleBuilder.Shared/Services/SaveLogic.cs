using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using System.Xml.Linq;

#if MAUI
using Microsoft.Maui.Storage;
#endif
using Microsoft.JSInterop;


namespace GCS_ConsoleBuilder.Shared.Services
{
    public class SaveLogic
    {
        public Settings Settings { get; set; } = new Settings();
        public List<Favorite> Favorites { get; set; } = new();
        public List<EnginePlan> EnginePlanning { get; set; } = new();
        public bool Validate(out List<string> errors)
        {
            errors = new List<string>();

            // Validate settings
            if (Settings == null || string.IsNullOrWhiteSpace(Settings.Mode))
                errors.Add("Settings.Mode is missing or invalid.");

            // Validate favorites
            foreach (var fav in Favorites)
            {
                if (!fav.Validate(out var favErrors))
                {
                    errors.AddRange(favErrors.Select(e => $"Favorite {fav.Id}: {e}"));
                }
            }

            // EnginePlanning is optional, but we can still check IDs
            foreach (var plan in EnginePlanning)
            {
                if (string.IsNullOrWhiteSpace(plan.Id))
                    errors.Add("EnginePlan entry has missing Id.");
            }

            return errors.Count == 0;
        }

    }

    public class Settings
    {
        public string Mode { get; set; } = "light"; // default to light mode
    }

    public class Favorite
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "console" or "handheld"
        public string Cpu { get; set; } = string.Empty;
        public string Memory { get; set; } = string.Empty;
        public string Gpu { get; set; } = "none";        // can be "none"
        public string Cartridge { get; set; } = string.Empty;
        public string Storage { get; set; } = "none";    // can be "none"
        public string Case { get; set; } = string.Empty;
        public string Controller { get; set; } = "none"; // "none" for handhelds
        public string Screen { get; set; } = "none";     // "none" for consoles
        public string Name { get; set; } = string.Empty;

        public bool Validate(out List<string> errors)
        {
            errors = new List<string>();
            if (string.IsNullOrWhiteSpace(Id))
                errors.Add("Id is required.");
            if (Type != "console" && Type != "handheld")
                errors.Add("Type must be 'console' or 'handheld'.");
            if (Type == "console" && Screen != "none")
                errors.Add("Console must have Screen = 'none'.");
            if (Type == "handheld" && Controller != "none")
                errors.Add("Handheld must have Controller = 'none'.");
            if (string.IsNullOrWhiteSpace(Name))
                errors.Add("Name is required.");
            return errors.Count == 0;
        }
    }
    public class EnginePlan
    {
        public string Id { get; set; } = string.Empty;
    }
    public class SaveService
    {
        public const string SaveFileName = "ConsoleBuilder.save";
        private string GetSavePath()
        {
        #if BLAZOR
            // Blazor uses download, not file path.
            return SaveFileName;
        #elif MAUI
            // If running on Windows, override to %LOCALAPPDATA%
            if (OperatingSystem.IsWindows())
            {
                var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(folder, SaveFileName);
            }
            else
            {
                // Android, iOS, Mac Catalyst still use sandboxed AppDataDirectory
                var folder = FileSystem.AppDataDirectory;
                return Path.Combine(folder, SaveFileName);
            }
        #else
            // Explicitly use %LOCALAPPDATA% on Windows/desktop
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(folder, SaveFileName);

        #endif
        }
        public SaveLogic CurrentSave { get; private set; }
        private readonly IJSRuntime? _jsRuntime;
        public SaveService(IJSRuntime? jsRuntime = null)
        {
            _jsRuntime = jsRuntime;
            CurrentSave = Initialize();
        }
        public event Action<List<string>>? OnLoadErrors;
        private SaveLogic Initialize()
        {
            try
            {
                var path = GetSavePath();
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    var save = JsonSerializer.Deserialize<SaveLogic>(json);
                    if (save == null)
                    {
                        OnLoadErrors?.Invoke(new List<string> { "Save file was null or unreadable." });
                        return MakeNewSave();
                    }

                    if (save.Validate(out var errors))
                    {
                        return save;
                    }
                    else
                    {
                        OnLoadErrors?.Invoke(errors);
                        return MakeNewSave();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading save: {ex.Message}");
                OnLoadErrors?.Invoke(new List<string> { $"Exception reading save: {ex.Message}" });
            }
            return MakeNewSave();
        }
        private SaveLogic MakeNewSave()
        {
            return new SaveLogic
            {
                Settings = new Settings { Mode = "light" },
                Favorites = new List<Favorite>(),
                EnginePlanning = new List<EnginePlan>()
            };
        }

        public void AddFavorite(string type, string cpu, string memory, string gpu,
                                string cartridge, string storage, string box,
                                string controller, string screen, string name)
        {
            System.Diagnostics.Debug.WriteLine("AddToFavorites called");
            string newId = Guid.NewGuid().ToString();
            var favorite = new Favorite
            {
                Id = newId,
                Type = type,             // "console" or "handheld"
                Cpu = string.IsNullOrWhiteSpace(cpu) ? "none" : cpu,
                Memory = string.IsNullOrWhiteSpace(memory) ? "none" : memory,
                Gpu = string.IsNullOrWhiteSpace(gpu) ? "none" : gpu,
                Cartridge = string.IsNullOrWhiteSpace(cartridge) ? "none" : cartridge,
                Storage = string.IsNullOrWhiteSpace(storage) ? "none" : storage,
                Case = string.IsNullOrWhiteSpace(box) ? "none" : box,
                Controller = string.IsNullOrWhiteSpace(controller) ? "none" : controller,
                Screen = string.IsNullOrWhiteSpace(screen) ? "none" : screen,
                Name = string.IsNullOrWhiteSpace(name) ? "Unnamed_Build" : name.Replace(" ", "_")
            };
            CurrentSave.Favorites.Add(favorite);
        }
        public List<string> ValidateConsole(string formFactor, string? cpu, string? memory, string? cartridge, string? screen = null)
            {
                var missing = new List<string>();
                var label = formFactor.Equals("handheld", StringComparison.OrdinalIgnoreCase)
                    ? "handheld"
                    : "console";
                if (string.IsNullOrWhiteSpace(cpu))
                    missing.Add($"Your {label} is missing a processor");
                if (string.IsNullOrWhiteSpace(memory))
                    missing.Add($"Your {label} is missing memory");
                if (string.IsNullOrWhiteSpace(cartridge))
                    missing.Add($"Your {label} is missing a cartridge");
                if (label == "handheld" && string.IsNullOrWhiteSpace(screen))
                    missing.Add($"Your {label} is missing a screen");
                return missing;
            }


        public async Task SaveToFileAsync()
        {
            Console.WriteLine("SaveToFileAsync called");
            string json = JsonSerializer.Serialize(CurrentSave, new JsonSerializerOptions { WriteIndented = true });

            try
            {
                var path = GetSavePath();
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(path, json);
                #if DEBUG 
                var debugLogPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),"save-debug.log");
                File.AppendAllText(debugLogPath, $"Save called at {DateTime.Now}, wrote {path}{Environment.NewLine}");
                #endif
                System.Diagnostics.Debug.WriteLine($"Save successful: {path}");

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving file: {ex.Message}");
            }
        }
        public static class NameGenerator
        {
            private static readonly string[] FirstWords = new[]
            {
                "Nova","Pixel","Quantum","Hyper","Dream","Titan","Pulse","Zenith","Ember","Arcadia",
                "Fusion","Byte","Omega","Crystal","Warp","Infinity","Retro","Vector","Phantom","Horizon",
                "Star","Apex","Nebula","Circuit","Vortex","Lunar","Solar","Echo","Prism","Atlas","Mythic",
                "Aurora","Obsidian","Spectra","Ion","Celestial","Chrono","Vertex","Nimbus","Radiant","Eclipse",
                "Stellar","Magnetar","Orion","Comet","Ignis","Terra","Volt","Draco","Helix"
            };
            private static readonly string[] SecondWords = new[]
            {
                "Box","Forge","Core","Station","Sphere","Drive","Cast","One","Play","X",
                "Deck","Cube","Pulse","Nova","Engine","Edge","Link","Shift","Dock","Matrix",
                "Stream","Gear","Axis","Frame","Port","Zone","Circuit","Grid","Tower","Vault",
                "Beacon","Channel","Layer","Node","Realm","Signal","Terminal","Vector","Vista","Wave"
            };
            private static readonly Random rng = new();
            public static string GetRandomName()
            {
                var first = FirstWords[rng.Next(FirstWords.Length)];
                var second = SecondWords[rng.Next(SecondWords.Length)];
                return $"{first} {second}";
            }
        }

    }
}