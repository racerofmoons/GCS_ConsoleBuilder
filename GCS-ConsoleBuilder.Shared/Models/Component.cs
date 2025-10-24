using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GCS_ConsoleBuilder.Shared.Models
{
    public class Component
    {
        public required string name { get; set; }
        public required bool online { get; set; }
        public required ReleaseDate release_date { get; set; }
        public required int unlock_costs { get; set; }
        public required int making_costs { get; set; }
        public required int required_points { get; set; }
        public required int gpu { get; set; }
        public required int cpu { get; set; }
        public required int generation { get; set; }
        public required string type { get; set; }
        public float? online_attachment_rate { get; set; }
        public required int compatibility { get; set; }

        [JsonIgnore]
        public string ReleaseDateFormatted => $"{release_date.year}/{release_date.month:D2}";
    }
    public class ReleaseDate
    {
        public int year { get; set; }
        public int month { get; set; }
    }
}