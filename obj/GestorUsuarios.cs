using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public class GestorUsuarios
{
    // DICTIONARY: correo -> usuario
    public Dictionary<string, Usuario> Usuarios { get; set; } = new Dictionary<string, Usuario>();

// Variable: usuario logeado
    public Usuario UsuarioActual { get; set; }

    // MÉTODOS
    public bool MenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("=== MENÚ PRINCIPAL ===");
        Console.WriteLine("1. Registrar usuario");
        Console.WriteLine("2. Login");
        Console.WriteLine("3. Salir");
        Console.Write("Seleccione una opción: ");
        string opcion = Console.ReadLine();

        // Estructura de control
        if (opcion == "1")
        {
            RegistrarUsuario();
        }
        else if (opcion == "2")
        {
           Login();
        }
        else if (opcion == "3")
        {
            return true; // Salir del programa
        }
        else
        {
            Console.WriteLine("Opción no válida. Intente de nuevo.");
        }
        return false;
    }

public void MenuUsuario()
    {
        Console.Clear();
        Console.WriteLine($"=== BIENVENIDO, {UsuarioActual.Email} ===");
        Console.WriteLine("1. Registrar entrenamiento");
        Console.WriteLine("2. Mostrar entrenamientos");
        Console.WriteLine("3. Borrar entrenamientos");
        Console.WriteLine("4. Cerrar sesión");
        Console.Write("Seleccione una opción: ");
        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            ResgistrarEntrenamiento();
        }
        else if (opcion == "2")
        {
            MostrarEntrenamientos();
        }
        else if (opcion == "3")
        {
            BorrarEntrenamientos();
        }
        else if (opcion == "4")
        {
            UsuarioActual = null; // Cerrar sesión
        }
        else
        {
            Console.WriteLine("Opción no válida. Intente de nuevo.");
        }
    }
       void RegistrarUsuario()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR USUARIO ===");
            Console.Write("Ingrese su correo electrónico: ");
            string email = Console.ReadLine();
        
        // Dictionary para evitar duplicados
            if (Usuarios.ContainsKey(email))
            {
                Console.WriteLine("El correo ya está registrado. Intente con otro.");
                return;
            }
            Console.Write("Ingrese su contraseña: ");
            string password = Console.ReadLine();

            // Objeto Usuario
            Usuario nuevo = new Usuario(email, password);
            Usuarios.Add(email, nuevo);
            Console.WriteLine("Usuario registrado exitosamente.");
        }
        void Login()
        {
            Console.Clear();
            Console.WriteLine("=== LOGIN ===");
            Console.Write("Ingrese su correo electrónico: ");
            string email = Console.ReadLine();
            Console.Write("Ingrese su contraseña: ");
            string password = Console.ReadLine();

            if (Usuarios.ContainsKey(email) && Usuarios[email].Password == password)
            {
                UsuarioActual = Usuarios[email];
                Console.WriteLine("Login OK.");
            }
            else
            {
                Console.WriteLine("Correo o contraseña incorrectos.");
            {
                Console.WriteLine("Usuario no existente.");
            }
        
            void RegistrarEntrenamiento()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR ENTRENAMIENTO ===");
            Console.Write("Ingrese la distancia (km): ");
            double distancia = double.Parse(Console.ReadLine());
            Console.Write("Ingrese el tiempo (minutos): ");
            int tiempo = int.Parse(Console.ReadLine());

            //Objeto Crear Entrenamiento
            Entrenamiento nuevo = new Entrenamiento
            {
                Distancia = distancia,
                Tiempo = tiempo     
            };

            //Lista añadir lista usuario
            UsuarioActual.Entrenamientos.Add(nuevo);
            Console.WriteLine("Entrenamiento registrado correctamente.");
        }

        //Listar entrenamientos
        void MostrarEntrenamientos()
        {
            Console.Clear();
            Console.WriteLine("=== MIS ENTRENAMIENTOS ===");
            if (UsuarioActual.Entrenamientos.Count == 0)
            {
                Console.WriteLine("No tienes entrenamientos registrados.");
               else
               {
                for (int i = 0; i < UsuarioActual.Entrenamientos.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {UsuarioActual.Entrenamientos[i]}");
                }
               }
            }
        
        // Vaciar lista de entrenamientos
        static void BorrarEntrenamientos()
        {
            Console.Clear();
            Console.WriteLine("=== BORRAR ENTRENAMIENTOS ===");
            Console.Write("¿Está seguro de que desea borrar todos sus entrenamientos? (s/n): ");
            string respuesta = Console.ReadLine().ToLower();

            if (respuesta == "s")
            {
                UsuarioActual.Entrenamientos.Clear();
                Console.WriteLine("Todos los entrenamientos han sido borrados.");
            }
            else
            {
                Console.WriteLine("Operación cancelada. No se han borrado los entrenamientos.");
        }
        }
        static void Pausar()
        {
            Console.WriteLine("Pulse una tecla para continuar...");
            Console.ReadKey();
        }
        }
        }
}


