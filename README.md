# Patrón Singleton

El patrón de hoy es Singleton. Nystrom lo presenta como un patrón que casi
siempre conviene evitar; en este ejercicio lo programáis y después veis
por qué.

- https://gameprogrammingpatterns.com/singleton.html
- https://refactoring.guru/es/design-patterns/singleton

## Contexto

Es el mismo juego de gestión de una empresa de reparto, con el código del
ejercicio de Factory Method ya terminado: cada transporte crea su motor con
`CrearMotor()`.

Llega a la flota el **motor de salto**: no gasta combustible, porque
teletransporta el vehículo. Solo existe uno en todo el universo, pero como
vive en 17 dimensiones, todos los transportes mágicos lo pueden compartir.

El código funciona: no hay ningún bug escondido.

## Cómo trabajar este ejercicio

El ejercicio completo es más largo que la clase, y es a propósito:

- **En clase** hacemos juntos la parte en papel y la tarea, y ejecutamos
  la nueva partida.
- **En casa** arregláis la nueva partida y hacéis la nueva variante y el
  ejercicio avanzado. No son opcionales: hacer el ejercicio entero, hasta el
  final, es la manera de comprobar vosotros mismos que entendéis el patrón.

Hay una rama con la solución de cada paso, disponible desde el principio
(el enlace está al final de cada apartado). Cada una es una solución
válida, no la única. Un consejo: si abrís una solución porque os habéis
atascado, cerradla después y rehaced el paso sin mirarla. Entender una
solución leída no es lo mismo que saber escribirla. Y si tenéis dudas,
escribidme.

## Antes de tocar nada (~5 min)

En papel:

1. Si cada transporte mágico hace `new MotorSalto()` en su `CrearMotor()`,
   ¿cuántos motores de salto hay? ¿Qué impide que alguien cree otro?
2. ¿Quién debería crear el motor de salto? ¿Cómo llega después a cada
   transporte mágico?

## Tarea

Aplicad Singleton:

- Una clase `MotorSalto` que cumple `IMotor`. Nadie de fuera puede hacer
  `new MotorSalto()`. La única instancia se consigue con
  `MotorSalto.Instancia`, que la crea la primera vez que alguien la pide.
- El constructor de `MotorSalto` escribe `  * Se enciende el motor de salto`.
  Así veréis cuántas veces se crea.
- Una subclase `TransporteMagico`, que lleva el motor de salto.

Estos son los dos métodos del motor de salto:

```csharp
public bool Mover(int km)
{
    Console.WriteLine($"  Salta {km} km a través de otra dimensión");
    return true;
}

public void Recargar()
{
    Console.WriteLine("  El motor de salto no necesita recargar");
}
```

Añadid al final de `Main`:

```csharp
new TransporteMagico("Nave Alfa").Repartir();
new TransporteMagico("Nave Beta").Repartir();
```

Aquí el test se pondrá en rojo, y es lo esperado: el programa ahora hace más
cosas. Mirad en "Cómo comprobar" cómo traer la salida esperada de este paso.
¿Cuántas veces sale el mensaje del motor? Probad a crear el motor con `new`
en `CrearMotor()` y mirad la diferencia del test.

Solución de este paso: rama
[`solution-1-singleton`](https://github.com/ceu-insw-26/Transport/tree/solution-1-singleton).

## Nueva partida

En clase solo lo ejecutamos; lo arregláis en casa.

Al terminar una partida, el jugador puede empezar otra sin cerrar el juego.
Cada partida empieza en un universo nuevo: nada de la partida anterior se
conserva. Además, al final de cada partida el juego dice cuántos km ha
saltado el motor de salto en esa partida.

- `MotorSalto` cuenta los km que salta, y los da con una propiedad
  `KmSaltados`.
- Quitad el mensaje del constructor de `MotorSalto`: ya ha cumplido su
  función.
- Dejad `Main` así:

```csharp
public static void Main(string[] args)
{
    Partida(1);
    Partida(2);
}

static void Partida(int numero)
{
    Console.WriteLine($"=== Partida {numero} ===");
    new TransporteCombustion("Tractor Amarillo").Repartir();
    new TransporteElectrico("Furgoneta Verde").Repartir();
    new TransporteMagico("Nave Alfa").Repartir();
    new TransporteMagico("Nave Beta").Repartir();
    Console.WriteLine($"=== Fin de la partida {numero}: el motor de salto ha saltado {MotorSalto.Instancia.KmSaltados} km ===");
}
```

Ejecutadlo. ¿Cuántos km dice la partida 2? ¿Por qué?

Después, arreglad el programa: cada partida tiene que empezar con un motor
de salto nuevo. Podéis cambiar `Partida`. Hay más de una manera de
hacerlo: antes de programar, pensad dos y decidid cuál preferís. ¿Qué
pasaría con cada una si alguien añade una partida 3 y se olvida de algo?

Solución de este paso: rama
[`solution-2-nueva-partida`](https://github.com/ceu-insw-26/Transport/tree/solution-2-nueva-partida).

## Nueva variante: dos jugadores

En el modo de dos jugadores, cada jugador tiene su empresa en su propio
universo, con su propio motor de salto. Juegan a la vez, por turnos.

Añadid esto al final de `Main`, y completadlo:

```csharp
// Dos jugadores
Console.WriteLine("=== Dos jugadores ===");
// Jugador 1: Nave Roja y Nave Rosa. Jugador 2: Nave Azul y Nave Celeste.
// Reparten por turnos, en este orden: Roja, Azul, Rosa, Celeste.
// Al final se escribe, para cada jugador:
//   === Jugador 1: el motor de salto ha saltado 3200 km ===
```

¿Qué clases habéis tenido que tocar? ¿Cuáles no? Si en la nueva partida
habíais elegido otra manera, ¿os habría servido aquí?

Solución de este paso: rama
[`solution-3-dos-jugadores`](https://github.com/ceu-insw-26/Transport/tree/solution-3-dos-jugadores).

## Ejercicio avanzado (para estudiar)

No es para hacerlo en clase. Continúa desde los dos jugadores.

**Lo que cuesta el combustible.** Cada recarga cuesta dinero: echar
gasolina, 60 €; cargar la batería, 20 €. El motor de salto no gasta nada.

- Cada línea de recarga dice lo que cuesta, al final:
  `  Echa gasolina: autonomía 500 km (60 €)`.
- Al final de cada partida, después de la línea del motor de salto, el juego
  escribe lo que ha gastado la empresa en esa partida:
  `=== Gasto en combustible: 360 € ===`.

Antes de programar, decidid dónde viven los precios y dónde se lleva la
cuenta de lo gastado. Lo más rápido parece una clase con una instancia
global a la que todos llaman (`Caja.Instancia.Pagar(60)`). ¿Funcionaría con
dos partidas seguidas? ¿Hace falta? ¿Los precios son el mismo caso que la
cuenta?

Solución: rama
[`solution-4-gastos`](https://github.com/ceu-insw-26/Transport/tree/solution-4-gastos).

## Cómo comprobar

```
dotnet test
```

**No está permitido modificar los tests.** El test de aprobación
(`Vehicle.Tests/EntregaCompleta.EjecucionCompleta`) ejecuta el programa
entero y compara su salida con la guardada, línea a línea y en el mismo
orden. Si la salida es la misma antes y después de vuestro cambio, el test
sigue en verde.

Todos los pasos de este ejercicio cambian la salida, así que ponen el test
en rojo. Para comprobarlos, traed la salida esperada de la rama de ese paso
y volved a ejecutar el test. Por ejemplo, para la tarea:

```
git fetch origin
git checkout origin/solution-1-singleton -- Vehicle.Tests
dotnet test
```

Solo cambia el fichero con la salida guardada; el test es el mismo.

## Tiempo

- En clase: la parte en papel, la tarea y ejecutar la nueva partida.
- En casa: arreglar la nueva partida (~20 min), la nueva variante (~15 min)
  y el ejercicio avanzado (~40 min).

## Entrega

No hay entrega. La rama `solution` tiene la solución completa, con todos
los pasos.

## Preguntas para reflexionar

- Con el Singleton de la tarea, ¿qué clases usan el motor de salto? ¿Cómo
  lo sabéis sin leer todo el código? ¿Y después de arreglar la nueva
  partida?
- Singleton resuelve dos problemas a la vez: que solo haya una instancia y
  que se pueda usar desde cualquier sitio. ¿Cuál de los dos necesitaba de
  verdad este juego?
- Después de arreglar la nueva partida, ¿qué impide crear dos motores de
  salto en la misma partida? ¿Es grave?
- `Console` también se usa desde cualquier sitio. El test captura la
  salida con `Console.SetOut`. ¿Qué pasaría si dos tests se ejecutaran a la
  vez?
- ¿Cuándo os parece aceptable que algo sea global? Pensad en los precios
  del ejercicio avanzado.
