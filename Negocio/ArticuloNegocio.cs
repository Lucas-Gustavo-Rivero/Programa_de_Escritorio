using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;

namespace Negocio
{
    public class ArticuloNegocio
    {

        public List<Articulo> EjecutarLista(AccesoDatos datos)
        {
            List<Articulo> lista = new List<Articulo>();
            try
            {
                datos.EjecutarLectura();
                while(datos.Lector.Read())
                {
                    Articulo aux = new Articulo();
                    aux.Categoria = new Categoria();
                    aux.Marca = new Marca();

                    aux.Id = (int)datos.Lector["Id"];
                    if (!(datos.Lector["Codigo"] is DBNull))
                        aux.Codigo = (string)datos.Lector["Codigo"];
                    if (!(datos.Lector["Nombre"] is DBNull))
                        aux.Nombre = (string)datos.Lector["Nombre"];
                    if (!(datos.Lector["Descripcion"] is DBNull))
                        aux.Descripcion = (string)datos.Lector["Descripcion"];
                    if (!(datos.Lector["Marca"] is DBNull))
                        aux.Marca.Descripcion = (string)datos.Lector["Marca"];
                    if (!(datos.Lector["IdMarca"] is DBNull))
                        aux.Marca.Id = (int)datos.Lector["IdMarca"];
                    if (!(datos.Lector["Categoria"] is DBNull))
                        aux.Categoria.Descripcion = (string)datos.Lector["Categoria"];
                    if (!(datos.Lector["IdCategoria"] is DBNull))
                        aux.Categoria.Id = (int)datos.Lector["IdCategoria"];
                    if (!(datos.Lector["ImagenUrl"] is DBNull))
                        aux.UrlImagen = (string)datos.Lector["ImagenUrl"];
                    if (!(datos.Lector["Precio"] is DBNull))
                        aux.Precio = (decimal)datos.Lector["Precio"];

                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }

        }
        public List<Articulo> Listar()
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearConsulta("select A.id, Codigo, Nombre, A.Descripcion, M.Descripcion Marca, c.Descripcion Categoria, ImagenUrl, Precio, A.IdMarca, A.IdCategoria from ARTICULOS A join MARCAS M on M.Id = A.IdMarca join CATEGORIAS C on c.id = A.IdCategoria");
                return EjecutarLista(datos);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void AgregarArticulo(Articulo nuevo)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearConsulta("insert into ARTICULOS(Codigo, Nombre, Descripcion, IdMarca, IdCategoria, ImagenUrl, Precio) values(@Codigo, @Nombre, @Descripcion, @IdMarca, @IdCategoria, @UrlImagen, @Precio)");
                datos.SetearParametros("@Codigo",nuevo.Codigo);
                datos.SetearParametros("@Nombre", nuevo.Nombre);
                datos.SetearParametros("@Descripcion", nuevo.Descripcion);
                datos.SetearParametros("@IdMarca",nuevo.Marca.Id);
                datos.SetearParametros("@IdCategoria", nuevo.Categoria.Id);
                datos.SetearParametros("@UrlImagen",nuevo.UrlImagen);
                datos.SetearParametros("@Precio",nuevo.Precio);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void ModificarArticulo(Articulo seleccionado)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearConsulta("update ARTICULOS set Codigo = @Codigo , Nombre = @Nombre , Descripcion = @Descripcion , IdMarca = @IdMarca , IdCategoria = @IdCate, ImagenUrl = @Imagen, Precio = @Precio where Id = @Id ");
                datos.SetearParametros("@Codigo",seleccionado.Codigo);
                datos.SetearParametros("@Nombre", seleccionado.Nombre);
                datos.SetearParametros("@Descripcion",seleccionado.Descripcion);
                datos.SetearParametros("@IdMarca",seleccionado.Marca.Id);
                datos.SetearParametros("@IdCate",seleccionado.Categoria.Id);
                datos.SetearParametros("@Imagen",seleccionado.UrlImagen);
                datos.SetearParametros("@Precio",seleccionado.Precio);
                datos.SetearParametros("@Id",seleccionado.Id);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void Eliminar(int id)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearConsulta("delete from ARTICULOS where id = @Id");
                datos.SetearParametros("@Id", id);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public bool ExisteCodigo(string codigo, int id)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearConsulta("select COUNT(*) cantidad from Articulos where codigo = @Codigo and Id != @Id");
                datos.SetearParametros("@Codigo", codigo);
                datos.SetearParametros("@Id", id);
                datos.EjecutarLectura();
                if(datos.Lector.Read())
                {
                    int cantidad = (int)datos.Lector[0];
                    return cantidad > 0;
                }
                return false;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public List<Articulo> Filtrar(string campo, string criterio, string filtro)
        {
            List<Articulo> lista = new List<Articulo>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                string consulta = "select A.id, Codigo, Nombre, A.Descripcion, M.Descripcion Marca, c.Descripcion Categoria, ImagenUrl, Precio, A.IdMarca, A.IdCategoria from ARTICULOS A join MARCAS M on M.Id = A.IdMarca join CATEGORIAS C on c.id = A.IdCategoria where ";
                
                if(campo == "Precio")
                {
                    switch(criterio)
                    {
                        case "Mayor a":
                            consulta += "Precio > @Filtro";
                            break;
                        case "Menor a":
                            consulta += "Precio < @Filtro";
                            break;
                        default:
                            consulta += "Precio = @Filtro";
                            break;
                    }
                    datos.SetearParametros("@Filtro", filtro);
                }
                else
                {
                    string columna = (campo == "Nombre") ? "Nombre" : "M.Descripcion";
                    switch(criterio)
                    {
                        case "Empieza con":
                            consulta += $"{columna} like @Filtro";
                            datos.SetearParametros("@Filtro", filtro + "%");
                            break;
                        case "Termina con":
                            consulta += $"{columna} like @Filtro";
                            datos.SetearParametros("@Filtro", "%" + filtro);
                            break;
                        default:
                            consulta += $"{columna} like @Filtro";
                            datos.SetearParametros("@Filtro", "%" + filtro + "%");
                            break;
                    }
                }
                datos.SetearConsulta(consulta);
                return EjecutarLista(datos);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
