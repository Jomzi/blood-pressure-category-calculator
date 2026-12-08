using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace BPCalculator
{
    // BP categories
    public enum BPCategory
    {
        [Display(Name="Low Blood Pressure")] Low,
        [Display(Name="Ideal Blood Pressure")]  Ideal,
        [Display(Name="Pre-High Blood Pressure")] PreHigh,
        [Display(Name ="High Blood Pressure")]  High
    };

    public class BloodPressure
    {
        public const int SystolicMin = 70;
        public const int SystolicMax = 190;
        public const int DiastolicMin = 40;
        public const int DiastolicMax = 100;

        [Range(SystolicMin, SystolicMax, ErrorMessage = "Invalid Systolic Value")]
        public int Systolic { get; set; }                       // mmHG

        [Range(DiastolicMin, DiastolicMax, ErrorMessage = "Invalid Diastolic Value")]
        public int Diastolic { get; set; }                      // mmHG

        // calculate BP category
        public BPCategory Category
        {
            get
            {
                // Check the highest category first
                if (Systolic >= 140 || Diastolic >= 90)         //Fixes bug causing all readings to return low blood pressure
                {
                    return BPCategory.High;
                }

                if (Systolic >= 120 || Diastolic >= 80)
                {
                    return BPCategory.PreHigh;
                }

                if (Diastolic >= 60)
                {
                    return BPCategory.Ideal;
                }

                return BPCategory.Low;  
            }
        }
        // *New feature-Explains why the reading receives it's category
        public string CategoryExplanation
        {
            get
            {
                if (Category == BPCategory.High)
                    return Systolic >= 140 && Diastolic >= 90
                        ? "Both readings meet the High category threshold."
                        : Systolic >= 140
                            ? "Your systolic reading meets the High category threshold."
                            : "Your diastolic reading meets the High category threshold.";

                if (Category == BPCategory.PreHigh)
                    return Systolic >= 120
                        ? "Your systolic reading meets the Pre-High category threshold."
                        : "Your diastolic reading meets the Pre-High category threshold.";

                if (Category == BPCategory.Ideal)
                    return "Your reading falls within the Ideal category range.";

                return "Your reading falls within the Low category range.";
            }
        }
    }
}
   
