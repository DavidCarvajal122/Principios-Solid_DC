using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// PATRÓN FACTORY METHOD - Creator concreto para Ford Escape.
    ///
    /// Nuevo modelo solicitado por el Arquitecto de Software:
    ///   - Color: Red
    ///   - Marca: Ford
    ///   - Modelo: Escape
    ///
    /// Para agregar más modelos en el futuro:
    ///   1. Crear nueva clase FordXxxCreator : Creator
    ///   2. Agregar acción AddXxx() en HomeController
    public class FordEscapeCreator : Creator
    {
        public override Vehicle Create()
        {
            return new CarBuilder()
                .SetModel("Escape")
                .SetColor("Red")
                .SetBrand("Ford")
                .Build();
        }
    }
}
