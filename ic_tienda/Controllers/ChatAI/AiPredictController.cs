using ic_tienda.Attributes;
using ic_tienda_business.Dtos.Responses.ModelAi;
using ic_tienda_business.IServices.ModelAi;
using Microsoft.AspNetCore.Mvc;

namespace ic_tienda.Controllers.ChatAI
{
    [ApiController]
    [Route("api/prediccion")]
    public class AiPredictController : ControllerBase
    {
        private readonly IPredictQuestion _predictionService;

        public AiPredictController(IPredictQuestion predictionService)
        {
            _predictionService = predictionService;
        }

        [IsLogin]
        [HasRoles("admin")]
        [HttpPost("pregunta")]
        public async Task<IActionResult> ProcessQuestion([FromBody] PredictionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Mensaje))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "El mensaje no puede estar vacío"
                });
            }

            try
            {
                var result = await _predictionService.ProcessQuestionAIAsync(request.Mensaje);

                if (result is PredictQuestionResponse singleResult)
                {
                    return singleResult.Success ? Ok(singleResult) : BadRequest(singleResult);
                }
                else if (result is CombinedPredictionResponse combinedResult)
                {
                    return combinedResult.Success ? Ok(combinedResult) : BadRequest(combinedResult);

                }

                return BadRequest(new
                {
                    success = false,
                    message = "Tipo de respuesta no válido"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Error interno del servidor: {ex.Message}"
                });
            }


            //var result = await _predictionService.ProcessQuestionAsync(request.Mensaje);
            //return result.Success ? Ok(result) : BadRequest(result);
        }

    }
}