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

                Category = "Restaurant",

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

                Category = "Restaurant",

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

        public async Task<ActivityPlace> UpdateById(int id, ActivityPlace activityPlace)
        {
            await Task.Delay(100);
            var changePlace = _activityPlaces.FirstOrDefault(a => a.Id == id);
            if (changePlace == null)
            {
                return changePlace;
            }
            changePlace.Name = activityPlace.Name;
            changePlace.Category = activityPlace.Category;
            changePlace.City = activityPlace.City;
            changePlace.Area = activityPlace.Area;
            changePlace.TargetAudience = activityPlace.TargetAudience;
            changePlace.PricePerPerson = activityPlace.PricePerPerson;
            changePlace.MinimumAge = activityPlace.MinimumAge;
            changePlace.AvailableDate = activityPlace.AvailableDate;
            changePlace.IsAccessible = activityPlace.IsAccessible;
            changePlace.RequiresKashrut = activityPlace.RequiresKashrut;
            changePlace.KashrutAuthority = activityPlace.KashrutAuthority;

            return changePlace;
        }
        public async Task<ActivityPlace> DeleteById(int id)
        {
            await Task.Delay(100);
            var deletePlace = _activityPlaces.FirstOrDefault(a => a.Id == id);
            if (deletePlace == null)
            {
                return deletePlace;
            }

            _activityPlaces.Remove(deletePlace);
            return deletePlace;
        }

        public async Task<IEnumerable<ActivityPlace>> GetAllByAB()
        {
            await Task.Delay(100);
            return _activityPlaces.OrderByDescending(a => a.City);
        }
    }
}