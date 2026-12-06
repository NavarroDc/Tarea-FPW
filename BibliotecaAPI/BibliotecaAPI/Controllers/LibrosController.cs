using Biblioteca.Models;
using Biblioteca.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly IBibliotecaService _bibliotecaService;

        //API
        public LibrosController(IBibliotecaService bibliotecaService)
        {
            _bibliotecaService = bibliotecaService;
        }

        //Listar todas las categorías con las listas de libros
        [HttpGet("categorias")]
        public IActionResult ObtenerCategorias()
        {
            var categorias = _bibliotecaService.ObtenerCategoria();
            return Ok(categorias);
        }

        //Listar los libros de una categóría específicas por ID
        [HttpGet("categorias/{categoriaId}/libros")]
        public IActionResult ObtenerLibrosPorCategoria(int categoriaId)
        {
            var libros = _bibliotecaService.ObtenerCategoriaPorId(categoriaId);
            if(libros == null)
            {
                return NotFound(new { mensaje = $"La categoría con ID {categoriaId} no existe..." });
            }
            return Ok(libros);
        }

        //Consultar libro por su ISBN
        [HttpGet("libros/{isbn}")]
        public IActionResult ObtenerLibroPorIsbn(string isbn)
        {
            var libro = _bibliotecaService.ObtenerLibroPorIsbn(isbn, out string? nombreCategoria);
            if (libro == null)
            {
                return NotFound(new { mensaje = $"No se encontró ningún libro con el ISBN {isbn}" });
            }
            return Ok(new
            {
                Categoria = nombreCategoria,
                Libro = libro
            });
        }

        //Agregar un nuevo libro dentro de una categoría
        [HttpPost("categorias/{categoriaId}/libros")]
        public IActionResult AgregarLibro(int categoriaId, [FromBody] Libro libro)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bool exito = _bibliotecaService.AgregarLibro(categoriaId, libro, out string mensajeError);
            if (!exito)
            {
                return BadRequest(new { mensaje = mensajeError });
            }
            return CreatedAtAction(nameof(ObtenerLibroPorIsbn), new { isbn = libro.ISBN }, libro);
        }

        //Actualizar la información de un libro por su ISBN
        [HttpPut("libros/{isbn}")]
        public IActionResult ActualizarLibro(string isbn, [FromBody] Libro libroActualizado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            bool exito = _bibliotecaService.ActualizarLibro(isbn, libroActualizado, out string mensajeError);
            if (!exito)
            {
                return NotFound(new { mensaje = mensajeError });
            }
            return Ok(new { mensaje = "¡Libro actualizado correctamente!", libro = libroActualizado });
        }

        //Eliminar un libro por su ISBN
        [HttpDelete("libros/{isbn}")]
        public IActionResult EliminarLibro(string isbn)
        {
            bool exito = _bibliotecaService.EliminarLibro(isbn);
            if (!exito)
            {
                return NotFound(new { mensaje = $"No se encontró ningún libro con el ISBN {isbn} para eliminar..." });
            }
            return Ok(new { mensaje = $"¡El libro con ISBN {isbn} fue eliminado correctamente!" });
        }
    }
}