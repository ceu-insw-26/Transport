// Juego de gestión de una empresa de reparto, en consola.
// Es el código del ejercicio de Factory Method, ya terminado: cada
// transporte crea su motor con CrearMotor().
//
// Cada transporte hace una ruta de tres entregas. Si se queda sin
// combustible por el camino, recarga y lo vuelve a intentar.
//
// Solución hasta la nueva variante (paso 3): una solución válida, no la única.

public interface IMotor
{
    bool Mover(int km);
    void Recargar();
}

public class MotorCombustion : IMotor
{
    int autonomia = 0;

    public bool Mover(int km)
    {
        if (autonomia < km)
        {
            Console.WriteLine($"  No puede avanzar {km} km: no queda gasolina");
            return false;
        }
        Console.WriteLine($"  Avanza {km} km con gasolina");
        autonomia -= km;
        return true;
    }

    public void Recargar()
    {
        autonomia = Math.Min(autonomia + 500, 1000);
        Console.WriteLine($"  Echa gasolina: autonomía {autonomia} km");
    }
}

public class MotorElectrico : IMotor
{
    int autonomia = 0;

    public bool Mover(int km)
    {
        if (autonomia < km)
        {
            Console.WriteLine($"  No puede avanzar {km} km: no queda batería");
            return false;
        }
        Console.WriteLine($"  Avanza {km} km con electricidad");
        autonomia -= km;
        return true;
    }

    public void Recargar()
    {
        autonomia = Math.Min(autonomia + 300, 800);
        Console.WriteLine($"  Carga la batería: autonomía {autonomia} km");
    }
}

// Ya no es un Singleton. El constructor es público y no hay Instancia:
// cada partida crea su motor de salto y se lo da a sus transportes mágicos.
// Que haya uno solo por partida lo garantiza Partida, que es quien lo crea.
//
// Otra opción que también da esta salida: dejar el Singleton y añadir un
// método estático Reiniciar() que borra la instancia, y llamarlo al empezar
// cada partida. Funciona, pero cada partida nueva tiene que acordarse de
// llamarlo, y sigue habiendo un solo motor para todo el programa.
public class MotorSalto : IMotor
{
    int kmSaltados = 0;

    public int KmSaltados => kmSaltados;

    public bool Mover(int km)
    {
        Console.WriteLine($"  Salta {km} km a través de otra dimensión");
        kmSaltados += km;
        return true;
    }

    public void Recargar()
    {
        Console.WriteLine("  El motor de salto no necesita recargar");
    }
}

public abstract class Transporte
{
    string nombre;
    IMotor? motor;
    int kmRecorridos = 0;

    protected Transporte(string nombre)
    {
        this.nombre = nombre;
    }

    // El método factoría: cada subclase decide qué motor crea.
    protected abstract IMotor CrearMotor();

    // El motor se crea la primera vez que hace falta, y no en el
    // constructor. Así una subclase puede usar sus propios campos en
    // CrearMotor(): cuando se ejecuta el constructor de Transporte, el de la
    // subclase todavía no ha empezado y sus campos aún no tienen valor.
    IMotor Motor
    {
        get
        {
            if (motor == null)
            {
                motor = CrearMotor();
            }
            return motor;
        }
    }

    void Mover(int km)
    {
        while (!Motor.Mover(km))
        {
            Motor.Recargar();
        }
        kmRecorridos += km;
    }

    public void Repartir()
    {
        Console.WriteLine($"> {nombre} sale a repartir");
        foreach (int km in new[] { 300, 500, 800 })
        {
            Mover(km);
            Console.WriteLine("  Paquete entregado");
        }
        Console.WriteLine($"> {nombre} ha recorrido {kmRecorridos} km");
    }
}

public class TransporteCombustion : Transporte
{
    public TransporteCombustion(string nombre) : base(nombre) { }

    protected override IMotor CrearMotor()
    {
        return new MotorCombustion();
    }
}

public class TransporteElectrico : Transporte
{
    public TransporteElectrico(string nombre) : base(nombre) { }

    protected override IMotor CrearMotor()
    {
        return new MotorElectrico();
    }
}

// Recibe el motor en el constructor. Ahora se ve en su firma que necesita
// un motor de salto: ya no es una dependencia escondida.
public class TransporteMagico : Transporte
{
    MotorSalto motorSalto;

    public TransporteMagico(string nombre, MotorSalto motorSalto) : base(nombre)
    {
        this.motorSalto = motorSalto;
    }

    protected override IMotor CrearMotor()
    {
        return motorSalto;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Partida(1);
        Partida(2);

        // Dos jugadores. Ninguna clase cambia: solo se crean dos motores.
        // Con un Singleton (aunque tenga Reiniciar) no se puede: los dos
        // jugadores compartirían el único motor.
        Console.WriteLine("=== Dos jugadores ===");
        var motorJugador1 = new MotorSalto();
        var motorJugador2 = new MotorSalto();
        new TransporteMagico("Nave Roja", motorJugador1).Repartir();
        new TransporteMagico("Nave Azul", motorJugador2).Repartir();
        new TransporteMagico("Nave Rosa", motorJugador1).Repartir();
        new TransporteMagico("Nave Celeste", motorJugador2).Repartir();
        Console.WriteLine($"=== Jugador 1: el motor de salto ha saltado {motorJugador1.KmSaltados} km ===");
        Console.WriteLine($"=== Jugador 2: el motor de salto ha saltado {motorJugador2.KmSaltados} km ===");
    }

    static void Partida(int numero)
    {
        Console.WriteLine($"=== Partida {numero} ===");
        // Un universo nuevo, con su motor de salto.
        var motorSalto = new MotorSalto();
        new TransporteCombustion("Tractor Amarillo").Repartir();
        new TransporteElectrico("Furgoneta Verde").Repartir();
        new TransporteMagico("Nave Alfa", motorSalto).Repartir();
        new TransporteMagico("Nave Beta", motorSalto).Repartir();
        Console.WriteLine($"=== Fin de la partida {numero}: el motor de salto ha saltado {motorSalto.KmSaltados} km ===");
    }
}
