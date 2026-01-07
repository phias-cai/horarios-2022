using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.ExceptionServices;
using System;
using System.Reflection.Metadata.Ecma335;
using System.ComponentModel.Design.Serialization;
using System.Net.Mime;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using HorariosApp.Dominio;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HorariosApp.Persistencia
{
    public class Repositorio : IRepositorio
    {
        private readonly Context _context = new Context();

        //--------METODOS PARA INSTRUCTOR-----------//

        public IEnumerable<Instructor> ConsultarInstructores()
        {
           IEnumerable<Instructor> inst= _context.Instructores;
             return inst.OrderBy(Instructor=>Instructor.Nombres);
        }
        public Instructor AdicionarInstructor(Instructor instructor)
        {
            var adicionado = _context.Instructores.Add(instructor);
            _context.SaveChanges();
            return adicionado.Entity;
        }
        public List<SelectListItem> ConsultarNombresInstructor()
        {
            List<SelectListItem> inst= _context.Instructores.Select(a => new SelectListItem
            {
                Value = a.Nombres.ToUpper(),     
                Text = a.Nombres.ToUpper() 
            }).ToList();

            return inst.OrderBy(SelectListItem=>SelectListItem.Text).ToList();
        }
        public Instructor ConsultarInstructorxNombre(string nombre)
        {
            return _context.Instructores.FirstOrDefault(f => f.Nombres == nombre);

        }
         public void EliminarInstructor(int idInstructor)
        {
           var instEncontrado=_context.Instructores.FirstOrDefault(p => p.Id == idInstructor); 
           if(instEncontrado==null)
           return;
           _context.Instructores.Remove(instEncontrado);
           _context.SaveChanges(); 
        }

        public Instructor ActualizarInstructor(Instructor instructor){
            var inst=_context.Instructores.FirstOrDefault(i=>i.Id==instructor.Id);
            if(inst!=null){
                inst.Nombres=instructor.Nombres;
                inst.Documento=instructor.Documento;
                inst.Area=instructor.Area;

                _context.SaveChanges(); 
            }
            return inst;
        }

        //--------METODOS PARA FICHA-----------//

        public IEnumerable<Ficha> ConsultarFichas()
        {
           IEnumerable<Ficha> ficha= _context.Fichas;
           return ficha.OrderBy(Ficha=>Ficha.Numero);
        }
        public Ficha AdicionarFicha(Ficha ficha)
        {
            var adicionado = _context.Fichas.Add(ficha);
            _context.SaveChanges();
            return adicionado.Entity;
        }
        public Ficha ConsultarFicha(int idFicha)
        {
            var ficha = _context.Fichas.FirstOrDefault(f => f.Id == idFicha);
            return ficha;
        }
        public Ficha ConsultarFichaxNumero(string numero)
        {
            var ficha = _context.Fichas.FirstOrDefault(f => f.Numero == numero);
            return ficha;
        }
        public List<string> ConsultarProgramaxFicha(string numero)
        {
            var resultado = _context.Programas.Where(f => f.Numero == numero).Join(_context.Fichas, p => p.Nombre, f => f.Programa.Nombre, (p, f) => p.Nombre).ToList();

            return resultado;
        }
         public List<string> ConsultarProgramaxFicha1(string numero)
        {
            var resultado = _context.Fichas.Where(f => f.Numero == numero).Join(_context.Programas, p => p.Programa.Id, f => f.Id, (f,p) => f.Programa.Nombre).ToList();

            return resultado;
        }

        public List<SelectListItem> ConsultarNombresFicha()
        {
            List<SelectListItem> ficha= _context.Fichas.Select(a => new SelectListItem
            {
                Value = a.Numero.ToString(),
                Text = a.Numero
            }).ToList();
            return ficha.OrderBy(SelectListItem=>SelectListItem.Text).ToList();
        }
        public Ficha ConsultarFichaxPrograma(string nombre)
        {
            var ficha = _context.Fichas.FirstOrDefault(f => f.Numero == nombre);
            return ficha;
        }
        public Ficha ActualizarFicha(Ficha ficha)
        {
            var fichaE = _context.Fichas.FirstOrDefault(f => f.Id == ficha.Id);
            if (fichaE != null)
            {
                fichaE.Numero = ficha.Numero;
                fichaE.Programa = ficha.Programa;
                fichaE.Clases = ficha.Clases;
                _context.SaveChanges();
            }
            return fichaE;
        }

        public void EliminarFicha(int fichaId)
        {
           var ficha=_context.Fichas.FirstOrDefault(p => p.Id == fichaId); 
           if(ficha==null)
           return;
           _context.Fichas.Remove(ficha);
           _context.SaveChanges();
        }


        //--------METODOS PARA PROGRAMA-----------//
        public IEnumerable<Programa> ConsultarProgramas()
        {
            IEnumerable<Programa> Prog=_context.Programas;
            return Prog.OrderBy(Programa=>Programa.Nombre);
        }
        public Programa AdicionarPrograma(Programa programa)
        {
            var programaAdicionado = _context.Programas.Add(programa);
            _context.SaveChanges();
            return programaAdicionado.Entity;
        }
        public List<SelectListItem> ConsultarNombresPrograma()
        {
           List<SelectListItem> prog= _context.Programas.Select(a => new SelectListItem
            {
                Value = a.Nombre.ToString(),
                Text = a.Nombre.ToUpper()
            }).ToList();

            return prog.OrderBy(SelectListItem=>SelectListItem.Text).ToList();
        }
        public Programa ActualizarPrograma(Programa programa)
        {
            var programaE = _context.Programas.FirstOrDefault(p => p.Id == programa.Id);
            if (programaE != null)
            {
                programaE.Nombre = programa.Nombre;
                programaE.Numero = programa.Numero;
                programaE.Competencias = programa.Competencias;
                _context.SaveChanges();
            }
            return programaE;
        }
        public Programa ConsultarProgramaNombre(string Nombre)
        {
            return _context.Programas.FirstOrDefault(p => p.Nombre == Nombre);
        }
        public List<SelectListItem> ConsultarNombresCompetencias(Programa program)
        {
            var programaE = _context.Programas.FirstOrDefault(a => a.Id == program.Id);
            var result = programaE.Competencias;
            var nuevo = new List<SelectListItem>();
            foreach (var i in result)
            {
                nuevo.Add(new SelectListItem
                {
                    Value = i.Nombre.ToString(),
                    Text = i.Nombre
                });
            }
            return nuevo;
        }
        public void EliminarPrograma(int programaId){
            var prog=_context.Programas.FirstOrDefault(p=>p.Id==programaId);
            if(prog==null)
            return;
            _context.Programas.Remove(prog);
            _context.SaveChanges();
        }

        //-------METODOS PARA AMBIENTES-----------//

        public IEnumerable<Ambiente> ConsultarAmbientes()
        {
            IEnumerable<Ambiente> Amb = _context.Ambientes;
            return Amb.OrderBy(Ambiente=>Ambiente.Nombre);
        }
        public Ambiente AdicionarAmbiente(Ambiente ambiente)
        {
            var ambienteA = _context.Ambientes.Add(ambiente);
            _context.SaveChanges();
            return ambienteA.Entity;
        }
        public List<SelectListItem> ConsultarNombresAmbientes()
        {
            List<SelectListItem> Amb= _context.Ambientes.Select(a => new SelectListItem
            {
                Value = a.Nombre.ToString(),
                Text = a.Nombre.ToUpper()
            }).ToList();
            return  Amb.OrderBy(SelectListItem=>SelectListItem.Text).ToList();
        }
        public Ambiente ConsultarAmbientexNombre(string nombre)
        {
            return _context.Ambientes.FirstOrDefault(f => f.Nombre == nombre);

        }
        public void EliminarAmbiente(int ambienteId)
        {
           var Amb=_context.Ambientes.FirstOrDefault(p => p.Id == ambienteId); 
           if(Amb==null)
           return;
           _context.Ambientes.Remove(Amb);
           _context.SaveChanges();
        }
        public Ambiente ActualizarAmbiente(Ambiente ambiente){
            var amb=_context.Ambientes.FirstOrDefault(i=>i.Id==ambiente.Id);
            if(amb!=null){
                amb.Nombre=ambiente.Nombre;
                _context.SaveChanges(); 
            }
            return amb;
        }


        //-----------------------------------//
        //-------METODOS PARA COMPETENCIA-----------//
        //-----------------------------------//

        public IEnumerable<Competencia> ConsultarCompetencias()
        {
            return _context.Competencias;
        }
        public Competencia AdicionarCompetencia(Competencia competencia)
        {
            var competenciaA = _context.Competencias.Add(competencia);
            _context.SaveChanges();
            return competenciaA.Entity;
        }

        public IQueryable<Competencia> ConsultarNombresCompetenciasxNombreFicha(string numero)
        {
            return _context.Programas.Where(p => p.Numero == numero).SelectMany(p => p.Competencias);

        }

        public IQueryable<Competencia> ConsultarNombresCompetenciasxNombrePrograma(string nombre)
        {
            IQueryable<Competencia> comp= _context.Programas.Where(p => p.Nombre == nombre).SelectMany(p => p.Competencias);
            return comp.OrderBy(Competencia=>Competencia.Numero);
        }

        public Competencia ConsultarCompetenciaxNombre(string nombre)
        {
            return _context.Competencias.FirstOrDefault(f => f.Nombre == nombre);

        } 
        public Competencia ConsultarCompetencia(int id) 
        {
           Competencia comp= _context.Competencias.FirstOrDefault(f => f.Id == id);
           return comp;

        }
        public Competencia ActualizarCompetencia(Competencia competencia)
        {
            var competenciaE = _context.Competencias.FirstOrDefault(p => p.Id == competencia.Id);
            if (competenciaE != null)
            {
                competenciaE.Nombre = competencia.Nombre;
                competenciaE.Numero = competencia.Numero;
                competenciaE.Resultados = competencia.Resultados;
                _context.SaveChanges();
            }
            return competenciaE;
        }

        public void EliminarCompetencia(int competenciaId)
        {
           var comp=_context.Competencias.FirstOrDefault(p => p.Id == competenciaId); 
           if(comp==null)
           return;
           _context.Competencias.Remove(comp);
           _context.SaveChanges();
        }


        //-----------------------------------//
        //-------METODOS PARA CLASES-----------//
        //-----------------------------------//

        public IEnumerable<Clase> ConsultarClases()
        {
            return _context.Clases;
        }
        public Clase AdicionarClase(Clase clase)
        {
            var claseA = _context.Clases.Add(clase);
            _context.SaveChanges();
            return claseA.Entity;
        }

        public Clase ConsultarClase(int numero)
        {
            return _context.Clases.FirstOrDefault(c => c.Id == numero);
        }

        public IQueryable<Clase> ConsultarClasesxNumeroFicha(string numero)
        {
            return _context.Fichas.Where(c => c.Numero == numero).SelectMany(c => c.Clases);

        }

        public IQueryable<string> ConsultarInstructorxClase(int idClase)
        {
            var resultado = _context.Clases.Where(i=>i.Id==idClase).Join(_context.Instructores,i=>i.Instructor.Id,c=>c.Id,(i,c)=>c.Nombres);
            return resultado; 
        }

        public IQueryable<string> ConsultarAmbientexClase(int idClase)
        {
            var resultado = _context.Clases.Where(i=>i.Id==idClase).Join(_context.Ambientes,i=>i.Ambiente.Id,c=>c.Id,(i,c)=>c.Nombre);
            return resultado; 
        }

        public IQueryable<string> ConsultarCompetenciaxClase(int idClase)
        {
            var resultado = _context.Clases.Where(i=>i.Id==idClase).Join(_context.Competencias,i=>i.Competencia.Id,c=>c.Id,(i,c)=>c.Nombre);
            return resultado; 
        }

        public Clase ActualizarClase(Clase clase)
        {
            var claseE = _context.Clases.FirstOrDefault(p => p.Id == clase.Id);
            if (claseE != null)
            {
                claseE.Instructor=clase.Instructor;
                claseE.Competencia=clase.Competencia;
                claseE.Resultado=clase.Resultado;
                claseE.Ambiente=clase.Ambiente;
                claseE.Apoyo=clase.Apoyo;
                claseE.Observaciones=clase.Observaciones;
                claseE.HoraInicio=clase.HoraInicio;
                claseE.HoraFinal=clase.HoraFinal;
                _context.SaveChanges();
            }
            return claseE;
        }

          public void EliminarClase(int numero)
        {
           var claseE=_context.Clases.FirstOrDefault(c => c.Id == numero);
           if(claseE!=null){
            _context.Clases.Remove(claseE);
            _context.SaveChanges();
           }
        }



        //------------------------------------//
        //-------METODOS PARA DATOS-----------//
        //-----------------------------------//

        public Dato AdicionarDato(Dato dato)
        {
            var datoA = _context.Datos.Add(dato);
            _context.SaveChanges();
            return datoA.Entity;
        }

        public IEnumerable<Dato> ConsultarDatos()
        {
            return _context.Datos;
        }
        public IEnumerable<Dato> ConsultarDatoxI(string instructor)
        {
            return _context.Datos.Where(c => c.Instructor == instructor);
        }
        public IEnumerable<Dato> ConsultarDatoxF(string ficha)
        {
            return _context.Datos.Where(c => c.Ficha ==ficha );
        }
        public IEnumerable<Dato> ConsultarDatoxA(string ambiente)
        {
            return _context.Datos.Where(c => c.Ambiente == ambiente );
        }

        public IQueryable<int> ConsultarClasexIdDato(int datoId){
            return _context.Datos.Where(d=>d.Id==datoId).Join(_context.Clases, c=>c.Clase.Id,d=>d.Id,(d,c)=>c.Id);
        }
         public Dato ConsultarDato(int numero)
        {
            return _context.Datos.FirstOrDefault(c => c.Id == numero);
        }

        public Dato ActualizarDato(Dato dato)
        {
            var datoE = _context.Datos.FirstOrDefault(p => p.Id == dato.Id);
            if (datoE != null)
            {
                datoE.Instructor=dato.Instructor;
                datoE.Competencia=dato.Competencia;
                datoE.Resultado=dato.Resultado;
                datoE.Ambiente=dato.Ambiente;
                datoE.Apoyo=dato.Apoyo;
                datoE.Observaciones=dato.Observaciones;
                datoE.HoraInicio=dato.HoraInicio;
                datoE.HoraFinal=dato.HoraFinal;
                datoE.Clase=dato.Clase;
                _context.SaveChanges();
            }
            return datoE;
        }

         public void EliminarDato(int numero)
        {
           var datoE=_context.Datos.FirstOrDefault(c => c.Id == numero);
           if(datoE!=null){
            _context.Datos.Remove(datoE);
            _context.SaveChanges();
           }
        }

        


        //------------------------------------//
        //-------METODOS PARA RESULTADOS-----------//
        //-----------------------------------//

        public IEnumerable<Resultados> ConsultarResultados()
        {
            return _context.Resultados;
        }
        public Resultados AdicionarResultados(Resultados resultado)
        {
            var resultadoA = _context.Resultados.Add(resultado);
            _context.SaveChanges();
            return resultadoA.Entity;
        }

        public IQueryable<Resultados> ConsultarNombresReultadosxNumeroCompetencia(string numero)
        {
            return _context.Competencias.Where(p => p.Numero == numero).SelectMany(p => p.Resultados);

        }

        public IQueryable<Resultados> ConsultarNombresResultadosxNombreCompetencia(string nombre)
        {
            return _context.Competencias.Where(p => p.Nombre == nombre).SelectMany(p => p.Resultados);

        }

        public Resultados ConsultarResultadosxNombre(string nombre)
        {
            return _context.Resultados.FirstOrDefault(f => f.NombreR == nombre);

        } 
        public List<SelectListItem> ConsultarNombresResultados()
        {
            return _context.Resultados.Select(a => new SelectListItem
            {
                Value = a.NombreR.ToString(), 
                Text = a.NombreR
            }).ToList();   
        }
         public void EliminarResultado(int resultadoId)
        {
           var res=_context.Resultados.FirstOrDefault(p => p.Id == resultadoId); 
           if(res==null)
           return;
           _context.Resultados.Remove(res);
           _context.SaveChanges();
        }
        

        //------------------------------------//
        //-------METODOS PARA USUARIOS-----------//
        //-----------------------------------//

        public Usuario AdicionarUsuarios(Usuario usuario)
        {
            var usuarioA = _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return usuarioA.Entity;
        }

        public Usuario ConsultarUsuarioxCorreo(string correo)
        {
            return _context.Usuarios.FirstOrDefault(f => f.Correo == correo);

        }

    }

}