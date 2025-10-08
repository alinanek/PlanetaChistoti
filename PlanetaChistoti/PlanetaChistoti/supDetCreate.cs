using System;
using System.Windows.Forms;

namespace PlanetaChistoti
{
    public partial class supDetCreate : Form
    {
        public supDetCreate()
        {
            InitializeComponent();
        }

        private void детали_поставкиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.детали_поставкиBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.planetaDatabaseDataSet1);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }

        private void supDetCreate_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Материалы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Поставки". При необходимости она может быть перемещена или удалена.
            this.поставкиTableAdapter.Fill(this.planetaDatabaseDataSet1.Поставки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Детали_поставки". При необходимости она может быть перемещена или удалена.
            this.детали_поставкиTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_поставки);

        }
    }
}
