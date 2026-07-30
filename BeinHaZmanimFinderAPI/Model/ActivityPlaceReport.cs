using BeinHaZmanimFinderAPI.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BeinHaZmanimFinderAPI.Model
{
    public class ActivityPlace
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(70)]
        public string Name { get; set; } = "";

        [Required]
        [AllowedValues("Restaurant","Water Park","Nature Trail","Museum","HistoricalSite","Adventure Park","Boat Trip","Visitor Center","Children Activity")]
        public string Category { get; set; }

        [Required]
        [StringLength(40)]
        public string City { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string Area { get; set; } = "";

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter<TargetAudienceTypes>))]
        public TargetAudienceTypes TargetAudience { get; set; }

        [Required]
        [Range(0, 1000)]
        public decimal PricePerPerson { get; set; }

        [Required]
        [Range(0, 18)]
        public int MinimumAge { get; set; }

        [Required]
        public DateTime AvailableDate { get; set; }

        [Required]
        public bool IsAccessible { get; set; }=false;

        [Required]
        public bool RequiresKashrut { get; set; }=false;
        
        public string? KashrutAuthority {  get; set; }

    }
}