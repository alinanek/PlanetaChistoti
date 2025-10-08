using PlanetaChistoti.Services;
using System;
using System.Windows.Forms;

namespace PlanetaChistoti
{
public partial class ordersCreate : Form
    {
        public ordersCreate()
        {
            InitializeComponent();
        }

        private void заказыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            if (!OrderService.AreRequiredFieldsFilled(общая_стоимостьTextBox.Text, предоплатаTextBox.Text, скидкаTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            try
            {
                this.Validate();
                this.заказыBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.planetaDatabaseDataSet1);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении заказа: " + ex.Message);
            }
        }

        private void ordersCreate_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this.planetaDatabaseDataSet1.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Партнеры". При необходимости она может быть перемещена или удалена.
            this.партнерыTableAdapter.Fill(this.planetaDatabaseDataSet1.Партнеры);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Детали_заказа". При необходимости она может быть перемещена или удалена.
            this.детали_заказаTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_заказа);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Заказы". При необходимости она может быть перемещена или удалена.
            this.заказыTableAdapter.Fill(this.planetaDatabaseDataSet1.Заказы);
        }
    }
}
