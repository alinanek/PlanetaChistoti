using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlanetaChistoti.Services;

namespace PlanetaChistoti.UnitTests
{
    [TestClass]
    public class ServicesTests
    {
        [TestMethod]
        public void TestRoleTabs_Admin()
        {
            var tabs = RoleService.GetVisibleTabs("Администратор");
            Assert.AreEqual(10, tabs.Count, "Должны отображаться все 10 вкладок для Администратора");
        }

        [TestMethod]
        public void TestOrderFields_Filled()
        {
            bool result = OrderService.AreRequiredFieldsFilled("Partner", "Emp", "2025-10-08");
            Assert.IsTrue(result, "Все обязательные поля заполнены — заказ должен быть добавлен");
        }
        [TestMethod]
        public void TestDelete_WithSelection()
        {
            object selectedItem = new object();
            bool canDelete = DeleteService.CanDelete(selectedItem);
            Assert.IsTrue(canDelete, "Материал должен удаляться, если выбран");
        }

        [TestMethod]
        public void TestLogin_WrongPassword()
        {
            bool loginSuccess = LoginService.ValidateUser("login", "123");
            Assert.IsFalse(loginSuccess, "Должно появляться сообщение о неверном логине или пароле");
        }
        [TestMethod]
        public void TestDelete_NoSelection()
        {
            object selectedItem = null; 
            bool canDelete = DeleteService.CanDelete(selectedItem);
            Assert.IsFalse(canDelete, "Должно появляться сообщение 'Не выбрана запись для удаления'");
        }

        [TestMethod]
        public void TestOrderFields_Empty()
        {
            bool result = OrderService.AreRequiredFieldsFilled("", "Emp", "2025-10-08");
            Assert.IsFalse(result, "Если обязательные поля пустые, заказ не должен добавляться и показывается ошибка");
        }
    }
}
