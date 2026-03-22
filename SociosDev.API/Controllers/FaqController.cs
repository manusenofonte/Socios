using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SociosDev.API.Models;

namespace SociosDev.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FaqController : ControllerBase
    {
        private readonly DbA44a50SociosdevContext _context;

        public FaqController(DbA44a50SociosdevContext context)
        {
            _context = context;
        }

        [HttpGet("ask")]
        public async Task<IActionResult> Ask(string question)
        {
            try
            {
                // Delay artificial para mejorar la experiencia de usuario (UX) 
                // permitiendo que el spinner de "Escribiendo..." sea visible.
                await Task.Delay(1000);

                if (string.IsNullOrWhiteSpace(question))
                {
                    return Ok(new { answer = "¡Hola! Soy el asistente virtual del CAI Dolores. ¿En qué puedo ayudarte hoy?" });
                }

                // Normalizamos la consulta del usuario
                string query = question.ToLower().Trim();

                // Obtenemos las FAQs de la base de datos
                var allFaqs = await _context.FrequentlyQuestions.ToListAsync();

                // Lógica de búsqueda inteligente:
                // 1. Busca si la pregunta del usuario contiene palabras clave (Keywords).
                // 2. Busca coincidencia parcial en el texto de la pregunta.
                var faq = allFaqs.FirstOrDefault(f =>
                    (f.Keywords != null && f.Keywords.Split(',').Any(k => query.Contains(k.Trim().ToLower()))) ||
                    f.Question.ToLower().Contains(query) ||
                    query.Contains(f.Question.ToLower())
                );

                if (faq != null)
                {
                    // Opcional: Aquí podrías incrementar un contador de "Frequently" si lo deseas.
                    return Ok(new { answer = faq.Answer });
                }

                // Respuesta por defecto cuando no hay coincidencias
                return Ok(new
                {
                    answer = "Lo siento, todavía no tengo información específica sobre eso. Podés consultar en la secretaría del club de lunes a viernes de 16 a 20 hs."
                });
            }
            catch (Exception ex)
            {
                // Log interno del error para el desarrollador
                Console.WriteLine($"[Error Log]: {ex.Message}");

                return StatusCode(500, new
                {
                    answer = "En este momento no puedo procesar tu consulta. Por favor, intentá de nuevo en unos minutos."
                });
            }
        }
    }
}