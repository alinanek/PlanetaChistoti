namespace PlanetaChistoti.Services
{
    public static class OrderService
    {
        public static bool AreRequiredFieldsFilled(string partner, string employee, string date)
        {
            return !string.IsNullOrEmpty(partner) &&
                   !string.IsNullOrEmpty(employee) &&
                   !string.IsNullOrEmpty(date);
        }
    }
}
