// Juego de gestión de una empresa de reparto, en consola.
// Es el código del ejercicio de Factory Method, ya terminado: cada
// transporte crea su motor con CrearMotor().
//
// Cada transporte hace una ruta de tres entregas. Si se queda sin
// combustible por el camino, recarga y lo vuelve a intentar.
//
// Solución del paso 1: una solución válida, no la única.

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

public class MotorSalto : IMotor
{
    static MotorSalto? instancia;

    // Privado: nadie de fuera puede hacer new MotorSalto().
    private MotorSalto()
    {
        Console.WriteLine("  * Se enciende el motor de salto");
    }

    // La única manera de conseguir el motor. Lo crea la primera vez que
    // alguien lo pide (inicialización perezosa) y desde entonces devuelve
    // siempre el mismo.
    public static MotorSalto Instancia
    {
        get
        {
            if (instancia == null)
            {
                instancia = new MotorSalto();
            }
            return instancia;
        }
    }

    public bool Mover(int km)
    {
        Console.WriteLine($"  Salta {km} km a través de otra dimensión");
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

public class TransporteMagico : Transporte
{
    public TransporteMagico(string nombre) : base(nombre) { }

    protected override IMotor CrearMotor()
    {
        return MotorSalto.Instancia;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        new TransporteCombustion("Tractor Amarillo").Repartir();
        new TransporteElectrico("Furgoneta Verde").Repartir();
        new TransporteMagico("Nave Alfa").Repartir();
        new TransporteMagico("Nave Beta").Repartir();
    }
}
