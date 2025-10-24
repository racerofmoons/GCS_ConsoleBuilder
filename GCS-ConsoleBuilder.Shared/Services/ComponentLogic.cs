using GCS_ConsoleBuilder.Shared.Services;
using GCS_ConsoleBuilder.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using System.Reflection.Metadata.Ecma335;
using System.Diagnostics.Contracts;


namespace GCS_ConsoleBuilder.Shared.Services

{
    public class ComponentLogic
{   
    public int CurrentComputeTotal { get; private set; }
    public int CurrentGraphicsTotal { get; private set; }
    public int CurrentUnlockTotal { get; private set; }
    public int CurrentDevelopment { get; private set; }
    public int CurrentManfCost { get; private set; }
    public int CurrentGeneration { get; private set; }
    public ReleaseDate CurrentReleaseDate { get; private set; } = new ReleaseDate { year = 0, month = 0 };

    public List<Component> cpus = new();
    public List<Component> memory = new();
    public List<Component> gpus = new();
    public List<Component> cartridges = new();
    public List<Component> storage = new();
    public List<Component> cases = new();
    public List<Component> controllers = new();
    public List<Component> screens = new();

    public async Task OnInitializedAsync(int[] allowedCompatibilities)
        {
        var allComponents = await ComponentLoader.LoadAsync();

        cpus = allComponents
            .Where(c => c.type == "CPU" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();

        memory = allComponents
            .Where(c => c.type == "Memory" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();

        gpus = allComponents
            .Where(c => c.type == "GPU" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();

        cartridges = allComponents
            .Where(c => c.type == "Cartridge" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();

        storage = allComponents
            .Where(c => c.type == "Storage" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();

        controllers = allComponents
            .Where(c => c.type == "Controller" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();

        cases = allComponents
            .Where(c => c.type == "Case" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();

        screens = allComponents
            .Where(c => c.type == "Screen" && allowedCompatibilities.Contains(c.compatibility))
            .OrderByDescending(c => c.release_date.year)
            .ThenByDescending(c => c.release_date.month)
            .ToList();
        }
    
    public string? selectedCPUName;
        public Component? selectedCPU =>
        cpus.FirstOrDefault(c => c.name == selectedCPUName);
    public string? selectedMemoryName;
        public Component? selectedMemory =>
        memory.FirstOrDefault(c => c.name == selectedMemoryName);
    public string? selectedGPUName;
        public Component? selectedGPU =>
        gpus.FirstOrDefault(c => c.name == selectedGPUName);
    public string? selectedCartridgeName;
        public Component? selectedCartridge =>
        cartridges.FirstOrDefault(c => c.name == selectedCartridgeName);
    public string? selectedStorageName;
        public Component? selectedStorage =>
        storage.FirstOrDefault(c => c.name == selectedStorageName);
    public string? selectedCaseName;
        public Component? selectedCase =>
        cases.FirstOrDefault(c => c.name == selectedCaseName);
    public string? selectedControllerName;
        public Component? selectedController =>
        controllers.FirstOrDefault(c => c.name == selectedControllerName);
    public string? selectedScreenName;
        public Component? selectedScreen =>
        screens.FirstOrDefault(c => c.name == selectedScreenName);


    public string FormatComponentOption(Component c)
        {
            var name = c.name;
            var date = FormatDate(c.release_date).PadRight(10);
            var gen = $"gen: {c.generation}".PadRight(10);
            return $"{gen} | {date} | {name}";
        }

    public static string FormatSubtext(Component? c)
        {
            if (c == null) return "None";
            var gen = c.generation;
            var cpu = c.cpu;
            var gpu = c.gpu;
            var unlock = FormatAsK(c.unlock_costs);
            var dev = FormatAsK(c.required_points);
            var manf = FormatAsK(c.making_costs);
            if (cpu == 0 && gpu == 0) return $"Unlock {unlock} | Dev {dev}";
            if (cpu == 0) return $"Graphics {gpu} | Unlock {unlock} | Dev {dev}";
            if (gpu == 0) return $"Compute {cpu} | Unlock {unlock} | Dev {dev}";
            return $"Compute {cpu} | Graphics {gpu} | Unlock {unlock} | Dev {dev}";
        }

    public static MarkupString FormatOnline(Component? c)
        {
            if (c == null) return new MarkupString("");
            if (!c.online) return new MarkupString($"<span style='color:maroon;'>Offline</span>");
            var rate = c.online_attachment_rate ?? 0;
            var percentText = $"{rate:p0}";
            double shifted = Math.Max(rate - 0.15, 0);
            double scale = shifted / (1 - 0.15); 
            scale = Math.Min(Math.Max(scale, 0), 1);
            int hue = (int)(30 + (90 * scale));
            var color = $"hsl({hue}, 100%, 35%)";
            var html = $"<span style='color:green;'>Online</span> <span style='color:{color};'>({percentText})</span>";
            return new MarkupString(html);
        }


    public void ComponentCollector(
        Component? selectedCPU, 
        Component? selectedMemory, 
        Component? selectedGPU, 
        Component? selectedCartridge, 
        Component? selectedStorage, 
        Component? selectedCase, 
        Component? selectedController, 
        Component? selectedScreen
        )
        {
            var components = new Dictionary<string, Component>
            {
                ["CPU"] = selectedCPU ?? EmptyComponent,
                ["Memory"] = selectedMemory ?? EmptyComponent,
                ["GPU"] = selectedGPU ?? EmptyComponent,
                ["Cartridge"] = selectedCartridge ?? EmptyComponent,
                ["Storage"] = selectedStorage ?? EmptyComponent,
                ["Case"] = selectedCase ?? EmptyComponent,
                ["Controller"] = selectedController ?? EmptyComponent,
                ["Screen"] = selectedScreen ?? EmptyComponent
            };
            UpdateCard(components);
        }

    public void UpdateCard(Dictionary<string, Component> components)
        {
            CurrentComputeTotal = TotalCompute(components);
            CurrentGraphicsTotal = TotalGraphics(components);
            CurrentUnlockTotal = TotalUnlockCost(components);
            CurrentDevelopment = TotalDevelopment(components);
            CurrentManfCost = TotalManfCost(components);
            CurrentGeneration = components.Values.Max(c => c.generation);
            CurrentReleaseDate = components.Values
                .Where(c => c.type != "None") // ignore the placeholder
                .Select(c => c.release_date)
                .OrderByDescending(d => d.year)
                .ThenByDescending(d => d.month)
                .FirstOrDefault() ?? new ReleaseDate { year = 0, month = 0 };

        }
    public static int TotalCompute(Dictionary<string, Component> components)
        {
            int total = 0;
            foreach (var component in components)
            {
                total += component.Value.cpu;
            }
            return total;
        }
    public static int TotalGraphics(Dictionary<string, Component> components)
        {
            int total = 0;
            foreach (var component in components)
            {
                total += component.Value.gpu;
            }
            return total;
        }
    public static int TotalUnlockCost(Dictionary<string, Component> components)
        {
            int total = 0;
            foreach (var component in components)
            {
                total += component.Value.unlock_costs;
            }
            return total;
        }
    public static int TotalDevelopment(Dictionary<string, Component> components)
        {
            int total = 0;
            foreach (var component in components)
            {
                total += component.Value.required_points;
            }
            return total;
        }
    public static int TotalManfCost(Dictionary<string, Component> components)
        {
            int total = 0;
            foreach (var component in components)
            {
                total += component.Value.making_costs;
            }
            return total;
        }


        public static readonly Component EmptyComponent = new Component
        {
            name = "None",
            type = "None",
            compatibility = 0,
            generation = 0,
            release_date = new ReleaseDate { year = 0, month = 0 },
            cpu = 0,
            gpu = 0,
            unlock_costs = 0,
            required_points = 0,
            making_costs = 0,
            online = false,
            online_attachment_rate = 0f
        };

    public static string FormatAsK(int value)
        {
            if (value < 1000)
                return value.ToString();
            if (value < 1_000_000)
            {
                double scaled = value / 1000.0;
                return $"{scaled:0.0}k";
            }
            else
            {
                double scaled = value / 1_000_000.0;
                return $"{scaled:0.0}m";
            }

        }
    public static string FormatDate(ReleaseDate date)
        {
            if (date == null || date.year <= 0 || date.month <= 0 || date.month > 12) return "Select Components";
            var monthName = new DateTime(date.year, date.month, 1).ToString("MMM");
            return $"{monthName} {date.year}";
        }
}
}
