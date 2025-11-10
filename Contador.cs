public class Contador : Empleado
{
    public int HorasExtras { get; set; }
    public double PagoPorHoraExtra { get; set; }

    public override double CalcularSalarioAnual()
    {
        return (SalarioBase * 12) + (HorasExtras * PagoPorHoraExtra);
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine($"CONTADOR:\nNombre: {Nombre}\nID: {ID}\nSalario Base: {SalarioBase:C}\nHoras Extras: {HorasExtras}\nPago por Hora Extra: {PagoPorHoraExtra:C}\nSalario Anual: {CalcularSalarioAnual():C}\n");
    }
}
