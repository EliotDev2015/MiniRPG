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
MostrarRoster();

void EnemigosContragolpean()
{
    foreach (var enemigo in enemigos.Where(e => e.EstaVivo))
    {
        enemigo.JugarTurno(heroe, enemigos);
    }
}

Personaje? ElegirObjetivo()
{
    var vivos = enemigos.Where(e => e.EstaVivo).ToList();

    if (vivos.Count == 1)
    {
        return vivos[0];
    }

    Console.WriteLine("¿A quién atacas?");
    for (int i = 0; i < vivos.Count; i++)
    {
        Console.WriteLine($"[{i + 1}] {vivos[i].Nombre} ({vivos[i].Vida} HP)");
    }

    var teclaObjetivo = Console.ReadKey(true).KeyChar;
    if (!char.IsDigit(teclaObjetivo))
    {
        Console.WriteLine("Objetivo inválido, pierdes el turno.");
        return null;
    }

    int indice = int.Parse(teclaObjetivo.ToString()) - 1;
    if (indice < 0 || indice >= vivos.Count)
    {
        Console.WriteLine("Número fuera de rango, pierdes el turno.");
        return null;
    }

    return vivos[indice];
}

void MostrarRoster()
{
    Console.WriteLine("Enemigos a los que te enfrentas:");
    foreach (var enemigo in enemigos)
    {
        string habilidad = enemigo.DescribirHabilidad();
        if (habilidad == "")
        {
            Console.WriteLine($"- {enemigo.Nombre} ({enemigo.Vida} HP)");
        }
        else
        {
            Console.WriteLine($"- {enemigo.Nombre} ({enemigo.Vida} HP): {habilidad}");
        }
    }
    Console.WriteLine();
}

while (heroe.EstaVivo && enemigos.Any(e => e.EstaVivo))
{
    Console.WriteLine("\n¿Qué hacer? [A] Atacar / [D] Defender / [C] Curarse / [H] huir");
    var tecla = Console.ReadKey(true).Key;

    switch (tecla)
    {
        case ConsoleKey.A:
            Console.WriteLine("¿Cómo atacás? [P] Puño (2 - 4) / [K] Patada (3 - 7) / [E] Espada (7 - 13)");
            var golpe = Console.ReadKey(true).Key;

            TipoAtaque? tipoElegido = golpe switch
            {
                ConsoleKey.P => TipoAtaque.Puño,
                ConsoleKey.K => TipoAtaque.Patada,
                ConsoleKey.E => TipoAtaque.Espada,
                _ => null
            };

            if (tipoElegido == null)
            {
                Console.WriteLine("Golpe invalido, pierdes el turno");
            }
            else
            {
                var objetivo = ElegirObjetivo();
                if (objetivo == null) break;

                Console.WriteLine($"Objetivo: {objetivo.Nombre}");
                heroe.Atacar(objetivo, tipoElegido.Value);
                EnemigosContragolpean();
            }

            break;

        case ConsoleKey.D:
            if (heroe.CooldownDefensa > 0)
            {
                Console.WriteLine($"Defensa en cooldown ({heroe.CooldownDefensa} turno{(heroe.CooldownDefensa == 1 ? "" : "s")} restante{(heroe.CooldownDefensa == 1 ? "" : "s")}).");
                break;
            }
            heroe.Defenderse();
            EnemigosContragolpean();
            break;

        case ConsoleKey.C:
            if (heroe.Curarse())
            {
                EnemigosContragolpean();
            }
            break;

        case ConsoleKey.H:
            Console.WriteLine($"{heroe.Nombre} ha huido del combate...");
            return;

        default:
            Console.WriteLine("No te entendí. Usa las teclas A, D, C o H");
            break;
    }

    heroe.PasarTurno();
    foreach (var enemigo in enemigos)
    {
        enemigo.PasarTurno();
    }
}

var resultado = heroe.EstaVivo switch
{
    true => $"{heroe.Nombre} ha ganado la batalla",
    false => "Los enemigos han ganado la batalla"
};
Console.WriteLine(resultado);

