public class Desarrollador : Empleado
{
    public string LenguajePrincipal { get; set; } = "";

    public override double CalcularSalarioAnual()
    {
        return SalarioBase * 12;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine($"DESARROLLADOR:\nNombre: {Nombre}\nID: {ID}\nSalario Base: {SalarioBase:C}\nLenguaje Principal: {LenguajePrincipal}\nSalario Anual: {CalcularSalarioAnual():C}\n");
    }
}
