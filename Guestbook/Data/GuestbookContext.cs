using Guestbook.Models;
using Microsoft.EntityFrameworkCore;

namespace Guestbook.Data
{
    public class GuestbookContext : DbContext
    {
        public GuestbookContext(DbContextOptions<GuestbookContext> options) : base(options)
        {
        }

        public DbSet<Comment> Comments { get; set; } = null!;
    }
}
