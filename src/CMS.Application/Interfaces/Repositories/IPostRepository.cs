using CMS.Domain.Entity;

namespace CMS.Application.Interfaces.Repositories;

public interface IPostRepository {
    public Task<IEnumerable<Post>> GetAllAsync();
    public Task<Post> GetByIdAsync(int id);
    public Task<Post> GetBySlugAsync(string slug);

    public Task<Post> AddAsync(Post post);
    public Task<Post> UpdateAsync(Post post);
    public Task DeleteAsync(int id);
}