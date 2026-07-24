namespace MiniRpg;

public class Personaje
{
    public required string Nombre { get; set; }
    public required int Vida { get; set; }
    public required int MaxVida { get; set;}
    public required int Ataque { get; set; }
    public int AtaqueBonus { get; set; } = 0;
    public int AtaqueBonusTurnos { get; set; } = 0;
    public bool EstaVivo => Vida > 0;
    public bool EstaDefendiendose { get; set; } = false;
    public int CooldownDefensa { get; set; } = 0;

    public void Atacar(Personaje objetivo, TipoAtaque tipo)
    {

        (int min, int max) = tipo switch
        {
            TipoAtaque.Puño => (2, 4),
            TipoAtaque.Patada => (3, 7),
            TipoAtaque.Espada => (7, 13),
            _ => (0, 0)
        };

        int daño = Random.Shared.Next(min, max + 1) + this.AtaqueBonus;

        bool esCritico = Random.Shared.Next(1, 101) <=10; // 10% de probabilidad de crítico

        if (esCritico)
        {
            daño *=2; // Duplicar el daño si es crítico
            Console.WriteLine($"¡{this.Nombre} hace un GOLPE CRÍTICO!");
        }
        
        if (objetivo.EstaDefendiendose)
        {
            daño /= 2; // Reducir el daño a la mitad si el objetivo se está defendiendo
            objetivo.EstaDefendiendose = false; // Resetear la defensa después de recibir un ataque
            Console.WriteLine($"{objetivo.Nombre} se defiende y recibe solo {daño} de daño.");
            
        }
        objetivo.Vida -= daño;
        Console.WriteLine($"{this.Nombre} golpea a  {objetivo.Nombre} con {tipo} por {daño} (a {objetivo.Nombre} le quedan {objetivo.Vida} HP)");

    }

    public void Defenderse()
    {
        this.EstaDefendiendose = true;
        this.Vida += 1;
        this.CooldownDefensa = 3; // El personaje estará defendido durante 3 turnos
        this.Vida = Math.Min(this.Vida + 1, this.MaxVida); // Asegurarse de que la vida no exceda el máximo
        Console.WriteLine($"{this.Nombre} se defiende (+1 HP, próximo golpe recibido a la mitad). Vida: {this.Vida}");
    }

    public virtual void JugarTurno(Personaje objetivo, List<Personaje> aliados)
    {
        this.Atacar(objetivo, TipoAtaque.Puño);
    }

    public void PasarTurno()
    {
        if (CooldownDefensa > 0) CooldownDefensa--;

        if (AtaqueBonusTurnos > 0)
        {
            AtaqueBonusTurnos--;
            if (AtaqueBonusTurnos == 0)
            {
                AtaqueBonus = 0;
                Console.WriteLine($"El bonus de ataque de {this.Nombre} se acabó.");
            }
        }
    }

    public void Enfurecer(Personaje aliado)
    {
        aliado.AtaqueBonus = 1;
        aliado.AtaqueBonusTurnos = 3;
        Console.WriteLine($"¡{this.Nombre} enfurece a {aliado.Nombre}! +1 ataque por 3 turnos.");
    }

    public virtual string DescribirHabilidad() => "";

}  