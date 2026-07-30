using BeinHaZmanimFinderAPI.Model;
using BeinHaZmanimFinderAPI.Enums;
namespace BeinHaZmanimFinderAPI.Repository
{
    public class AccommodationRepository : IAccommodation
    {
        private List<Accommodation> _accommodations = new()
        {
           new Accommodation
            {
                Id = 1,

                Name="King David Suites",

                AccommodationType= AccommodationTypesClass.Hotel,

                City = "Jerusalem",

                Area = "City Center",

                KashrutAuthority = KashrutAuthorityTypes.EidaCharedit,

                PricePerNight =  950,

                MaximumGuests =  4,

                AvailableFrom =  DateTime.Now,

                IsAccessible =  true,

                IsAbroad =  false

            },
           new Accommodation
            {
                Id = 2,

                Name="King David Suites",

                AccommodationType= AccommodationTypesClass.Hotel,

                City = "Jerusalem",

                Area = "City Center",

                KashrutAuthority = KashrutAuthorityTypes.EidaCharedit,

                PricePerNight =  950,

                MaximumGuests =  4,

                AvailableFrom =  DateTime.Now,

                IsAccessible =  true,

                IsAbroad =  false

            },

        };

        public async Task<IEnumerable<Accommodation>> GetAllData()
        {
            await Task.Delay(100);
            return _accommodations;
        }
    }
}