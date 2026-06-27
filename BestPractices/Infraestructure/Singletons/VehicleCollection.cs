using Best_Practices.Models;
using System.Collections.Generic;

namespace Best_Practices.Infraestructure.Singletons
{
    /// <summary>
    /// PATRÓN SINGLETON: Garantiza una única instancia de la colección en memoria.
    ///
    /// MEJORAS
    ///   - Se agrega double-check locking con objeto _lock para thread-safety.
    ///   - En ASP.NET Core múltiples requests pueden llegar concurrentemente;
    ///     sin el lock, dos hilos podrían crear dos instancias distintas.
    ///   - Constructor privado para forzar el uso del patrón.
    /// </summary>
    public class VehicleCollection
    {
        private static VehicleCollection _instance;
        private static readonly object _lock = new object();

        public static VehicleCollection Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        // Double-check: verificar de nuevo dentro del lock
                        if (_instance == null)
                        {
                            _instance = new VehicleCollection();
                        }
                    }
                }
                return _instance;
            }
        }

        public ICollection<Vehicle> Vehicles { get; set; }

        // Constructor privado: impide instanciación externa
        private VehicleCollection()
        {
            Vehicles = new List<Vehicle>();
        }
    }
}
