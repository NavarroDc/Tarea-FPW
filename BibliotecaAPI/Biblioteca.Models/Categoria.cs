using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion {  get; set; } = string.Empty;
        public List<Libro> Libros { get; set; } = new List<Libro>();
    }
}
