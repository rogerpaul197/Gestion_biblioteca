//Aquí se detalla todo sobre los nuevos usuarios que se registren para poder solicitar prestamos de libros.
using System;
namespace ProyectoFinalUT5
{
    public class Usuario
    {
        //Atríbutos
        public int id;
        public string nombreUsuario;
        public string dniUsuario;
        public string telefonoUsuario;
        public string correoUsuario;
        List<Prestamo> prestamos;

        //Constructores
        public Usuario()
        {
            prestamos = new List<Prestamo>();
        }

        public Usuario(string nombreUsuario, string dniUsuario, string telefonoUsuario)
        {
            this.nombreUsuario = nombreUsuario;
            this.dniUsuario = dniUsuario;
            this.telefonoUsuario = telefonoUsuario;
            prestamos = new List<Prestamo>();
        }

        public Usuario(string nombreUsuario, string dniUsuario, string telefonoUsuario, string correoUsuario)
        {
            this.nombreUsuario = nombreUsuario;
            this.dniUsuario = dniUsuario;
            this.telefonoUsuario = telefonoUsuario;
            this.correoUsuario = correoUsuario;
            prestamos = new List<Prestamo>();
        }

        ///Métodos
        ///Accesores y mutadores
        public string getNombreUsuario()
        {
            return nombreUsuario;
        }

        public void setNombreUsuario(string nuevoNombre)
        {
            nombreUsuario = nuevoNombre;
        }

        public string getDniUsuario()
        {
            return dniUsuario;
        }

        public void setDniUsuario(string nuevoDni)
        {
            dniUsuario = nuevoDni;
        }

        public string getTelefonoUsuario()
        {
            return telefonoUsuario;
        }

        public void setTelefonoUsuario(string nuevoTelefono)
        {
            telefonoUsuario = nuevoTelefono;
        }

        public string getCorreoUsuario()
        {
            return correoUsuario;
        }

        public void setCorreoUsuario(string nuevoCorreo)
        {
            correoUsuario = nuevoCorreo;
        }


        //Otros métodos: Gestión de prestamos
        public void agregarPrestamo(Prestamo prestamo)
        {
            prestamos.Add(prestamo);
        }

        public void eliminarPrestamo(Prestamo prestamo)
        {
            prestamos.Remove(prestamo);
        }

        //Permite ver al bibliotecario todos los libros prestados
        public List<Prestamo> listarPrestamos()
        {
            return prestamos;
        }

        ///Permite verificar la cantidad de libros que tiene el solicitante 
        ///para poder realizar el prestamo del libro.
        public bool puedePedirPrestamo()
        {
            int prestamosActivos = 0;
            foreach (Prestamo p in prestamos)
            {
                if(!p.devuelto)
                prestamosActivos++;
            }
            return prestamosActivos < 3; //Limite 3 libros
        }
    }
}