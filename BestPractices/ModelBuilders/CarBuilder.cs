using Best_Practices.Models;
using System;

namespace Best_Practices.ModelBuilders
{

    /// PATRÓN BUILDER: Construye objetos Car con propiedades por defecto configurables.
    ///
    /// Ventajas:
    ///   - Solo se agregan nuevos campos privados y métodos Set().
    ///   - No se modifica Car, Vehicle, ni ningún Creator existente.
    ///   - Los valores por defecto están centralizados.
    ///   - La interfaz fluida hace el código legible y mantenible.
    public class CarBuilder
    {
        // --- Valores por defecto ---
        private string _brand = "Ford";
        private string _model = "Mustang";
        private string _color = "Red";
        private int _year = DateTime.Now.Year;  // Año actual (requisito de negocio)

        // === Propiedades preparadas para el próximo sprint ===
        // Para agregar, descomentar y agregar el método SetXxx() correspondiente:
        // private string _engineType = "V8";
        // private int _doors = 4;
        // private string _transmission = "Automatic";
        // private string _fuelType = "Gasoline";
        // private int _mileage = 0;
        // private string _vin = "";

        public CarBuilder SetBrand(string brand)  { _brand = brand; return this; }
        public CarBuilder SetModel(string model)  { _model = model; return this; }
        public CarBuilder SetColor(string color)  { _color = color; return this; }
        public CarBuilder SetYear(int year)       { _year = year;   return this; }

        // Agregar aquí SetEngineType(), SetDoors(), etc. en el siguiente sprint

        /// <summary>
        /// Construye y retorna el objeto Car completamente inicializado.
        /// </summary>
        public Car Build()
        {
            var car = new Car(_color, _brand, _model);
            car.Year = _year;
            return car;
        }
    }
}
