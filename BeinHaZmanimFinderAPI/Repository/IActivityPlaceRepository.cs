using BeinHaZmanimFinderAPI.Model;
namespace BeinHaZmanimFinderAPI.Repository
{
    public interface IActivityPlace
    {
        public Task<IEnumerable<ActivityPlace>> GetAllData();
    }
}