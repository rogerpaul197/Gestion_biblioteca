//Esta clase indica si el usuario devolvió o no el libro.
using System;
namespace ProyectoFinalUT5
{
    public class Prestamo
    {
        //Atríbutos
        public int id;
        public Libro libro;
        public Usuario usuario;
        public DateTime fechaPrestamo;
        public DateTime fechaDevolucion;
        public bool devuelto;

        //Constructor
        public Prestamo()
        {
            
        }

        //Métodos
        public void deVuelto()
        {
            
        }

        public bool vencido()
        {
            
        }

        public int diasRetraso()
        {
            
        }
    }
}