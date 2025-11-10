public class Gerente : Empleado
{
    public double BonoAnual { get; set; }

    public override double CalcularSalarioAnual()
    {
        return (SalarioBase * 12) + BonoAnual;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine($"GERENTE:\nNombre: {Nombre}\nID: {ID}\nSalario Base: {SalarioBase:C}\nBono Anual: {BonoAnual:C}\nSalario Anual: {CalcularSalarioAnual():C}\n");
    }
}
