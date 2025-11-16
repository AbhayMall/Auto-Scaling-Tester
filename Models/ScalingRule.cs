using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_Scaling_Policy_Tester.Models
{
    public class ScalingRule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "CPU Threshold is required")]
        [Display(Name = "CPU Threshold (%)")]
        [Range(1, 100, ErrorMessage = "CPU Threshold must be between 1% and 100%")]
        public int CpuThreshold { get; set; } = 80;  

        [Required(ErrorMessage = "Minimum Instances is required")]
        [Display(Name = "Minimum Instances")]
        [Range(1, 100, ErrorMessage = "Minimum instances must be at least 1")]
        public int MinInstances { get; set; } = 2;   

        [Required(ErrorMessage = "Maximum Instances is required")]
        [Display(Name = "Maximum Instances")]
        [Range(1, 100, ErrorMessage = "Maximum instances must be at least 1")]
        public int MaxInstances { get; set; } = 5;    

        [Required(ErrorMessage = "Test Type is required")]
        [Display(Name = "Test Type")]
        public string TestType { get; set; } = "Spike"; 

        [Required(ErrorMessage = "Scale Out Cooldown is required")]
        [Display(Name = "Scale Out Cooldown (minutes)")]
        [Range(1, 60, ErrorMessage = "Scale out cooldown must be between 1 and 60 minutes")]
        public int ScaleOutCooldown { get; set; } = 5; 

        [Required(ErrorMessage = "Scale In Cooldown is required")]
        [Display(Name = "Scale In Cooldown (minutes)")]
        [Range(1, 60, ErrorMessage = "Scale in cooldown must be between 1 and 60 minutes")]
        public int ScaleInCooldown { get; set; } = 10;  

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<LoadTestResult> LoadTestResults { get; set; } = new List<LoadTestResult>();

        public bool Validate(out List<string> errors)
        {
            errors = new List<string>();

            if (MinInstances > MaxInstances)
            {
                errors.Add("Minimum instances cannot be greater than maximum instances");
            }

            if (CpuThreshold <= 0 || CpuThreshold > 100)
            {
                errors.Add("CPU threshold must be between 1% and 100%");
            }

            if (!new[] { "Spike", "Gradual", "Fluctuating" }.Contains(TestType))
            {
                errors.Add("Invalid test type specified");
            }

            return !errors.Any();
        }
    }
}