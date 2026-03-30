using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SociosDev.API.Models;
using System.Globalization;
using System.Text;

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
        public async Task<IActionResult> Ask(string question, string? category)
        {
            try
            {
                await Task.Delay(800);

                if (string.IsNullOrWhiteSpace(question))
                {
                    return Ok(new
                    {
                        answer = "¡Hola! Soy el asistente virtual del CAI Dolores. ¿En qué puedo ayudarte hoy?"
                    });
                }

                var allFaqs = await _context.FrequentlyQuestions.ToListAsync();

                if (!allFaqs.Any())
                {
                    return Ok(new
                    {
                        answer = "Todavía no hay preguntas frecuentes cargadas en el sistema."
                    });
                }

                string normalizedQuery = NormalizeText(question);
                string normalizedCategory = NormalizeText(category ?? string.Empty);

                var faqsToSearch = allFaqs.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(normalizedCategory))
                {
                    faqsToSearch = faqsToSearch.Where(f =>
                        NormalizeText(f.Category ?? string.Empty) == normalizedCategory);
                }

                var faqList = faqsToSearch.ToList();

                if (!faqList.Any())
                {
                    return Ok(new
                    {
                        answer = "No encontré preguntas frecuentes dentro de esa categoría."
                    });
                }

                var bestMatch = faqList
                    .Select(faq => new
                    {
                        Faq = faq,
                        Score = CalculateScore(normalizedQuery, faq)
                    })
                    .OrderByDescending(x => x.Score)
                    .FirstOrDefault();

                if (bestMatch != null && bestMatch.Score >= 4)
                {
                    return Ok(new
                    {
                        answer = bestMatch.Faq.Answer
                    });
                }

                return Ok(new
                {
                    answer = "Lo siento, todavía no tengo información específica sobre eso. Podés consultar en la secretaría del club de lunes a viernes de 16 a 20 hs."
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error Log]: {ex.Message}");

                return StatusCode(500, new
                {
                    answer = "En este momento no puedo procesar tu consulta. Por favor, intentá de nuevo en unos minutos."
                });
            }
        }

        private static int CalculateScore(string normalizedQuery, FrequentlyQuestion faq)
        {
            int score = 0;

            string normalizedQuestion = NormalizeText(faq.Question ?? string.Empty);
            string normalizedAnswer = NormalizeText(faq.Answer ?? string.Empty);
            string normalizedCategory = NormalizeText(faq.Category ?? string.Empty);

            var keywords = SplitKeywords(faq.Keywords);

            var queryWords = normalizedQuery
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(w => w.Length > 1)
                .ToList();

            if (!string.IsNullOrWhiteSpace(normalizedQuestion))
            {
                if (normalizedQuestion == normalizedQuery)
                    score += 20;

                if (normalizedQuestion.Contains(normalizedQuery))
                    score += 10;

                if (normalizedQuery.Contains(normalizedQuestion))
                    score += 8;
            }

            if (!string.IsNullOrWhiteSpace(normalizedCategory) && normalizedQuery.Contains(normalizedCategory))
            {
                score += 4;
            }

            foreach (var keyword in keywords)
            {
                if (normalizedQuery == keyword)
                {
                    score += 10;
                }
                else if (normalizedQuery.Contains(keyword))
                {
                    score += 6;
                }
                else if (keyword.Contains(normalizedQuery))
                {
                    score += 4;
                }
            }

            foreach (var word in queryWords)
            {
                if (normalizedQuestion.Contains(word))
                    score += 3;

                if (keywords.Any(k => k.Contains(word)))
                    score += 4;

                if (normalizedCategory.Contains(word))
                    score += 2;

                if (normalizedAnswer.Contains(word))
                    score += 1;
            }

            int wordsMatchedInQuestion = queryWords.Count(w => normalizedQuestion.Contains(w));
            if (wordsMatchedInQuestion >= 2)
                score += 4;

            int wordsMatchedInKeywords = queryWords.Count(w => keywords.Any(k => k.Contains(w)));
            if (wordsMatchedInKeywords >= 2)
                score += 5;

            return score;
        }

        private static List<string> SplitKeywords(string? rawKeywords)
        {
            if (string.IsNullOrWhiteSpace(rawKeywords))
                return new List<string>();

            return rawKeywords
                .Split(new[] { '#', ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(NormalizeText)
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Distinct()
                .ToList();
        }

        private static string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.ToLower().Trim();

            text = text.Replace("recivo", "recibo");
            text = text.Replace("recibos", "recibo");
            text = text.Replace("coreo", "correo");
            text = text.Replace("mail", "correo");
            text = text.Replace("email", "correo");
            text = text.Replace("e-mail", "correo");
            text = text.Replace("electonico", "electronico");
            text = text.Replace("electrónico", "electronico");
            text = text.Replace("subscripcion", "suscripcion");

            string normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (char c in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            text = sb.ToString().Normalize(NormalizationForm.FormC);

            var cleaned = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
                    cleaned.Append(c);
                else
                    cleaned.Append(' ');
            }

            return string.Join(" ", cleaned
                .ToString()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        }
    }
}