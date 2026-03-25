using System;

abstract class Veiculo
{
 
    private string placa;
    private string marca;
    private string modelo;

    protected DateTime entrada;
    protected DateTime saida;

    public Veiculo(string placa, string marca, string modelo)
    {
        this.placa = placa;
        this.marca = marca;
        this.modelo = modelo;
    }

    public void RegistrarEntrada()
    {
        entrada = DateTime.Now;
    }

    public void RegistrarSaida()
    {
        saida = DateTime.Now;
    }

   
    public abstract double CalcularValor();
}

class Carro : Veiculo
{
    public Carro(string placa, string marca, string modelo)
        : base(placa, marca, modelo) { }

    public override double CalcularValor()
    {
        double horas = Math.Ceiling((saida - entrada).TotalHours);
        if (horas <= 1)
            return 12.0;
        else
            return 12.0 + (horas - 1) * 3.0;
    }
}

class Moto : Veiculo
{
    public Moto(string placa, string marca, string modelo)
        : base(placa, marca, modelo) { }

    public override double CalcularValor()
    {
        double horas = Math.Ceiling((saida - entrada).TotalHours);
        if (horas <= 1)
            return 7.0;
        else
            return 7.0 + (horas - 1) * 3.0;
    }
}

class Program
{
    static void Main()
    {
        Veiculo v1 = new Carro("ABC-1234", "Toyota", "Corolla");
        v1.RegistrarEntrada();

        v1.RegistrarSaida();
        Console.WriteLine("Valor Carro: R$ " + v1.CalcularValor());

        Veiculo v2 = new Moto("XYZ-5678", "Honda", "CG 160");
        v2.RegistrarEntrada();

        System.Threading.Thread.Sleep(2000);

        v2.RegistrarSaida();
        Console.WriteLine("Valor Moto: R$ " + v2.CalcularValor());
    }
}