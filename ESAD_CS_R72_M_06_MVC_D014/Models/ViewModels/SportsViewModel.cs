using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_06_MVC_D014.Models.ViewModels
{
    public class SportsViewModel
    {
        public int SportsId { get; set; }
        [Display(Name = "Sports Name")]
        public string SportsName { get; set; }
        [Display(Name = "Player Count")]
        public int PlayerCount { get; set; }

    }
}