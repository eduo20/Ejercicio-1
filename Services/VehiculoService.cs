using Ejercicio_1.Models;
using System.Text.Json;



namespace Ejercicio_1.Services

{
    public class VehiculoService
    {
        private readonly string _rutaDelArchivo = "vehiculo.json";

        public void Guardad(Vehiculo nuevaVenta)
        {

            List<Vehiculo> lista2 = new();
            if (File.Exists(_rutaDelArchivo))
            {
                var existeLista = File.ReadAllText(_rutaDelArchivo);
                lista2 = JsonSerializer.Deserialize<List<Vehiculo>>(existeLista) ?? new();

            }
            lista2.Add(nuevaVenta);

            var venta = new JsonSerializerOptions { WriteIndented = true };
            var nuevoJson = JsonSerializer.Serialize(lista2, venta);
            File.WriteAllText(_rutaDelArchivo, nuevoJson);

        }

        public List<Vehiculo> Leer()
        {
            if (!File.Exists(_rutaDelArchivo))
            
                return new List<Vehiculo>();

                try
                {
                    var venta = File.ReadAllText(_rutaDelArchivo);
                    return JsonSerializer.Deserialize<List<Vehiculo>>(venta) ?? new List<Vehiculo>();

                }
                catch{
                    return new List<Vehiculo>();
                }
                    
       
                }
        }

    }

