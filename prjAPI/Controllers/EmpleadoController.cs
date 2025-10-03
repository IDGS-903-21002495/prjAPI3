using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prjAPI.Data;
using prjAPI.Models.catEmpleados;
using System.Collections.Generic;

namespace prjAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;

        public EmpleadoController(clsCatEmpleadosData objEmpleadoData)
        {
            _objEmpleadoData = objEmpleadoData;
        }

        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<clsCatEmpleados> Lista = await _objEmpleadoData.ListaEmpleados();
            return StatusCode(StatusCodes.Status200OK, Lista);
        }

        [HttpGet("{idEmpleado}")]
        public async Task<IActionResult> obtener(int idEmpleado)
        {
            clsCatEmpleados objEmpleado = await _objEmpleadoData.ObtenerEmpleado(idEmpleado);
            return StatusCode(StatusCodes.Status200OK, objEmpleado);
        }

        [HttpPost]
        public async Task<IActionResult> crear([FromBody] clsCatEmpleados objEmpleado)
        {
            bool respuesta = await _objEmpleadoData.CrearEmpleado(objEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }

        [HttpPut]
        public async Task<IActionResult> editar([FromBody] clsCatEmpleados objEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EditarEmpleado(objEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }

        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> eliminar(int IdEmpleado)
        {
            bool respuesta = await _objEmpleadoData.EliminarEmpleado(IdEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }
    }
}
