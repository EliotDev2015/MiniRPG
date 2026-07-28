namespace MiniRpg;

public class Slime : Personaje
{
    public override void JugarTurno(Personaje objetivo, List<Personaje> aliados)
    {
        bool tieneMiedo = this.Vida < 20; // El Slime tiene miedo si su vida es menor a 20
        bool puedeDefender = this.CooldownDefensa == 0;

        if (tieneMiedo && puedeDefender)
        {
            this.Defenderse();
        }
        else
        {
            this.Atacar(objetivo, TipoAtaque.Puño);
        }
    }

    public override string DescribirHabilidad()
    => "Se defiende cuando queda con menos de 20 HP";
}