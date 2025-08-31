using Microsoft.EntityFrameworkCore;
using File_Upload_Service_Project.Models.Entities;

namespace File_Upload_Service_Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<FileUpload> FileUploads { get; set; } 
    }
}