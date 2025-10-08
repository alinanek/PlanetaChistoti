using System;

namespace PlanetaChistoti
{
    public static class MaterialCalculator
    {
        public static int CalculateRequiredMaterial(
            int serviceTypeId,
            int materialTypeId,
            int serviceCount,
            double param1,
            double param2,
            double serviceCoef,
            double wastePercent)
        {
            if (serviceTypeId <= 0 || materialTypeId <= 0 ||
                serviceCount <= 0 || param1 <= 0 || param2 <= 0 ||
                serviceCoef <= 0 || wastePercent < 0)
            {
                return -1; 
            }

            try
            {
                double materialPerService = param1 * param2 * serviceCoef;
                double total = materialPerService * serviceCount;
                total += total * wastePercent;
                return (int)Math.Ceiling(total);
            }
            catch
            {
                return -1;
            }
        }
    }
}
