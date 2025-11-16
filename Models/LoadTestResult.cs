using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_Scaling_Policy_Tester.Models
{
    public class LoadTestResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Timestamp")]
        public DateTime Timestamp { get; set; }

        [Required]
        [Display(Name = "CPU Usage (%)")]
        [Range(0, 100)]
        public int CpuUsage { get; set; }

        [Required]
        [Display(Name = "Instances Running")]
        [Range(1, 100)]
        public int InstancesRunning { get; set; }

        [Display(Name = "Action Taken")]
        public string ActionTaken { get; set; }

        [Required]
        public int ScalingRuleId { get; set; }

        [ForeignKey("ScalingRuleId")]
        public virtual ScalingRule ScalingRule { get; set; }

        [NotMapped]
        public string FormattedTimestamp => Timestamp.ToString("HH:mm:ss");
    }
}