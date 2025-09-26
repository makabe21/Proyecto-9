
/*
using System;

class Vehiculo
{
    public string Marca { get; set; }
    public string Modelo { get; set; }

    public Vehiculo(string marca, string modelo)
    {
        Marca = marca;
        Modelo = modelo;
    }

    public virtual void MostrarInfo()
    {
        Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}");
    }
}

class Motocicleta : Vehiculo
{
    public int Cilindraje { get; set; }

    public Motocicleta(string marca, string modelo, int cilindraje)
        : base(marca, modelo)
    {
        Cilindraje = cilindraje;
    }

    public override void MostrarInfo()
    {
        Console.WriteLine($"Motocicleta -> Marca: {Marca}, Modelo: {Modelo}, Cilindraje: {Cilindraje}cc");
    }
}

class Camion : Vehiculo
{
    public int CapacidadCarga { get; set; } // en toneladas

    public Camion(string marca, string modelo, int capacidadCarga)
        : base(marca, modelo)
    {
        CapacidadCarga = capacidadCarga;
    }

    public override void MostrarInfo()
    {
        Console.WriteLine($"Camión -> Marca: {Marca}, Modelo: {Modelo}, Capacidad de carga: {CapacidadCarga} toneladas");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Vehiculo moto = new Motocicleta("Yamaha", "R15", 150);
        Vehiculo camion = new Camion("Volvo", "FH16", 25);

        moto.MostrarInfo();
        camion.MostrarInfo();
    }
}
*/

using System;
using System.Collections.Generic;

class Empleado
{
    public string Nombre { get; set; }
    public string Puesto { get; set; }
    public List<string> Certificaciones { get; set; }

    public Empleado(string nombre, string puesto)
    {
        Nombre = nombre;
        Puesto = puesto;
        Certificaciones = new List<string>();
    }

    public virtual void MostrarInfo()
    {
        Console.WriteLine($"Nombre: {Nombre}, Puesto: {Puesto}");
        Console.WriteLine("Certificaciones: " + string.Join(", ", Certificaciones));
    }
}

class Gerente : Empleado
{
    public int NumeroEmpleadosACargo { get; set; }

    public Gerente(string nombre, int numEmpleados)
        : base(nombre, "Gerente")
    {
        NumeroEmpleadosACargo = numEmpleados;
    }

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Empleados a cargo: {NumeroEmpleadosACargo}");
    }
}

class Programador : Empleado
{
    public string LenguajePrincipal { get; set; }

    public Programador(string nombre, string lenguaje)
        : base(nombre, "Programador")
    {
        LenguajePrincipal = lenguaje;
    }

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Lenguaje principal: {LenguajePrincipal}");
    }
}

class Programa
{
    static void Main(string[] args)
    {
        Gerente gerente = new Gerente("Laura López", 10);
        gerente.Certificaciones.Add("Liderazgo");
        gerente.Certificaciones.Add("Gestión de Proyectos");

        Programador programador = new Programador("Carlos Pérez", "C#");
        programador.Certificaciones.Add("Scrum Master");
        programador.Certificaciones.Add("Azure Fundamentals");

        gerente.MostrarInfo();
        Console.WriteLine();
        programador.MostrarInfo();
    }
}
