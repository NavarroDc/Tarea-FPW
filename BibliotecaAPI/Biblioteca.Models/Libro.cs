using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Biblioteca.Models
{
    public class Libro
    {
        [Required(ErrorMessage = "Debe escribir el título del libro...")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El título debe contener entre 3 y 100 caracteres...")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe escribir el autor del libro...")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El autor debe contener entre 3 y 100 caracteres...")]
        public string Autor {  get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe escribir el ISBN del libro...")]
        [RegularExpression(@"^(\d{10}|\d{13})$", ErrorMessage = "El ISBN debe contener 10 o 13 dígitos numéricos...")]
        public string ISBN {  get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe escribir el formato del libro...")]
        public FormatoLibro Formato {  get; set; }

        [Required(ErrorMessage = "Debe escribir cuántas páginas tiene el libro...")]
        [Range(1, 5000, ErrorMessage = "La cantidad de páginas debe estar entre 1 y 5000...")]
        public int CantidadPaginas { get; set; }
    }
}
