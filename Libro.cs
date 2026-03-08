using System;
namespace ProyectoFinalUT5
{
    public class Libro
    {
        //Atríbutos
        public string titulo;
        public string autor;

        //Identificador del libro
        public string isbn;

        public int anoPublicacion;
        public string categoria;
        public bool disponibilidad;


        //constructores
        public Libro()
        {

        }

        public Libro(string titulo, string autor, string isbn, int anoPublicacion, string categoria)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.isbn = isbn;
            this.anoPublicacion = anoPublicacion;
            this.categoria = categoria;
            setIsbn(isbn);
            disponibilidad = true;
        }

        ///Métodos
        /// Accesores y mutadores
        public string getTitulo()
        {
            return titulo;
        }

        public string getAutor()
        {
            return autor;
        }

        public string getIsbn()
        {
            return isbn;
        }

        public void setIsbn(string isbn)
        {
            if (isbn.Length == 10 || isbn.Length == 13)
            {
                this.isbn = isbn;
            }
            else
            {
                Console.WriteLine("El ISBN debe contener 10 o 13 dígitos.");
            }
        }

        public int getAnoPublicacion()
        {
            return anoPublicacion;
        }

        public string getCategoria()
        {
            return categoria;
        }

        public bool getDisponible()
        {
            return disponibilidad;
        }

        public void setDisponible(bool disponibilidad)
        {
            this.disponibilidad = disponibilidad;
        }

        //Otros métodos 
        public void prestarLibro()
        {
            if (disponibilidad)
            {
                disponibilidad = false;
                Console.WriteLine("El libro ha sido prestado.");
            }
            else
            {
                Console.WriteLine("El libro ya está prestado.");
            }
        }

        public void devolverLibro()
        {
            if (!disponibilidad)
            {
                disponibilidad = true;
                Console.WriteLine("El libro ha sido devuelto.");
            }
            else
            {
                Console.WriteLine("El libro ya estaba disponible.");
            }
        }

        public void verDatosLibro()
        {
            Console.Write("Título: " + titulo);
            Console.WriteLine("");
            Console.Write("Autor: " + autor);
            Console.WriteLine("");
            Console.Write("ISBN: " + isbn);
            Console.WriteLine("");
            Console.Write("Año de publicación: " + anoPublicacion);
            Console.WriteLine("");
            Console.Write("Categoría: " + categoria);
            Console.WriteLine("");
            if (disponibilidad)
            {
                Console.WriteLine("Está disponible. ");
            }
            else
            {
                Console.WriteLine("No está disponible");
            }
        }
    }
}