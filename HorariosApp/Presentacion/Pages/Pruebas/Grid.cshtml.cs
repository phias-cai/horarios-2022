using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HorariosApp.Dominio;
using HorariosApp.Persistencia;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HorariosApp.Presentacion
{
    public class GridModel : PageModel
    {
        private readonly IRepositorio _repo;
        public GridModel(IRepositorio repo)
        {
            _repo = repo;
        }
        [BindProperty]
        public List<SelectListItem> NamesC { get; set; }
        public IQueryable<Resultados> ListofResultados { get; set; }
        public IQueryable<Competencia> listOfCompetencias{get;set;}
        public Competencia competencia{get;set;}
        public Resultados resultados{get;set;}
        public void OnGet()
        {
            ListofResultados=_repo.ConsultarNombresResultadosxNombreCompetencia
            ("ORIENTAR LAS ACTIVIDADES DEL PERSONAL A CARGO, CON BASE A LAS POLÍTICAS DE LA ORGANIZACIÓN");
            listOfCompetencias=_repo.ConsultarNombresCompetenciasxNombrePrograma("GESTIÓN DE LA PRODUCCION INDUSTRIAL - TECNOLOGO");
            NamesC=LeerCompetencias(listOfCompetencias);
        }

         public List<SelectListItem> LeerCompetencias(IQueryable<Competencia> datos)
        {
            List<SelectListItem> res = new List<SelectListItem>();
            foreach (var i in datos)
            {
                res.Add(new SelectListItem
                {
                    Value = i.Nombre.ToString(),
                    Text = i.Nombre
                });
            }
            return res;
        }

        public JsonResult OnGetResultados()
    {
        return new JsonResult(_repo.ConsultarNombresResultadosxNombreCompetencia(competencia.Nombre));
    }
    }
}
