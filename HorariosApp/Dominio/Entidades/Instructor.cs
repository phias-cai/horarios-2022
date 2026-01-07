using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HorariosApp.Dominio
{
    public class Instructor:Persona{
        

        [Required]
        [Display(Name="Documento de Instructor")]   
        public string Documento {get;set;}
        [Required]
        [Display(Name="Area de Instructor")] 
        public string Area {get;set;}
        

    }


}