using System;
using System.Windows.Forms;

namespace PlanetaChistoti
{
    public partial class matCreate : Form
    {
        public matCreate()
        {
            InitializeComponent();
        }

        private void материалыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.материалыBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.planetaDatabaseDataSet1);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении заказа: " + ex.Message);
            }
        }

        private void matCreate_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Материалы);

        }
    }
}
