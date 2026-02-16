using System.ComponentModel.DataAnnotations;
using CMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CMS.Domain.Entity;

[PrimaryKey(nameof(Id))]
public class Post {
    [Key] public Guid Id { get; set; }
    [Key] public string Slug { get; set; }
    [Required] public string Title { get; set; }
    [Required] public string Content { get; set; }
    [Required] public PostStatus PostStatus { get; set; }
    [Required] public DateTime CreateTime { get; set; }
    [Required] public DateTime UpdateTime { get; set; }

    // [Required] public string AutherId { get; set; }
}