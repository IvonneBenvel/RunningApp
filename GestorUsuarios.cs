using System;
using System.Collections.Generic;
using System.ComponentModel;

public class GestorUsuarios
{
    // DICTIONARY usuarios
    public Dictionary<string, Usuario> Usuarios { get; set; } = new Dictionary<string, Usuario>();
    
    public Usuario? UsuarioActual { get; set; }



    public bool MenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("=== MENÚ PRINCIPAL ===");
        Console.WriteLine("1. Registrar usuario");
        Console.WriteLine("2. Login");
        Console.WriteLine("3. Salir");
        Console.Write("Opción: ");
        string? op = Console.ReadLine();

        // SWITCH  
    switch (op)
    {
        case "1":
            RegistrarUsuario();
            break;
        case "2":
            Login();
            break;
        case "3":
            return true;  // Salir del programa
        default:
            Console.WriteLine("Opción inválida");
            Pausa();
            break;
    }
    return false;
}
    public void MenuUsuario()
    {
        Console.Clear();
        Console.WriteLine($"Que deseas hacer: {UsuarioActual!.Email}");
        Console.WriteLine("1. Registrar entrenamiento");
        Console.WriteLine("2. Listar entrenamientos");
        Console.WriteLine("3. Vaciar entrenamientos");
        Console.WriteLine("4. Cerrar sesión");
        Console.Write("Opción: ");
        string? op = Console.ReadLine();

       switch (op)
    {
        case "1":
            RegistrarEntrenamiento();
            break;
        case "2":
            ListarEntrenamientos();
            break;
        case "3":
            VaciarEntrenamientos();
            break;
        case "4":
            UsuarioActual = null;
            break;
        default:
            Console.WriteLine("Opción inválida");
            Pausa();
            break;
    }
}

    private void RegistrarUsuario()
    {
        Console.Clear();
        Console.Write("Correo: ");
        string? correo = Console.ReadLine();

        if (Usuarios.ContainsKey(correo!))
        {
            Console.WriteLine("Correo ya existe, vuelva a intentarlo..."); Pausa(); return;
        }

        Console.Write("Contraseña: ");
        string? pass = Console.ReadLine();

        Usuario nuevo = new Usuario(correo!, pass!);
        Usuarios.Add(correo!, nuevo);

        Console.WriteLine("Registrado correctamente. Bienvenido al sistema."); Pausa();
    }

    private void Login()
    {
        Console.Clear();
        Console.Write("Introduce tu correo: ");
        string? correo = Console.ReadLine();
        Console.Write("Introduce tu contraseña: ");
        string? pass = Console.ReadLine();

        if (Usuarios.ContainsKey(correo!))
        {
            Usuario u = Usuarios[correo!];
            if (u.Password == pass)
            {
                UsuarioActual = u;
                Console.WriteLine("Login OK.");
            }
            else Console.WriteLine("Contraseña incorrecta.");

            
            
        }
        else Console.WriteLine("Usuario no existe."); Pausa();
    }
        private void RegistrarEntrenamiento()
    {
        Console.Clear();
        Console.Write("Distancia km: ");
        double dist = double.Parse(Console.ReadLine()!);
        Console.Write("Tiempo min: ");
        int tiempo = int.Parse(Console.ReadLine()!);

        if (tiempo <= 0)
        {
            Console.WriteLine("Vuelva a introducir los datos."); Pausa();
            return; 
        }

        Entrenamiento ent = new Entrenamiento(dist, tiempo);
        UsuarioActual!.Entrenamientos.Add(ent);

        Console.WriteLine("Entrenamiento guardado."); Pausa();
    }

    private void ListarEntrenamientos()
    {
        Console.Clear();
        if (UsuarioActual!.Entrenamientos.Count == 0)
            Console.WriteLine("Sin entrenamientos.");
        else
            for (int i = 0; i < UsuarioActual.Entrenamientos.Count; i++)
                Console.WriteLine($"{i + 1}. {UsuarioActual.Entrenamientos[i]}"); Pausa();
    }

    private void VaciarEntrenamientos()
    {
        Console.Clear();
        Console.Write("¿Vaciar todos? (s/n): ");
        if (Console.ReadLine()!.ToLower() == "s")
        {
            UsuarioActual!.Entrenamientos.Clear();
            Console.WriteLine("Vaciado OK.");
        } Pausa();
}
    private void Pausa()
    {
        Console.WriteLine("Pulsa una tecla...");
        Console.ReadKey();
    }
}
