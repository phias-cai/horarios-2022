using System;
namespace HorariosApp.Dominio
{
    public class Dato
        {
            public int Id {get;set;}
            public string Ficha{get;set;}
            public string Instructor{get;set;}
            public string Competencia{get;set;}
            public string Resultado{get;set;}
            public string Ambiente{get;set;}
            public string Apoyo{get;set;}
            public string Observaciones{get;set;}
            public Clase Clase{get;set;}
            public string Dia{get;set;}
            public TimeSpan HoraInicio{get;set;}
            public TimeSpan HoraFinal{get;set;}

        }
}