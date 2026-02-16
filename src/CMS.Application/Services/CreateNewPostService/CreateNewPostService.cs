using CMS.Application.Interfaces.Repositories;
using CMS.Application.Interfaces.Services;
using CMS.Domain.DTO;
using CMS.Domain.Entity;
using CMS.Domain.Enums;

namespace CMS.Application.Services.CreateNewPostService;

public class CreateNewPostService(IPostRepository postRepository) : ICreateNewPostService {
    public async Task<Post> Execute(NewPostDTO post) {
        var newPost = new Post {
            Id = Guid.NewGuid(),
            Slug = SlugHelper.GenerateSlug(post.Title),
            Title = post.Title,
            Content = post.Content,
            CreateTime = DateTime.UtcNow,
            UpdateTime = DateTime.UtcNow,
            PostStatus = PostStatus.Draft,
        };

        return await postRepository.AddAsync(newPost);
    }
}