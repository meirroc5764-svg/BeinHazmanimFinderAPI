using BeinHaZmanimFinderAPI.Model;
using BeinHaZmanimFinderAPI.Enums;
namespace BeinHaZmanimFinderAPI.Repository
{
    public class ActivityPlaceRepository : IActivityPlace
    {
        private List<ActivityPlace> _activityPlaces = new()
        {
            new ActivityPlace
            { 

                Id =  1,

                Name = "Cafe Rimon",

                Category = CategoryTypes.Restaurant,

                City = "Jerusalem",

                Area = "City Center",

                TargetAudience = TargetAudienceTypes.Adults,

                PricePerPerson = 90,

                MinimumAge = 0,

                AvailableDate = DateTime.Now,

                IsAccessible = true,

                RequiresKashrut = true,

                KashrutAuthority = "Eida Charedit"

            },
            new ActivityPlace
            {

                Id = 2,

                Name = "Meat Grill House",

                Category = CategoryTypes.Restaurant,

                City = "Bnei Brak",

                Area = "Rabbi Akiva",

                TargetAudience = TargetAudienceTypes.Adults,

                PricePerPerson = 140,

                MinimumAge = 0,

                AvailableDate = DateTime.Now,

                IsAccessible = false,

                RequiresKashrut = true,

                KashrutAuthority = "Rav Landau"

            },

        };

        public async Task<IEnumerable<ActivityPlace>> GetAllData()
        {
            await Task.Delay(100);
            return _activityPlaces;
        }

        public async Task<ActivityPlace> GetById(int id)
        {
            await Task.Delay(100);
            return _activityPlaces.FirstOrDefault(a => a.Id == id);
        }

        public async Task<ActivityPlace> CreateNew(ActivityPlace activityPlace)
        {
            await Task.Delay(100);
            activityPlace.Id = _activityPlaces.Last().Id + 1;
            _activityPlaces.Add(activityPlace);
            return _activityPlaces.FirstOrDefault(a => a.Id == activityPlace.Id);
        }
    }
}