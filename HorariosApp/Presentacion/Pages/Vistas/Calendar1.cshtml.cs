using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HorariosApp.Dominio;
 
namespace Presentacion.Pages
{
    public class Calendar1Model : PageModel
    {
        public List<Events> events{get;set;}
        public Events Evento1{get;set;} 
        public Events Evento2{get;set;}

        public JsonResult uno {get;set;}
 
        public JsonResult Calendar()
        {
            Evento1= new Events{
                
                Title="primera prueba",
                Start= new DateTime(2012,09,07,09,10,00),
                End= new DateTime(2012,09,07,10,10,00),
                Color="green",
                AllDay= false

            };
            Evento2= new Events{
                Title="primera prueba",
                Start= new DateTime(2012,09,06,09,10,00),
                End= new DateTime(2012,09,06,10,10,00),
                Color="green",
                AllDay= false

            };

            events = new List<Events>();
            events.Add(Evento1);
            events.Add(Evento2);

           return new JsonResult (events);
        }
        
        public void OnGet(){
            uno=Calendar();
        }
    }
}
