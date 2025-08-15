using Microsoft.AspNetCore.Mvc;
using FrontEmpleadosMVC.Models;
using System.Net.Http.Json;

namespace FrontEmpleadosMVC.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly HttpClient _http;

        public EmpleadosController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient();
            _http.BaseAddress = new Uri("http://localhost:5092/");
        }

       public async Task<IActionResult> Index()
        {
            var empleados = await _http.GetFromJsonAsync<List<EmpleadoDTO>>("/api/empleados");

            List<EmpleadoDTO> ConstruirArbol(List<EmpleadoDTO> lista, int? idJefe)
            {
                return lista
                    .Where(e => e.IdJefe == idJefe)
                    .Select(e => new EmpleadoDTO
                    {
                        IdEmpleado = e.IdEmpleado,
                        NombreCompleto = e.NombreCompleto,
                        PuestoDescripcion = e.PuestoDescripcion,
                        Puesto = e.Puesto,
                        IdJefe = e.IdJefe,
                        Subordinados = ConstruirArbol(lista, e.IdEmpleado) 
                    })
                    .ToList();
            }

            foreach (var emp in empleados)
                emp.Subordinados = new List<EmpleadoDTO>();

            var arbol = ConstruirArbol(empleados, null);

            return View(arbol);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Empleado empleado)
        {
            var response = await _http.PostAsJsonAsync("/api/empleados", empleado);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Error al crear el empleado");
            return View(empleado);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var empleado = await _http.GetFromJsonAsync<Empleado>($"/api/empleados/{id}");
            return View(empleado);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Empleado empleado)
        {
            var response = await _http.PutAsJsonAsync($"/api/empleados/{empleado.Id}", empleado);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Error al editar el empleado");
            return View(empleado);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _http.DeleteAsync($"/api/empleados/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
