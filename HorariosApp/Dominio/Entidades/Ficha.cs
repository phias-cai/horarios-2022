using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HorariosApp.Dominio
{
    public class Ficha{
        public int Id {get;set;}
       
        public string Numero {get;set;}
        
        public Programa Programa {get;set;}
        public List<Clase> Clases{get;set;}
        
    }


}