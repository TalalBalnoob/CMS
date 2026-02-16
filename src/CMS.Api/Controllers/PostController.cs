using CMS.Application.Interfaces.Services;
using CMS.Domain.DTO;
using CMS.Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class PostController(ICreateNewPostService newPostService) : ControllerBase {
    [HttpPost]
    public async Task<IActionResult> Create(NewPostDTO post) {
        var createdPost = await newPostService.Execute(post);
        return Created(nameof(Create), createdPost);
    }
}