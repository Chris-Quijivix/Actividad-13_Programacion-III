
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

    List<Dispositivo> dispositivos = new List<Dispositivo>();
    
      

}
