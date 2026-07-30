using BeinHaZmanimFinderAPI.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BeinHaZmanimFinderAPI.Model
{
    public class Accommodation
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(70)]
        public string Name { get; set; } = "";

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter<AccommodationTypesClass>))]
        public AccommodationTypesClass AccommodationType { get; set; }

        [Required]
        [StringLength(40)]
        public string City { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string Area { get; set; } = "";

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter<KashrutAuthorityTypes>))]
        public KashrutAuthorityTypes KashrutAuthority { get; set; }

        [Required]
        [Range(0,10000)]
        public decimal PricePerNight {  get; set; }

        [Required]
        [Range(1,500)]
        public int MaximumGuests {  get; set; }

        [Required]
        public DateTime AvailableFrom {  get; set; }

        [Required]
        public bool IsAccessible { get; set; }= false;

        [Required]
        public bool IsAbroad {  get; set; }=false;

    }
}