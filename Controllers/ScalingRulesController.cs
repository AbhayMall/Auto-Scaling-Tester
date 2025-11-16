using Auto_Scaling_Policy_Tester.Data;
using Auto_Scaling_Policy_Tester.Models;
using Auto_Scaling_Policy_Tester.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Auto_Scaling_Policy_Tester.Controllers
{
    public class ScalingRulesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ScalingSimulator _simulator;

        public ScalingRulesController(ApplicationDbContext context, ScalingSimulator simulator)
        {
            _context = context;
            _simulator = simulator;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ScalingRule());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ScalingRule rule)
        {
            if (!ModelState.IsValid)
            {
                return View(rule);
            }

            try
            {
                rule.CreatedAt = DateTime.UtcNow;
                _context.ScalingRules.Add(rule);
                await _context.SaveChangesAsync();

                var results = _simulator.RunTest(rule);

                foreach (var result in results)
                {
                    result.ScalingRuleId = rule.Id;
                    _context.LoadTestResults.Add(result);
                }
                await _context.SaveChangesAsync();

                return RedirectToAction("Results", new { id = rule.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                return View(rule);
            }
        }

        public async Task<IActionResult> Results(int id)
        {
            var rule = await _context.ScalingRules
                .Include(r => r.LoadTestResults)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rule == null)
            {
                return NotFound();
            }

            return View(rule);
        }
        public async Task<IActionResult> Details(int id)
        {
            var rule = await _context.ScalingRules
                .Include(r => r.LoadTestResults)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rule == null)
            {
                return NotFound();
            }

            return View(rule);
        }

        public async Task<IActionResult> History()
        {
            var rules = await _context.ScalingRules
                .Include(r => r.LoadTestResults)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(rules);
        }
    }
}