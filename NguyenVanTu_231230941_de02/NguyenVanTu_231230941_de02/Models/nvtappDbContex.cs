using Microsoft.EntityFrameworkCore;

namespace NguyenVanTu_231230941_de02.Models
{
    public class nvtappDbContex: DbContext

    {
        public nvtappDbContex(DbContextOptions<nvtappDbContex> options) : base(options) { }
        public DbSet<NvtCatalog> NvtCatalogs { get; set; }  
    }
}
