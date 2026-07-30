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

                AccommodationType= "Hotel",

                City = "Jerusalem",

                Area = "City Center",

                KashrutAuthority = "EidaCharedit",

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

                AccommodationType= "Hotel",

                City = "Jerusalem",

                Area = "City Center",

                KashrutAuthority = "Eida Charedit",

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

        public async Task<Accommodation> GetById(int id)
        {
            await Task.Delay(100);
            return _accommodations.FirstOrDefault(a => a.Id == id);
        }

        public async Task<Accommodation> CreateNew(Accommodation accommodation)
        {
            await Task.Delay(100);
            accommodation.Id = _accommodations.Last().Id + 1;
            _accommodations.Add(accommodation);
            return _accommodations.FirstOrDefault(a => a.Id == accommodation.Id);
        }

        public async Task<Accommodation> UpdateById(int id, Accommodation accommodation)
        {
            await Task.Delay(100);
            var changeAccommodation = _accommodations.FirstOrDefault(a => a.Id == id);
      
            changeAccommodation.Name = accommodation.Name;
            changeAccommodation.AccommodationType = accommodation.AccommodationType;
            changeAccommodation.City = accommodation.City;
            changeAccommodation.Area = accommodation.Area;
            changeAccommodation.KashrutAuthority = accommodation.KashrutAuthority;
            changeAccommodation.PricePerNight = accommodation.PricePerNight;
            changeAccommodation.MaximumGuests = accommodation.MaximumGuests;
            changeAccommodation.AvailableFrom = accommodation.AvailableFrom;
            changeAccommodation.IsAccessible = accommodation.IsAccessible;
            changeAccommodation.IsAccessible = accommodation.IsAccessible;

            return changeAccommodation;
        }
        public async Task<Accommodation> DeleteById(int id)
        {
            await Task.Delay(100);
            var deletePlace = _accommodations.FirstOrDefault(a => a.Id == id);
            if (deletePlace == null)
            {
                return deletePlace;
            }

            _accommodations.Remove(deletePlace);
            return deletePlace;
        }

        public async Task<IEnumerable<Accommodation>> GetAllByAB()
        {
            await Task.Delay(100);
            var godPlaces = _accommodations.OrderByDescending(d => d.AccommodationType);
            return godPlaces.OrderByDescending(a => a.City);
        }

    }
}
