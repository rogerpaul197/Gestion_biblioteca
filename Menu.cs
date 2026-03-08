using System;
namespace ProyectoFinalUT5
{
    public class Menu
    {
        public string cursor = "<<";
        string moverCursor;
        bool salirPrograma = false;

        public Menu()
        {

        }

        //Este menú aparecerá al abrir el programa
        public void menuPrincipal()
        {
            string[] menuPrincipal = new string[3];
            menuPrincipal[0] = "1. Registrarse: ";
            menuPrincipal[1] = "2. Iniciar sesión: ";
            menuPrincipal[2] = "3. Salir del programa: ";

            Console.WriteLine("¿Qué desea realizar?");
            moverCursor = Console.ReadLine();

            do
            {
                Console.WriteLine(menuPrincipal[0] + cursor);
                for (int i = 1; i <= 2; i++)
                {
                    Console.WriteLine(menuPrincipal[i]);
                }
                Console.WriteLine("arriba = w, abajo = s");

                switch (switch_on)
                {
                    
                    default:
                }
            } while (salirPrograma);
        }


        //Menú de gestión del programa
        public void menuPrograma()
        {
            Console.WriteLine("Bienvenido a Booknager");
            Console.WriteLine("1. Añadir un nuevo libro");
            Console.WriteLine("2. Eliminar un libro");
            Console.WriteLine("3. Ver todos los libros");
            Console.WriteLine("4. Ver los estados de los libros");
            Console.WriteLine("5. Gestiones avanzadas");
            Console.WriteLine("6. Salir");
        }

        //Todo sobre la gestión de usuarios
        public int gestionesAvanzadas()
        {
            Console.WriteLine("1. Añadir usuarios");
            Console.WriteLine("2. Eliminar usuarios");
            Console.Write("Elige una de las acciones que quieres realizar: ");
            int opcionUsuario = Convert.ToInt32(Console.ReadLine());
            return opcionUsuario;
        }
    }
}