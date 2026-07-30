using BeinHaZmanimFinderAPI.Model;
namespace BeinHaZmanimFinderAPI.Repository
{
    public interface IActivityPlace
    {
        public Task<IEnumerable<ActivityPlace>> GetAllData();

        public Task<ActivityPlace> GetById(int id);

        public Task<ActivityPlace> CreateNew(ActivityPlace activityPlace);

        public Task<ActivityPlace> UpdateById(int id, ActivityPlace activityPlace);

        public Task<ActivityPlace> DeleteById(int id);

        
    }
}