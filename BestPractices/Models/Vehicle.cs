using System;

namespace Best_Practices.Models
{
    /// <summary>
    /// Clase abstracta base para todos los vehículos.
    /// Principio OCP: abierta para extensión (subclases), cerrada para modificación.
    /// </summary>
    public abstract class Vehicle : IVehicle
    {
        #region Private properties
        private bool _isEngineOn { get; set; }
        #endregion

        #region Properties
        public readonly Guid ID;
        public virtual int Tires { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double Gas { get; set; }
        public double FuelLimit { get; set; }

        // Propiedad agregada por requisito del equipo de negocio (año actual por defecto)
        public int Year { get; set; }
        #endregion

        #region Constructors
        public Vehicle(string color, string brand, string model, double fuelLimit = 10)
        {
            ID = Guid.NewGuid();
            Color = color;
            Brand = brand;
            Model = model;
            FuelLimit = fuelLimit;
            Year = DateTime.Now.Year; 
        }
        #endregion

        #region Methods
        public void AddGas()
        {
            if (Gas < FuelLimit)  //antes era <= lo cual impedía detectar tanque lleno
            {
                Gas += 0.1;
            }
            else
            {
                throw new Exception("Gas Full");
            }
        }

        public void StartEngine()
        {
            if (_isEngineOn)
                throw new Exception("Engine is already on");
            if (NeedsGas())
                throw new Exception("No enough gas. You need to go to Gas Station");
            _isEngineOn = true;
        }

        public bool NeedsGas() => !(Gas > 0);

        public bool IsEngineOn() => _isEngineOn;

        public void StopEngine()
        {
            if (!_isEngineOn)
                throw new Exception("Engine already stopped");
            _isEngineOn = false;
        }
        #endregion
    }
}
