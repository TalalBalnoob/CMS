using CMS.Application.Interfaces.Repositories;
using CMS.Application.Interfaces.Services;
using CMS.Domain.DTO;
using CMS.Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class PostController(IPostRepository postRepository, ICreateNewPostService newPostService) : ControllerBase {
    [HttpGet]
    public async Task<IEnumerable<Post>> GetAll() {
        return await postRepository.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Post>> GetById(int id) {
        var post = await postRepository.GetByIdAsync(id);
        return post != null ? Ok(post) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create(NewPostDTO post) {
        var createdPost = await newPostService.Execute(post);
        return Created(nameof(Create), createdPost);
    }
}