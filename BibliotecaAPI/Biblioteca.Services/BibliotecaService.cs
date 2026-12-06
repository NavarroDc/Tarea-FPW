using System;
using System.Collections.Generic;
using System.Text;
using Biblioteca.Models;

namespace Biblioteca.Services
{
    public class BibliotecaService : IBibliotecaService
    {
        private readonly List<Categoria> _categorias;

        public BibliotecaService()
        {
            _categorias = new List<Categoria>
            {
                new Categoria
                {
                    Id = 1,
                    Nombre = "Literatura y ficción",
                    Descripcion = "Novelas, cuentos y poesía",
                    Libros = new List<Libro>
                    {
                        new Libro{Titulo = "Libro de Prueba 1", Autor = "Autor Uno", ISBN = "1111111111", Formato = FormatoLibro.Impreso, CantidadPaginas = 200},
                        new Libro{Titulo = "Libro de Prueba 2", Autor = "Autor Dos", ISBN = "2222222222", Formato = FormatoLibro.Digital, CantidadPaginas = 150}
                    }
                },
                new Categoria
                {
                    Id = 2,
                    Nombre = "Ciencia y tecnología",
                    Descripcion = "Programación, redes y bases de datos",
                    Libros = new List<Libro>
                    {
                        new Libro {Titulo = "Programación C#", Autor = "Autor Tres", ISBN = "3333333333", Formato = FormatoLibro.Impreso, CantidadPaginas = 400}
                    }
                },
                new Categoria
                {
                    Id = 3,
                    Nombre = "Historia y sociedad",
                    Descripcion = "Historia, biografías y ciencias sociales",
                    Libros = new List<Libro>
                    {
                        new Libro{Titulo = "Historia de Costa Rica", Autor = "Autor Cuatro", ISBN = "4444444444", Formato = FormatoLibro.Digital, CantidadPaginas = 300}
                    }
                }
            };
        }

        //1. LISTAR
        public IEnumerable<Categoria> ObtenerCategoria()
        {
            return _categorias;
        }

        public Categoria? ObtenerCategoriaPorId(int categoriaId)
        {
            return _categorias.FirstOrDefault(c => c.Id == categoriaId);
        }

        public IEnumerable<Libro>? ObtenerLibrosPorCategoria(int categoriaId)
        {
            var categoria = ObtenerCategoriaPorId(categoriaId);
            return categoria?.Libros;
        }

        //2. CONSULTAR
        public Libro? ObtenerLibroPorIsbn(string isbn, out string? nombreCategoria)
        {
            foreach(var cat in _categorias)
            {
                var libro = cat.Libros.FirstOrDefault(l => l.ISBN == isbn);
                if(libro != null)
                {
                    nombreCategoria = cat.Nombre;
                    return libro;
                }
            }
            nombreCategoria = null;
            return null;
        }

        //3. AGREGAR
        public bool AgregarLibro(int categoriaId, Libro libro, out string mensajeError)
        {
            mensajeError = string.Empty;

            //Validar si la categoría existe
            var categoria = ObtenerCategoriaPorId(categoriaId);
            if (categoria == null)
            {
                mensajeError = $"La categoría con ID {categoriaId} no existe...";
                return false;
            }

            //Validar que el ISBN sea único en toda la biblioteca
            if (_categorias.Any(c => c.Libros.Any(l => l.ISBN == libro.ISBN)))
            {
                mensajeError = $"Ya existe un libro registrado con el ISBN {libro.ISBN}";
                return false;
            }
            categoria.Libros.Add(libro);
            return true;
        }

        //4. ACTUALIZAR
        public bool ActualizarLibro(string isbn, Libro libroActualizado, out string mensajeError)
        {
            mensajeError = string.Empty;

            var libroExistente = ObtenerLibroPorIsbn(isbn, out _);
            if(libroExistente == null)
            {
                mensajeError = $"No se encontró ningún libro con el ISBN {isbn}...";
                return false;
            }

            //Se actualizan los datos
            libroExistente.Titulo = libroActualizado.Titulo;
            libroExistente.Autor = libroActualizado.Autor;
            libroExistente.Formato = libroActualizado.Formato;
            libroExistente.CantidadPaginas = libroActualizado.CantidadPaginas;

            return true;
        }

        //5. ELIMINAR
        public bool EliminarLibro(string isbn)
        {
            foreach(var cat in _categorias)
            {
                var libro = cat.Libros.FirstOrDefault(l => l.ISBN == isbn);
                if(libro != null)
                {
                    cat.Libros.Remove(libro);
                    return true;
                }
            }
            return false;
        }
    }
}