# MiniRpg

Mini RPG por consola en C# .NET 8 — combate por turnos con IA reactiva, buffs temporales y decisiones tácticas. Proyecto de aprendizaje.

## Descripción

Controlás a **Arthas**, un héroe que enfrenta un grupo de enemigos con habilidades propias. Cada turno elegís entre atacar (con distintos tipos de golpe), defenderte, usar una poción o huir. Los enemigos también toman decisiones — se defienden cuando están heridos, o buffean a sus aliados en situaciones críticas.

## Cómo se juega

**Menú principal:**

- **[A]** Atacar — abre submenú de tipo de golpe y selección de objetivo
- **[D]** Defender — reduce el próximo golpe recibido a la mitad + cura 1 HP (cooldown 3 turnos)
- **[C]** Curarse — usa una poción (+10 HP; 3 por partida)
- **[H]** Huir

**Tipos de ataque:**

| Tecla | Golpe | Daño |
|-------|-------|------|
| P     | Puño   | 2 – 4  |
| K     | Patada | 3 – 7  |
| E     | Espada | 7 – 13 |

Cada golpe tiene **10% de probabilidad de crítico** (daño duplicado).

## Enemigos

- **Slime verde** (40 HP) — se defiende cuando queda con menos de 20 HP
- **Slime rojo** (30 HP) — se defiende cuando queda con menos de 20 HP
- **Grimtooth el Goblin** (60 HP) — enfurece a un aliado (+1 ataque por 3 turnos) cuando queda herido. Una sola vez por combate

## Cómo correrlo

Requisitos: **.NET SDK 8 o superior**.

```bash
git clone https://github.com/EliotDev2015/MiniRPG.git
cd MiniRPG
dotnet run
```

## Estructura del proyecto

```
MiniRpg/
├── Program.cs        # Punto de entrada (16 líneas)
├── Combate.cs        # Orquesta el loop del juego
├── Personaje.cs      # Clase base: vida, ataque, defensa, buffs
├── Heroe.cs          # El jugador (con pociones)
├── Slime.cs          # Enemigo defensivo
├── Goblin.cs         # Enemigo con habilidad de buff-a-aliado
└── TipoAtaque.cs     # Enum de tipos de golpe
```

## Conceptos de C# aplicados

Herencia, polimorfismo con `virtual`/`override`, `required` properties, switch expressions, nullable types, tuplas con deconstrucción, LINQ (`Any`, `Where`, `First`, `FirstOrDefault`, `ToList`), lambdas, generics, `Random.Shared`, `Math.Min` para clampear, guard clauses con early returns, local functions con captura de scope, encapsulación con `private readonly`, composition root.

## Roadmap

- [ ] Guardar/cargar partida (JSON con `System.Text.Json`)
- [ ] Modo campaña — múltiples combates encadenados
- [ ] Nuevos enemigos con habilidades distintas
- [ ] Sistema de experiencia y niveles
- [ ] Interfaz gráfica (MonoGame / Godot)

---

_Proyecto personal de aprendizaje — cualquier feedback bienvenido._