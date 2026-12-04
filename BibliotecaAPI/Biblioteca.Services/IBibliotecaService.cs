using System;
using System.Collections.Generic;
using System.Text;
using Biblioteca.Models;

namespace Biblioteca.Services
{
    public interface IBibliotecaService
    {
        IEnumerable<Categoria> ObtenerCategoria();
        Categoria? ObtenerCategoriaPorId(int categoriaId);
        IEnumerable<Libro>? ObtenerLibrosPorCategoria(int categoriaId);
        Libro? ObtenerLirboPorIsbn(string isbn, out string? nombreCategoria);
        bool AgregarLibro(int categoriaId, Libro libro, out string? mensajeError);
        bool ActualizarLibro(string isbn, Libro libroActualizado, out string mensajeError);
        bool EliminarLibro(string isbn);
    }
}