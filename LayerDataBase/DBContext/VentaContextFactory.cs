using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LayerDataBase.DBContext
{
    public class VentaContextFactory : IDesignTimeDbContextFactory<VentaContext>
    {
        private IConfigurationBuilder _configurationBuilder;
        public VentaContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<VentaContext>()
            .UseSqlServer(
                "Server=localhost;Database=VENTA;Integrated Security=true;User Id=sa;Password=Maty#123;TrustServerCertificate=True;Encrypt=False"
            )
            .Options;
            return new VentaContext(options);
        }
    }
}
