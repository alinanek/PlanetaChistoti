using System;
using System.Windows.Forms;

namespace PlanetaChistoti
{
    public partial class ordDetCreate : Form
    {
        public ordDetCreate()
        {
            InitializeComponent();
        }

        private void детали_заказаBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.детали_заказаBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.planetaDatabaseDataSet1);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении:" + ex.Message);
            }

        }

        private void ordDetCreate_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Услуги". При необходимости она может быть перемещена или удалена.
            this.услугиTableAdapter.Fill(this.planetaDatabaseDataSet1.Услуги);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Заказы". При необходимости она может быть перемещена или удалена.
            this.заказыTableAdapter.Fill(this.planetaDatabaseDataSet1.Заказы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Детали_заказа". При необходимости она может быть перемещена или удалена.
            this.детали_заказаTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_заказа);
        }
    }
}
