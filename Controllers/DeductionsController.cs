using backend.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeductionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DeductionsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/deductions
        [HttpPost]
        public IActionResult CreateDeduction([FromBody] DeductionRule rule)
        {
            if (rule == null)
                return BadRequest("Gider tanımı boş olamaz.");

            // Gerçek uygulanacak tutarı hesapla
            if (rule.Type == "percentage" && rule.TargetAmount.HasValue)
            {
                rule.AppliedAmount = rule.Value * rule.TargetAmount.Value / 100;
            }
            else
            {
                rule.AppliedAmount = rule.Value;
            }

            _context.DeductionRules.Add(rule);
            _context.SaveChanges();

            return Ok(rule);
        }


        // GET: api/deductions
        [HttpGet]
        public IActionResult GetAll()
        {
            var rules = _context.DeductionRules
                .Where(r => r.IsActive)
                .OrderByDescending(r => r.StartDate)
                .ToList();

            return Ok(rules);
        }

        // DELETE: api/deductions/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var rule = _context.DeductionRules.Find(id);
            if (rule == null)
                return NotFound();

            rule.IsActive = false;
            _context.SaveChanges();

            return NoContent();
        }

        // PUT: api/deductions/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] DeductionRule updated)
        {
            var existing = _context.DeductionRules.Find(id);
            if (existing == null)
                return NotFound();

            // Alanları güncelle
            existing.Name = updated.Name;
            existing.StartDate = updated.StartDate;
            existing.EndDate = updated.EndDate;
            existing.Frequency = updated.Frequency;
            existing.Type = updated.Type;
            existing.Value = updated.Value;
            existing.TargetAmount = updated.TargetAmount;
            existing.IsActive = updated.IsActive;

            _context.SaveChanges();
            return Ok(existing);
        }

    }
}
