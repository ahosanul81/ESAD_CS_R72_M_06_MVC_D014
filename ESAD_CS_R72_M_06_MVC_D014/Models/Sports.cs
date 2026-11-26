using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_06_MVC_D014.Models
{
    public class Sports
    {
        public int SportsId { get; set; }
        [Required,StringLength(50), Display(Name = "Sports Name")]
        public string SportsName { get; set; }
        public ICollection<Player> Players { get; set; } = new List<Player>();
    }

    
}