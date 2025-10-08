using System.Collections.Generic;

namespace PlanetaChistoti.Services
{
    public static class RoleService
    {
        public static List<string> GetVisibleTabs(string userRole)
        {
            var tabs = new List<string>();
            switch (userRole)
            {
                case "Администратор":
                    tabs.AddRange(new[]
                    {
                        "orders", "orders_det", "supply", "supply_det",
                        "suppliers", "materials", "services", "matAndServ",
                        "partners", "staff"
                    });
                    break;

                case "Менеджер":
                    tabs.AddRange(new[] { "partners", "suppliers", "supply", "supply_det" });
                    break;

                case "Партнер":
                    tabs.AddRange(new[] { "orders", "orders_det", "services", "matAndServ" });
                    break;

                case "Поставщик":
                    tabs.AddRange(new[] { "supply", "supply_det", "materials", "suppliers" });
                    break;
            }

            return tabs;
        }
    }
}
