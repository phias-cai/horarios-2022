using System;

namespace HorariosApp.Dominio
{
    public class Clase{
        public int Id {get;set;}
        public Instructor Instructor{get;set;}
        public Competencia Competencia{get;set;}
        public Resultados Resultado{get;set;}
        public Ambiente Ambiente{get;set;}
        public string Apoyo{get;set;}
        public string Observaciones{get;set;}
        public TimeSpan HoraInicio{get;set;}
        public TimeSpan HoraFinal{get;set;}
        public Dia Dia{get;set;}
    }


}