using MiniRpg;

var heroe = new Heroe
{
    Nombre = "Arthas",
    Vida = 50,
    MaxVida = 50,
    Ataque = 8
};

var enemigos = new List<Personaje>
{
    new Slime {Nombre = "Slime verde", Vida = 40, MaxVida = 40, Ataque = 5},
    new Slime {Nombre = "Slime rojo", Vida = 30, MaxVida = 30, Ataque = 6},
    new Goblin {Nombre = "Grimtooth", Vida = 60, MaxVida = 60, Ataque = 8}
};

new Combate(heroe, enemigos).Iniciar();

