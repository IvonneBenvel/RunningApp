using System;
class Program
{
    public static void Main(string[] args)
    {
        GestorUsuarios gestor = new GestorUsuarios();
        bool salir = false;

        // MENU INTERACTIVO
        while (!salir)
        {
            if (gestor.UsuarioActual == null)
            salir = gestor.MenuPrincipal();
            else
            gestor.MenuUsuario();
        }
    }
}
