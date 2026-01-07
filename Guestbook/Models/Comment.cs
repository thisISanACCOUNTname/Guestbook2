using System;
using System.ComponentModel.DataAnnotations;

namespace Guestbook.Models
{
    public class Comment
    {
        public Comment()
        {
            CreatedAt = DateTime.UtcNow;
            Likes = 0;
            Dislikes = 0;
        }

        [Key]
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(1000, ErrorMessage = "Message cannot be longer than 1000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Message { get; set; } = string.Empty;

        [Display(Name = "Posted At")]
        public DateTime CreatedAt { get; set; }

        public int Likes { get; set; }

        public int Dislikes { get; set; }
    }
}
