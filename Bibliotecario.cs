//Este es el que se va a encargar de gestionar la biblioteca
using System;
namespace ProyectoFinalUT5
{
    public class Bibliotecario
    {
        //Atríbutos
        public string nombreBibliotecario;
        public string usuario;
        public string contrasena;
        public List<Libro> libros;
        public List<Usuario> usuarios;
        public List<Prestamo> prestamos;

        //Constructor
        public Bibliotecario()
        {
            libros = new List<Libro>();
            usuarios = new List<Usuario>();
            prestamos = new List<Prestamo>();
        }

        public Bibliotecario(string nombreBibliotecario, string usuario, string contrasena)
        {
            this.nombreBibliotecario = nombreBibliotecario;
            this.usuario = usuario;
            this.contrasena = contrasena;
            libros = new List<Libro>();
            usuarios = new List<Usuario>();
            prestamos = new List<Prestamo>();
        }

        public void setNombreBibliotecario(string nuevoNombre)
        {
            nombreBibliotecario = nuevoNombre;
        }

        public void setNombreUsuarioBibliotecario(string nuevoNombreUsuario)
        {
            usuario = nuevoNombreUsuario;
        }

        public void setContrasena(string nuevaContrasena)
        {
            contrasena = nuevaContrasena;
        }

        public void iniciarSesion()
        {
            if (usuario && contrasena)
            {

            }
        }

        public void cerrarSesion()
        {

        }

        //Métodos
        public void anadirLibro(Libro libro)
        {
            libros.Add(libro);
        }

        public void eliminarLibro(string isbnLibro)
        {
            libros.Remove();
        }

        public List<Libro> buscarLibroTitulo(string titulo)
        {

        }

        public List<Libro> buscarLibroAutor(string autor)
        {

        }

        public void registrarUsuario(Usuario usuario)
        {

        }

        public void eliminarUsuario(int idUsuario)
        {

        }

        public void realizarPrestamo(int idUsuario, int idLibro)
        {

        }

        public void devolverLibro(int idPrestamo)
        {

        }

        public void verLibros()
        {
            if (libros.Count == 0)
            {
                Console.WriteLine("No se encuentran libros");
            }
            else
            {
                libros.Sort();
                for (int i = 0; i < libros.Count; i++)
                {
                    Console.WriteLine(libros[i]);
                }
            }
        }
    }
}


/*
public void eliminarLibro()
{
    //Almacena Si/No
    string respuestaUsuario;
    //Busca el IBSN del libro que se desea eliminar
    int isbnBuscar;
    //Busca el titulo del libro que se desea eliminar
    string tituloBuscar;

    Console.Write("Introduzca el ISBN del libro: ");
    isbnBuscar = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("");
    Console.Write("Introduzca el título del libro: ");
    tituloBuscar = Convert.ToString(Console.ReadLine());
    Console.WriteLine("");

    foreach (var item in libros)
    {
        //Si el usuario busca el libro solo por el ISBN
        if (isbnBuscar == libros.ContainsKey(item.key))
        {
            Console.WriteLine("¿Estás seguro de que quieres eliminar este libro?");
            respuestaUsuario = Convert.ToString(Console.ReadLine());

            if (respuestaUsuario == "SI" || respuestaUsuario == "Si" || respuestaUsuario == "si" || respuestaUsuario == 'S' || respuestaUsuario == 's')
            {
                libros.Remove(isbnBuscar);
                cantidadTotal--;
            }
            else if (respuestaUsuario == "NO" || respuestaUsuario == "No" || respuestaUsuario == "no" || respuestaUsuario == 'N' || respuestaUsuario == 'n')
            {
                Console.WriteLine("Operación cancelada.");
            }

        }
        else if (tituloBuscar == libros.ContainsValue(item.Value))//Si el usuario busca el libro solo por el título
        {
            Console.WriteLine("¿Estás seguro de que quieres eliminar este libro?");
            respuestaUsuario = Convert.ToString(Console.ReadLine());

            if (respuestaUsuario == "SI" || respuestaUsuario == "Si" || respuestaUsuario == "si" || respuestaUsuario == 'S' || respuestaUsuario == 's')
            {
                libros.Remove(isbnBuscar, tituloBuscar);
                cantidadTotal--;
            }
            else if (respuestaUsuario == "NO" || respuestaUsuario == "No" || respuestaUsuario == "no" || respuestaUsuario == 'N' || respuestaUsuario == 'n')
            {
                Console.WriteLine("Operación cancelada.");
            }
        }
        else if (isbnBuscar == libros.ContainsKey(item.key) || tituloBuscar == libros.ContainsValue(item.Value))//Si el usuario busca el libro por ISBN y el título
        {
            Console.WriteLine("¿Estás seguro de que quieres eliminar este libro?");
            respuestaUsuario = Convert.ToString(Console.ReadLine());

            if (respuestaUsuario == "SI" || respuestaUsuario == "Si" || respuestaUsuario == "si" || respuestaUsuario == 'S' || respuestaUsuario == 's')
            {
                libros.Remove(isbnBuscar, tituloBuscar);
                cantidadTotal--;
            }
            else if (respuestaUsuario == "NO" || respuestaUsuario == "No" || respuestaUsuario == "no" || respuestaUsuario == 'N' || respuestaUsuario == 'n')
            {
                Console.WriteLine("Operación cancelada.");
            }
        }
        else
        {
            Console.WriteLine("Los datos introducidos no corresponden a ningún libro, introduzca un ISBN o un nombre existente. ");
        }
    }

}
*/