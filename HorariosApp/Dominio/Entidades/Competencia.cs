using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace HorariosApp.Dominio

{
    public class Competencia{
        public int Id {get;set;}
        [Required]
        public string Numero {get;set;}
        [Required]
        public string Nombre {get;set;}
        public List<Resultados> Resultados{get;set;}
    }


}