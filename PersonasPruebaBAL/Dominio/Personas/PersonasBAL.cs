using PersonasPruebaBAL.Models;
using PersonasPruebaBD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonasPruebaBAL.Dominio.Personas
{
    public class PersonasBAL
    {
        #region Personas
        public List<PersonasDTO> ObtenerPersonas()
        {
            try
            {
                using (PersonasEntities Context = new PersonasEntities())
                {
                    List<PersonasDTO> personas = (from P in Context.Personas
                                                  select new PersonasDTO()
                                                  {
                                                      IdPersona = P.IdPersona,
                                                      Nombre = P.Nombre,
                                                      Apellidos = P.Apellidos,
                                                      NumeroIdentificacion = P.NumeroIdentificacion,
                                                      FechaNacimiento = P.FechaNacimiento,
                                                      Sexo = P.Sexo,
                                                      Pais = P.Paises.NombrePais,
                                                      IdPais = P.IdPais

                                                  }).ToList();

                    if (personas == null)
                    {
                        throw new Exception("Sin registros de personas");
                    }

                    return personas;

                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public PersonasPruebaBD.Personas ObtenerPersonasId(int? id)
        {
            try
            {
                using (PersonasEntities Context = new PersonasEntities())
                {
                    var personas = Context.Personas.Include("Paises").Where(x => x.IdPersona == id).FirstOrDefault();

                    if (personas == null)
                    {
                        throw new Exception("Sin registros de personas");
                    }

                    return personas;

                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void CrearPersona(PersonasPruebaBD.Personas parametros)
        {
            try
            {
                using (PersonasEntities Context = new PersonasEntities())
                {
                    if (!Context.Personas.Any(x => x.NumeroIdentificacion == parametros.NumeroIdentificacion))
                    {
                        Context.Personas.Add(parametros);
                        Context.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("La persona " + parametros.Nombre + " " + parametros.Apellidos + " Ya esta registrada");
                    }


                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void EditarPersona(PersonasPruebaBD.Personas parametros)
        {
            try
            {
                using (PersonasEntities Context = new PersonasEntities())
                {
                    if (!Context.Personas.Any(x => x.NumeroIdentificacion == parametros.NumeroIdentificacion && x.IdPersona != parametros.IdPersona))
                    {
                        Context.Entry(parametros).State = System.Data.Entity.EntityState.Modified;
                        Context.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("La persona " + parametros.Nombre + " " + parametros.Apellidos + " Ya esta registrada");
                    }


                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void EliminarPersona(int IdPersona)
        {
            try
            {
                using (PersonasEntities Context = new PersonasEntities())
                {
                    PersonasPruebaBD.Personas personas = Context.Personas.Find(IdPersona);

                    if (personas == null)
                    {
                        throw new Exception("La personas que deseas elimnar no Existe");
                    }
                    Context.Personas.Remove(personas);
                    Context.SaveChanges();

                }
            }
            catch (Exception)
            {

                throw;
            }
        }


        #endregion

        #region Paises
        public List<PaisesDTO> ObtenerPaises()
        {
            try
            {
                using (PersonasEntities Context = new PersonasEntities())
                {
                    List<PaisesDTO> paises = (from P in Context.Paises.AsEnumerable()
                                              select new PaisesDTO()
                                              {
                                                  IdPais = P.IdPais,
                                                  NombrePais = P.NombrePais

                                              }).ToList();

                    if (paises == null)
                    {
                        throw new Exception("Sin registros de Paises");
                    }

                    return paises;

                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        #endregion

    }
}
