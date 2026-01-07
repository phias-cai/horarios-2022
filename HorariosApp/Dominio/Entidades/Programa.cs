using System;
using System.Collections.Generic;

namespace HorariosApp.Dominio
{
    public class Programa{
        public int Id {get;set;}
        public string Numero {get;set;}
        public string Nombre {get;set;}
        public List<Competencia> Competencias{get;set;} 
        
    }
  

}