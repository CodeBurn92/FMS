using Microsoft.EntityFrameworkCore;

namespace FMS_SERVER.Data
{
    public class AddDbContex:DbContext
    {
        public AddDbContex(DbContextOptions<AddDbContex> options):base(options)
        {

        }
    }
}
