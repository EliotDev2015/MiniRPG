
namespace MiniRpg;

public class Goblin : Personaje
{
    public bool YaEnfurecio { get; set; } = false;
    public override void JugarTurno(Personaje objetivo, List<Personaje> aliados)
    {
        bool estaLastimado = this.Vida < 35;

        Personaje? compañero = aliados.FirstOrDefault(a => a != this && a.EstaVivo);
        if (estaLastimado && !YaEnfurecio && compañero != null)
        {
            this.Enfurecer(compañero);
            YaEnfurecio = true;
        }
        else
        {
            this.Atacar(objetivo, TipoAtaque.Puño);
        }
    }

    public override string DescribirHabilidad()
    => "Enfurece a un aliado cuando queda con menos de 35 HP (una sola vez)";
}