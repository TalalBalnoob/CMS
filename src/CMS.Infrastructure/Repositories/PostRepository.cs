using CMS.Application.Interfaces.Repositories;
using CMS.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Repositories;

public class PostRepository(AppDbContext db) : IPostRepository {
    public async Task<IEnumerable<Post>> GetAllAsync() {
        return await db.Posts.ToListAsync();
    }

    public async Task<Post> GetByIdAsync(int id) {
        return await db.Posts.FindAsync(id);
    }

    public async Task<Post> GetBySlugAsync(string slug) {
        return await db.Posts.FirstOrDefaultAsync(p => p.Slug == slug);
    }

    public async Task<Post> AddAsync(Post post) {
        var newPost = await db.Posts.AddAsync(post);
        await db.SaveChangesAsync();
        return newPost.Entity;
    }

    public async Task<Post> UpdateAsync(Post post) {
        var updatedPost = db.Posts.Update(post);
        await db.SaveChangesAsync();
        return updatedPost.Entity;
    }

    public async Task DeleteAsync(int id) {
        var post = await GetByIdAsync(id);
        await db.SaveChangesAsync();
        db.Posts.Remove(post);
    }
}