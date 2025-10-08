namespace PlanetaChistoti.Services
{
    public static class DeleteService
    {
        public static bool CanDelete(object selectedItem)
        {
            return selectedItem != null;
        }
    }
}
