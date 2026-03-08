using System.Diagnostics.Contracts;
namespace ProyectoFinalUT5
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Aquí se almacenaran todos los bibliotecarios que se encarguen de la gestión de la biblioteca
            List<Bibliotecario> bibliotecarios = new List<Bibliotecario>();
            Menu menu1 = new Menu();

            //Guarda la opción del usuario si quiere crear, eliminar, ver todos los libros, salir del programa, etc.
            String operacion;

            //Guarda la respuesta "Si" o "No" al preguntar al usuario si quiere seguir usando el programa o prefiere salir.
            String respuestaUsuario;


            int opcionUsuario;

            ///Aquí se van a guardar todos los libros
            ///List<String> libros = new List<String>();


            //Menú que siempre aparece cuándo se abre el programa
            menu1.menuPrincipal();
            Console.Write("Elige una de las acciones que desea realizar: ");

            //Almacena si el bibliotecario decide si quiere registrarse o iniciar sesión
            int opcionBibliotecario = Convert.ToInt32(Console.ReadLine());

            //Esto ejecuta el programa hasta que el usuario elija la opción 5, que es salir del programa.
            int i = 0;
            do
            {
                if (opcionBibliotecario == 1) //Esto permite registrar a la persona que se encargue de gestionar los libros
                {
                    Bibliotecario nuevoBibliotecario = new Bibliotecario();
                    Console.WriteLine("Introduce tu nombre: ");
                    string nombre = Console.ReadLine();

                    Console.WriteLine("Introduce el nombre de usuario: ");
                    string nombreUsuario = Console.ReadLine();

                    string contrasena;

                    do
                    {
                        Console.WriteLine("Introduce la contraseña: ");
                        contrasena = Console.ReadLine();

                        if (contrasena.Length < 8)
                        {
                            Console.WriteLine("La contraseña debe contener 8 o más caracteres.");
                        }

                    } while (contrasena.Length < 8);

                    nuevoBibliotecario.setNombreBibliotecario(nombre);
                    nuevoBibliotecario.setNombreUsuarioBibliotecario(nombreUsuario);
                    nuevoBibliotecario.setContrasena(contrasena);
                    bibliotecarios.Add(nuevoBibliotecario);

                    Console.WriteLine("Se ha registrado correctamente.");
                }
                else if (opcionBibliotecario == 2)
                {
                    Console.WriteLine("Introduce tu usuario: ");
                    string usuarioBusqueda = Convert.ToString(Console.ReadLine());

                    Console.WriteLine("Introduce tu contraseña: ");
                    string contrasenaBusqueda = Convert.ToString(Console.ReadLine());

                    bool encontrado = false;

                    foreach (var bibliotecario in bibliotecarios)
                    {
                        if (bibliotecario.usuario == usuarioBusqueda && bibliotecario.contrasena == contrasenaBusqueda)
                        {
                            encontrado = true;
                            break;
                        }
                    }
                    if (encontrado)
                    {
                        Console.WriteLine("Acceso permitido");
                    } else
                    {
                        Console.WriteLine("Usuario o contraseña incorrecta.");
                    }

                }
                /*
                else if (opcionBibliotecario == 3)
                {
                    break;
                }
                */

                //Mostrar menú al usuario
                menu1.menuPrograma();

                //Pedir al usuario que quiere realizar (añadir, eliminar, listar libros)
                Console.Write("Elige una de las acciones que quiera realizar: ");
                operacion = Convert.ToString(Console.ReadLine());

                switch (operacion)
                {
                    case "1": //si el usuario presiona 1, puede añadir un nuevo libro
                        Console.WriteLine("Introduce el título del libro: ");
                        string tituloLibro = Convert.ToString(Console.ReadLine());
                        Console.WriteLine("Introduce al autor del libro: ");
                        string autorLibro = Convert.ToString(Console.ReadLine());
                        Console.WriteLine("Introduce el ISBN del libro: ");
                        string isbnLibro = Convert.ToString(Console.ReadLine());
                        Console.WriteLine("Introduce el año de publicación del libro: ");
                        int anoPublicacion = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Introduce la categoría del libro: ");
                        string categoriaLibro = Convert.ToString(Console.ReadLine());

                        //Se le asigna los valores introducidos al objeto 
                        Libro libroNuevo = new Libro(tituloLibro, autorLibro, isbnLibro, anoPublicacion, categoriaLibro);
                        //Se añade el objeto a la lista de los libros
                        biblioteca1.anadirLibro(libroNuevo);
                        break;
                    case "2": //si el usuario presiona 2, elimina un libro
                        Console.WriteLine("Introduzca el ISBN del libro");
                        string isbnBusqueda = Convert.ToString(Console.ReadLine());
                        nuevoBibliotecario.eliminarLibro(isbnBusqueda);
                        break;
                    case "3": //si el usuario presiona 3, puede listar todos los libros 
                        nuevoBibliotecario.verLibros();
                        break;
                    case "4": //si el usuario presiona 4, puede ver los estados de los libros
                        break;
                    case "5": //Si el usuario presiona 5, puede gestionar usuarios
                        opcionUsuario = menu1.gestionesAvanzadas();
                        if (opcionUsuario == 1)
                        {
                            nombreUsuario = usuarioNombre();
                            dniUsuario = usuarioDni();
                            telefonoUsuario = usuarioTelefono();
                            correoUsuario = usuarioCorreo();
                        }
                        else if (opcionUsuario == 2)
                        {

                        }
                        break;
                    case "6":
                        break;
                    default:
                        Console.WriteLine("Valor inválido.");
                        break;
                }

                //salir del programa desde el Menú
                if (operacion == "6")
                {
                    break;
                }

                //Quedarse o salir del programa desde la pregunta
                Console.WriteLine("¿Quieres volver a usar mi programa (Si/No)?");
                respuestaUsuario = Convert.ToString(Console.ReadLine());
                //Si el usuario introduce No, cierra el programa.
                if (respuestaUsuario == "NO" || respuestaUsuario == "No" || respuestaUsuario == "no" || respuestaUsuario == "N" || respuestaUsuario == "n")
                {
                    break;
                }

            } while (i != 6); //El programa se ejecuta siempre y cuando el usuario no elija la opción 6.

            //Cierre del programa
            Console.WriteLine("Cerrando programa...");
        }
    }
}

/*

            public string usuarioNombre()
            {
                Console.Write("Introduce el nombre del usuario: ");
                String nombreUsuario = Convert.ToString(Console.ReadLine());
                return nombreUsuario;
            }

            public string usuarioDni()
            {
                Console.Write("Introduce el DNI del usuario: ");
                String dniUsuario = Convert.ToString(Console.ReadLine());
                return dniUsuario;
            }

            public string usuarioTelefono()
            {
                Console.Write("Introduce el teléfono del usuario: ");
                String telefonoUsuario = Convert.ToString(Console.ReadLine());
                return telefonoUsuario;
            }

            public string usuarioCorreo()
            {
                Console.Write("Introduce el correo del usuario: ");
                String correoUsuario = Convert.ToString(Console.ReadLine());
                return correoUsuario;
            }
*/