using System;
using System.Windows.Forms;

namespace PlanetaChistoti
{
    public partial class matSerCreate : Form
    {
        public matSerCreate()
        {
            InitializeComponent();
        }

        private void услуги_МатериалыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.услуги_МатериалыBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.planetaDatabaseDataSet1);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении заказа: " + ex.Message);
            }
        }

        private void matSerCreate_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Материалы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Услуги". При необходимости она может быть перемещена или удалена.
            this.услугиTableAdapter.Fill(this.planetaDatabaseDataSet1.Услуги);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Услуги_Материалы". При необходимости она может быть перемещена или удалена.
            this.услуги_МатериалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Услуги_Материалы);

        }

        private void btnCalculate_Click_Click(object sender, EventArgs e)
        {
            int serviceId = (int)iD_УслугиComboBox.SelectedValue;
            int materialId = (int)iD_МатериалаComboBox.SelectedValue;
            int serviceCount = (int)nudServiceCount.Value; // NumericUpDown для количества услуг
            double param1 = (double)nudParam1.Value;
            double param2 = (double)nudParam2.Value;
            double serviceCoef = (double)nudServiceCoef.Value;
            double wastePercent = (double)nudWastePercent.Value / 100.0; // если ввод в процентах

            int required = MaterialCalculator.CalculateRequiredMaterial(
                serviceId, materialId, serviceCount,
                param1, param2, serviceCoef, wastePercent
            );

            if (required < 0)
                MessageBox.Show("Некорректные параметры для расчёта.");
            else
                txtRequiredMaterial.Text = required.ToString(); // TextBox для вывода
        }
    }
}
