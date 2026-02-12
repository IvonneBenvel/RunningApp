public class Entrenamiento
{
    // VARIABLES
    public double Distancia { get; set; }
    public int Tiempo { get; set; }

    public Entrenamiento(double distancia, int tiempo)
    {
        Distancia = distancia;
        Tiempo = tiempo;
    }

    public override string ToString()
    {
        return $"Distancia: {Distancia} km, Tiempo: {Tiempo} minutos";
    }
}


