using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using PersonasPruebaBAL.Dominio.Personas;
using PersonasPruebaBD;

namespace PersonaPrueba.Controllers
{
    public class PersonasController : Controller
    {
        private PersonasEntities db = new PersonasEntities();
        private PersonasBAL personasBAL = new PersonasBAL();

        // GET: Personas
        public ActionResult Index()
        {
            var personas = personasBAL.ObtenerPersonas();
            return View(personas.ToList());
        }

        public ActionResult Create()
        {
            
            ViewBag.IdPais = new SelectList(personasBAL.ObtenerPaises(), "IdPais", "NombrePais");
            return View();
        }

        [HttpPost]
        public ActionResult Create([Bind(Include = "IdPersona,Nombre,Apellidos,NumeroIdentificacion,FechaNacimiento,Sexo,IdPais")] Personas personas)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    personasBAL.CrearPersona(personas);
                    return RedirectToAction("Index");
                }
                ViewBag.IdPais = new SelectList(personasBAL.ObtenerPaises(), "IdPais", "NombrePais");
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return View(personas);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Personas personas = personasBAL.ObtenerPersonasId(id);
            if (personas == null)
            {
                return HttpNotFound();
            }
            ViewBag.IdPais = new SelectList(personasBAL.ObtenerPaises(), "IdPais", "NombrePais");
            return View(personas);
        }

        [HttpPost]
        public ActionResult Edit([Bind(Include = "IdPersona,Nombre,Apellidos,NumeroIdentificacion,FechaNacimiento,Sexo,IdPais")] Personas personas)
        {
            if (ModelState.IsValid)
            {
                personasBAL.EditarPersona(personas);

                return RedirectToAction("Index");
            }
            ViewBag.IdPais = new SelectList(personasBAL.ObtenerPaises(), "IdPais", "NombrePais");
            return View(personas);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Personas personas = personasBAL.ObtenerPersonasId(id);

            if (personas == null)
            {
                return HttpNotFound();
            }
            return View(personas);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            personasBAL.EliminarPersona(id);

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
