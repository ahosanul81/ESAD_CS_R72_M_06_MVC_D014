using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_06_MVC_D014.Models
{
    public class ClubDbContext: DbContext
    {
        public DbSet<Sports> Sports { get; set; }
        public DbSet<Player> Players { get; set; }

    }
}