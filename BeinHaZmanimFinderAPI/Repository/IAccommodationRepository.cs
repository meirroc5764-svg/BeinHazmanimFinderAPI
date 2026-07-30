using BeinHaZmanimFinderAPI.Model;
namespace BeinHaZmanimFinderAPI.Repository
{
    public interface IAccommodation
    {
        public Task<IEnumerable<Accommodation>> GetAllData();
    }
}