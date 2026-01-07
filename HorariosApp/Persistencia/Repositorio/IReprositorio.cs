using System.Collections.Generic;
using HorariosApp.Dominio;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace HorariosApp.Persistencia
{
    public interface IRepositorio
    {
        //--------METODOS PARA INSTRUCTOR -------//
        IEnumerable<Instructor> ConsultarInstructores();
        Instructor AdicionarInstructor(Instructor instructor);
        List<SelectListItem> ConsultarNombresInstructor ();
        Instructor ConsultarInstructorxNombre(string nombre);
        void EliminarInstructor(int idInstructor);
        Instructor ActualizarInstructor(Instructor instructor);

        //-----------METODOS PARA FICHA -------//
        IEnumerable<Ficha> ConsultarFichas();
        Ficha ConsultarFicha(int idFicha);
        Ficha AdicionarFicha(Ficha ficha);
        List<SelectListItem> ConsultarNombresFicha ();
        List<string> ConsultarProgramaxFicha(string numero);
        Ficha ConsultarFichaxPrograma(string nombre);
        Ficha ActualizarFicha (Ficha ficha);
        Ficha ConsultarFichaxNumero(string numero);
        List<string> ConsultarProgramaxFicha1(string numero);
        void EliminarFicha(int fichaId);

        //--------METODOS PARA PROGRAMA-----------//
        IEnumerable<Programa> ConsultarProgramas();
        Programa AdicionarPrograma(Programa programa);
        List<SelectListItem> ConsultarNombresPrograma ();
        Programa ConsultarProgramaNombre(string Nombre);
        Programa ActualizarPrograma(Programa programa);
        List<SelectListItem> ConsultarNombresCompetencias (Programa program);
        void EliminarPrograma(int programaId);

        //-------METODOS PARA AMBIENTES-----------//

        IEnumerable<Ambiente> ConsultarAmbientes();
        Ambiente AdicionarAmbiente(Ambiente ambiente);
        List<SelectListItem> ConsultarNombresAmbientes();
        Ambiente ConsultarAmbientexNombre(string nombre);
        void EliminarAmbiente(int ambienteId);
        Ambiente ActualizarAmbiente(Ambiente ambiente);

        //-------METODOS PARA COMPETENCIA-----------//

        IEnumerable<Competencia> ConsultarCompetencias();
        Competencia AdicionarCompetencia(Competencia competencia);
        IQueryable<Competencia> ConsultarNombresCompetenciasxNombreFicha(string numero);
        Competencia ConsultarCompetenciaxNombre(string nombre);
        IQueryable<Competencia> ConsultarNombresCompetenciasxNombrePrograma(string nombre);
        Competencia ConsultarCompetencia(int id);
        Competencia ActualizarCompetencia(Competencia competencia);
        void EliminarCompetencia(int competenciaId);

        //-------METODOS PARA CLASES-----------//

        IEnumerable<Clase> ConsultarClases();
        Clase AdicionarClase(Clase clase);
        Clase ConsultarClase(int numero);
        IQueryable<Clase> ConsultarClasesxNumeroFicha(string numero);
        IQueryable<string> ConsultarInstructorxClase(int idClase);
        IQueryable<string> ConsultarAmbientexClase(int idClase);
        IQueryable<string> ConsultarCompetenciaxClase(int idClase);
        Clase ActualizarClase(Clase clase);
        void EliminarClase(int numero);

        //------------------------------------//
        //-------METODOS PARA DATOS-----------//
        //-----------------------------------//
        
        Dato AdicionarDato(Dato dato);
        IEnumerable<Dato> ConsultarDatos();
        IEnumerable<Dato> ConsultarDatoxI(string instructor);
        IEnumerable<Dato> ConsultarDatoxF(string ficha);
        IEnumerable<Dato>  ConsultarDatoxA(string ambiente );
        IQueryable<int> ConsultarClasexIdDato(int datoId);
        Dato ConsultarDato(int numero);
        Dato ActualizarDato(Dato dato);
        void EliminarDato(int numero);

         //------------------------------------//
        //-------METODOS PARA RESULTADOS-----------//
        //-----------------------------------//

        IEnumerable<Resultados> ConsultarResultados();
        Resultados AdicionarResultados(Resultados resultado);
        IQueryable<Resultados> ConsultarNombresReultadosxNumeroCompetencia(string numero);
        Resultados ConsultarResultadosxNombre(string nombre);
        List<SelectListItem> ConsultarNombresResultados();
        IQueryable<Resultados> ConsultarNombresResultadosxNombreCompetencia(string nombre);
        void EliminarResultado(int resultadoId);

         //------------------------------------//
        //-------METODOS PARA USUARIOS-----------//
        //-----------------------------------//

        Usuario AdicionarUsuarios(Usuario usuario);
        Usuario ConsultarUsuarioxCorreo(string correo);
        
    }
}