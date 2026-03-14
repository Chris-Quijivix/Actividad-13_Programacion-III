
class Dispositivo
{
    public string Nombre;
    public double Rendimiento1;
    public double Rendimiento2;
    public double Rendimiento3;

    public double Promedio()
    {
        return (Rendimiento1 + Rendimiento2 + Rendimiento3) / 3;
    }

    public string Estado()
    {
        if (Promedio() >= 80)
        {
            return "Optimo";
        }
        else
        {
            return "Necesita Mantenimiento";
        }
    }

    public void Mostrar()
    {
      Console.WriteLine("Dispositivo: " + Nombre);
      Console.WriteLine("Promedio: " + Promedio());
      Console.WriteLine("Estado: " + Estado());
      Console.WriteLine();
     }    
}



class program
{
    static void Main()
    {
        List<Dispositivo> dispositivos = new List<Dispositivo>();

        Console.WriteLine("Cuantos dispositivos se van a registrar?: ");
        int numero = int.Parse(Console.ReadLine());

        for (int i = 0; i < numero; i++)
        {
            Dispositivo dis = new Dispositivo();

            Console.WriteLine("Dispositivo Numero: " + (i + 1));

            Console.WriteLine("Ingrese el nombre del dispositivo: ");
            dis.Nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el resultado de la primer prueba de rendimiento:  ");
            dis.Rendimiento1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el resultado de la segunda prueba de rendimiento:  ");
            dis.Rendimiento2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el resultado de la tercera prueba de rendimiento: ");
            dis.Rendimiento3 = double.Parse(Console.ReadLine());

            dispositivos.Add(dis);
        }

        Console.WriteLine("Lista de dispositivos:");

        double SumaDePromedio = 0;
        Dispositivo Mejor = dispositivos[0];

        foreach (Dispositivo dis in dispositivos)
        {
            dis.Mostrar();

            SumaDePromedio += dis.Promedio();

            if (dis.Promedio() > Mejor.Promedio())
            {
                Mejor = dis;
            }
        }

        double promedioGeneral = SumaDePromedio / dispositivos.Count();

        Console.WriteLine("Resultados");

        Console.WriteLine("Promedio general: " + promedioGeneral);

        Console.WriteLine("Dispositovos con mejores rendimientos");
        Mejor.Mostrar();

        Console.ReadKey();

    }
}