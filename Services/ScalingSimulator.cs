using Auto_Scaling_Policy_Tester.Models;
using System;
using System.Collections.Generic;

namespace Auto_Scaling_Policy_Tester.Services
{
    public class ScalingSimulator
    {
        private readonly Random _random = new Random();

        public List<LoadTestResult> RunTest(ScalingRule rule)
        {
            var results = new List<LoadTestResult>();
            int currentInstances = rule.MinInstances;
            DateTime lastScaleOut = DateTime.MinValue;
            DateTime lastScaleIn = DateTime.MinValue;

            List<int> cpuData = GenerateCpuData(rule.TestType);

            for (int i = 0; i < cpuData.Count; i++)
            {
                int cpuUsage = cpuData[i];
                string action = "No Action";
                bool scaled = false;

                if (cpuUsage > rule.CpuThreshold &&
                    currentInstances < rule.MaxInstances &&
                    (DateTime.Now - lastScaleOut).TotalMinutes >= rule.ScaleOutCooldown)
                {
                    currentInstances++;
                    action = $"Scale Out ✅ (Now: {currentInstances})";
                    lastScaleOut = DateTime.Now;
                    scaled = true;
                }
                else if (cpuUsage < rule.CpuThreshold / 2 &&
                         currentInstances > rule.MinInstances &&
                         (DateTime.Now - lastScaleIn).TotalMinutes >= rule.ScaleInCooldown)
                {
                    currentInstances--;
                    action = $"Scale In ✅ (Now: {currentInstances})";
                    lastScaleIn = DateTime.Now;
                    scaled = true;
                }

                if (scaled)
                {
                    AddTransitionSteps(results, currentInstances, cpuUsage, 3);
                }

                results.Add(new LoadTestResult
                {
                    Timestamp = DateTime.Now.AddMinutes(i * 2),
                    CpuUsage = cpuUsage,
                    InstancesRunning = currentInstances,
                    ActionTaken = action,
                    ScalingRuleId = rule.Id
                });
            }

            return results;
        }

        private List<int> GenerateCpuData(string testType)
        {
            var data = new List<int>();

            switch (testType.ToLower())
            {
                case "spike":
                    data.AddRange(GenerateRandomValues(45, 55, 5));
                    data.AddRange(GenerateRandomValues(75, 95, 10));
                    data.AddRange(GenerateRandomValues(85, 99, 5));
                    data.AddRange(GenerateRandomValues(30, 50, 5));
                    break;

                case "gradual":
                    for (int i = 0; i < 25; i++)
                    {
                        data.Add(40 + (i * 2) + _random.Next(-5, 5));
                    }
                    break;

                case "fluctuating":
                default:
                    for (int i = 0; i < 25; i++)
                    {
                        data.Add(_random.Next(30, 90));
                    }
                    break;
            }

            return data;
        }

        private IEnumerable<int> GenerateRandomValues(int min, int max, int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return _random.Next(min, max + 1);
            }
        }

        private void AddTransitionSteps(List<LoadTestResult> results, int instances, int cpuUsage, int steps)
        {
            for (int i = 1; i <= steps; i++)
            {
                results.Add(new LoadTestResult
                {
                    Timestamp = DateTime.Now.AddSeconds(i * 10),
                    CpuUsage = cpuUsage,
                    InstancesRunning = instances,
                    ActionTaken = "Scaling in progress...",
                    ScalingRuleId = results[0].ScalingRuleId
                });
            }
        }
    }
}