using System.Collections.Generic;
public class Usuario
{
    // VARIABLES (propiedades)
    public string Email { get; set; }
    public string Password { get; set; }

    // LISTA DE ENTRANAMIENTOS
    public List<Entrenamiento> Entrenamientos { get; set; } = new List<Entrenamiento>();

    public Usuario(string email, string password)
    {
        Email = email;
        Password = password;
    }

}