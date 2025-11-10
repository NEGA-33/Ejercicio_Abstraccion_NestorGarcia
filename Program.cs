
Gerente gerente = new Gerente
{
    Nombre = "María López",
    ID = 1,
    SalarioBase = 25000,
    BonoAnual = 15000
};

Desarrollador dev = new Desarrollador
{
    Nombre = "Carlos Pérez",
    ID = 2,
    SalarioBase = 20000,
    LenguajePrincipal = "C#"
};

Contador contador = new Contador
{
    Nombre = "Ana Torres",
    ID = 3,
    SalarioBase = 18000,
    HorasExtras = 40,
    PagoPorHoraExtra = 200
};

gerente.MostrarInformacion();
dev.MostrarInformacion();
contador.MostrarInformacion();
