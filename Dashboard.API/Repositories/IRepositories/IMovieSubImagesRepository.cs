
namespace Dashboard.API.Repositories.IRepositories
{
    public interface IMovieSubImagesRepository : IRepository<MovieSubImages>
    {
        void RemoveRange(IEnumerable<MovieSubImages> movies);
    }
}
