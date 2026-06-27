using Best_Practices.Infraestructure.Factories;
using Best_Practices.Infraestructure.Singletons;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;

namespace Best_Practices.Controllers
{
    /// HomeController - Controlador principal de la aplicación.
    ///
    /// PRINCIPIOS SOLID aplicados:
    ///   SRP: solo maneja requests HTTP y delega lógica al repositorio/factories.
    ///   OCP: agregar modelos no requiere modificar este controlador (solo nuevos Creators).
    ///   DIP: depende de IVehicleRepository (abstracción), no de implementaciones concretas.
    ///
    /// PATRONES aplicados:
    ///   Factory Method: usa Creators para instanciar vehículos sin hardcodear constructores.
    ///   Repository: accede a datos a través de la interfaz IVehicleRepository.
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;

        // Inyección de dependencias: el contenedor IoC decide qué implementación usar
        public HomeController(IVehicleRepository vehicleRepository, ILogger<HomeController> logger)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel();
            model.Vehicles = VehicleCollection.Instance.Vehicles;
            string error = Request.Query.ContainsKey("error") ? Request.Query["error"].ToString() : null;
            ViewBag.ErrorMessage = error;
            return View(model);
        }

        [HttpGet]
        public IActionResult AddMustang()
        {
            // Factory Method: delegamos la creación completa al Creator especializado
            var factory = new FordMustangCreator();
            var vehicle = factory.Create();   // Builder interno: Ford, Mustang, Red, Year=actual
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult AddExplorer()
        {
            var factory = new FordExplorerCreator();
            var vehicle = factory.Create();   // Builder interno: Ford, Explorer, Black, Year=actual
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        /// <summary>
        /// Nuevo modelo Ford Escape.
        /// Se agregó esta acción sin modificar ningún Creator existente (OCP).
        /// </summary>
        [HttpGet]
        public IActionResult AddEscape()
        {
            var factory = new FordEscapeCreator();
            var vehicle = factory.Create();   
            _vehicleRepository.AddVehicle(vehicle);
            return Redirect("/");
        }

        [HttpGet]
        public IActionResult StartEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StartEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddGas(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StopEngine();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                return Redirect($"/?error={ex.Message}");
            }
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
