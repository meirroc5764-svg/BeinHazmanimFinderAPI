using BeinHaZmanimFinderAPI.Model;
namespace BeinHaZmanimFinderAPI.Repository
{
    public interface IAccommodation
    {
        public Task<IEnumerable<Accommodation>> GetAllData();

        public Task<Accommodation> GetById(int id);

        public Task<Accommodation> CreateNew(Accommodation accommodation);

        public Task<Accommodation> UpdateById(int id, Accommodation accommodation);

        public Task<Accommodation> DeleteById(int id);

        public Task<IEnumerable<Accommodation>> GetAllByAB();
    }
}