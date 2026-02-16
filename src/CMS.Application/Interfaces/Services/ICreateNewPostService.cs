using CMS.Domain.DTO;
using CMS.Domain.Entity;

namespace CMS.Application.Interfaces.Services;

public interface ICreateNewPostService {
    Task<Post> Execute(NewPostDTO post);
}