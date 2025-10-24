using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using GCS_ConsoleBuilder.Shared.Models;

namespace GCS_ConsoleBuilder.Shared.Services
{
    public static class ComponentLoader
    {
        public static async Task<List<Component>> LoadAsync()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "component.json");

            if (!File.Exists(path))
                return new List<Component>();

            using var stream = File.OpenRead(path);
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<Component>>(json, options) ?? new List<Component>();
        }
    }
}