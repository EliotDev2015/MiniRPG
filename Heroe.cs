namespace MiniRpg;

public class Heroe : Personaje
{
    public int Pociones { get; set; } = 3;
    public bool Curarse()
    {
        if(Pociones == 0)
        {
            Console.WriteLine("No te quedan pociones.");
            return false;
        }
        if(Vida == MaxVida)
        {
            Console.WriteLine("Ya estás a full en HP, no gastes una poción.");
            return false;
        }
        int cantidad = 10;
        Vida = Math.Min(Vida + cantidad, MaxVida);
        Pociones--;
        Console.WriteLine($"{Nombre} bebe una poción (+{cantidad} HP, ahora {Vida}/{MaxVida}). Pociones restantes: {Pociones}");
        return true;
    }
}