namespace ESAD_CS_R72_M_06_MVC_D014.Migrations.Sports
{
    using ESAD_CS_R72_M_06_MVC_D014.Models;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<ESAD_CS_R72_M_06_MVC_D014.Models.ClubDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            MigrationsDirectory = @"Migrations\Sports";
        }

        protected override void Seed(ESAD_CS_R72_M_06_MVC_D014.Models.ClubDbContext db)
        {
            //List<Sports> s = new List<Sports>()
            //{
            //    new Sports(){SportsName= "Cricket"},
            //    new Sports(){SportsName= "Footbal"},
            //    new Sports(){SportsName= "Hockey"}
            //};

            //List<Player> p = new List<Player>()
            //{

            //};

            Sports s1 = new Sports { SportsName = "Cricket" };
            Sports s2 = new Sports { SportsName = "Football" };
            Sports s3 = new Sports { SportsName = "Hockey" };

            s1.Players.Add(new Player()
            {
                PlayerName= "Saif Hasan",
                JoinDate = DateTime.Now.AddYears(-15),
                Grade = PlayerGrade.G01,
                PicturePath = ""
            });
            db.Sports.AddRange(new  Sports[] { s1, s2, s3 });
            db.SaveChanges();
        }
    }
}
