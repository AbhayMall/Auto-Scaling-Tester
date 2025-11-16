using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Auto_Scaling_Policy_Tester.Models;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Auto_Scaling_Policy_Tester.Services;
using Auto_Scaling_Policy_Tester.Data;
using System;

namespace Auto_Scaling_Policy_Tester.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly ScalingSimulator _scalingSimulator;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context,
            ScalingSimulator scalingSimulator)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _scalingSimulator = scalingSimulator ?? throw new ArgumentNullException(nameof(scalingSimulator));
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateRule()
        {
            var defaultRule = new ScalingRule
            {
                CpuThreshold = 80,
                MinInstances = 2,
                MaxInstances = 5,
                TestType = TestType.Spike.ToString(), 
                ScaleOutCooldown = 5,
                ScaleInCooldown = 10
            };

            return View(defaultRule);
        }

        public async Task<IActionResult> TestResults(int ruleId)
        {
            try
            {
                var scalingRule = await _context.ScalingRules
                    .Include(r => r.LoadTestResults)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.Id == ruleId);

                if (scalingRule == null)
                {
                    _logger.LogWarning("Scaling rule with ID {RuleId} not found", ruleId);
                    return NotFound();
                }

                scalingRule.LoadTestResults = scalingRule.LoadTestResults
                    .OrderBy(r => r.Timestamp)
                    .ToList();

                return View(scalingRule);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving test results for rule ID {RuleId}", ruleId);
                return RedirectToAction(nameof(Error));
            }
        }

        public async Task<IActionResult> PreviousTests()
        {
            try
            {
                var tests = await _context.ScalingRules
                    .Include(r => r.LoadTestResults)
                    .OrderByDescending(r => r.Id)
                    .AsNoTracking()
                    .ToListAsync();

                return View(tests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving test history");
                return RedirectToAction(nameof(Error));
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            _logger.LogError("Error occurred. RequestId: {RequestId}", requestId);
            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}

namespace Auto_Scaling_Policy_Tester.Models
{
    public enum TestType
    {
        Spike,
        Steady,
        Random
    }
}