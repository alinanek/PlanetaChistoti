using PlanetaChistoti.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PlanetaChistoti
{
    public partial class MainForm : Form
    {
        private string userRole;
        public MainForm(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Партнеры". При необходимости она может быть перемещена или удалена.
            this.партнерыTableAdapter.Fill(this.planetaDatabaseDataSet1.Партнеры);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this.planetaDatabaseDataSet1.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Услуги_Материалы". При необходимости она может быть перемещена или удалена.
            this.услуги_МатериалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Услуги_Материалы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Услуги". При необходимости она может быть перемещена или удалена.
            this.услугиTableAdapter.Fill(this.planetaDatabaseDataSet1.Услуги);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Материалы". При необходимости она может быть перемещена или удалена.
            this.материалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Материалы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Поставщики". При необходимости она может быть перемещена или удалена.
            this.поставщикиTableAdapter.Fill(this.planetaDatabaseDataSet1.Поставщики);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Детали_поставки". При необходимости она может быть перемещена или удалена.
            this.детали_поставкиTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_поставки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Поставки". При необходимости она может быть перемещена или удалена.
            this.поставкиTableAdapter.Fill(this.planetaDatabaseDataSet1.Поставки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Заказы". При необходимости она может быть перемещена или удалена.
            this.заказыTableAdapter.Fill(this.planetaDatabaseDataSet1.Заказы);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "planetaDatabaseDataSet1.Детали_заказа". При необходимости она может быть перемещена или удалена.
            this.детали_заказаTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_заказа);
            ApplyRolePermissions();
        }
        private void ApplyRolePermissions()
        {
            foreach (TabPage tab in tabControl1.TabPages.Cast<TabPage>().ToList())
                tab.Parent = null;

            var tabsToShow = RoleService.GetVisibleTabs(userRole);
            ShowTabsByNames(tabControl1, tabsToShow);
        }

        private void ShowTabsByNames(TabControl control, List<string> tabNames)
        {
            foreach (var tabName in tabNames)
            {
                var tab = this.Controls.Find(tabName, true).FirstOrDefault() as TabPage;
                if (tab != null)
                    tab.Parent = control;
            }
        }

        private void addOrg_Click(object sender, EventArgs e)
        {
            ordersCreate form = new ordersCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.заказыTableAdapter.Update(this.planetaDatabaseDataSet1.Заказы);
                this.заказыTableAdapter.Fill(this.planetaDatabaseDataSet1.Заказы);
            }
        }

        private void addOrdDet_Click(object sender, EventArgs e)
        {
            ordDetCreate form = new ordDetCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.детали_заказаTableAdapter.Update(this.planetaDatabaseDataSet1.Детали_заказа);
                this.детали_заказаTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_заказа);
            }
        }

        private void addSup_Click(object sender, EventArgs e)
        {
            supCreate form = new supCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.поставкиTableAdapter.Update(this.planetaDatabaseDataSet1.Поставки);
                this.поставкиTableAdapter.Fill(this.planetaDatabaseDataSet1.Поставки);
            }    

        }

        private void addSupDet_Click(object sender, EventArgs e)
        {
            supDetCreate form = new supDetCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.детали_поставкиTableAdapter.Update(this.planetaDatabaseDataSet1.Детали_поставки);
                this.детали_поставкиTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_поставки);
            }
        }

        private void addSupliers_Click(object sender, EventArgs e)
        {
            SupliersCreate form = new SupliersCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.поставщикиTableAdapter.Update(this.planetaDatabaseDataSet1.Поставщики);
                this.поставщикиTableAdapter.Fill(this.planetaDatabaseDataSet1.Поставщики);
            }
        }

        private void addMat_Click(object sender, EventArgs e)
        {
            matCreate form = new matCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.материалыTableAdapter.Update(this.planetaDatabaseDataSet1.Материалы);
                this.материалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Материалы);
            }
        }

        private void addSer_Click(object sender, EventArgs e)
        {
            serCreate form = new serCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.услугиTableAdapter.Update(this.planetaDatabaseDataSet1.Услуги);
                this.услугиTableAdapter.Fill(this.planetaDatabaseDataSet1.Услуги);
            }
        }

        private void addMatSer_Click(object sender, EventArgs e)
        {
            matSerCreate form = new matSerCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.услуги_МатериалыTableAdapter.Update(this.planetaDatabaseDataSet1.Услуги_Материалы);
                this.услуги_МатериалыTableAdapter.Fill(this.planetaDatabaseDataSet1.Услуги_Материалы);
            }
        }

        private void addPart_Click(object sender, EventArgs e)
        {
            partCreate form = new partCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.партнерыTableAdapter.Update(this.planetaDatabaseDataSet1.Партнеры);
                this.партнерыTableAdapter.Fill(this.planetaDatabaseDataSet1.Партнеры);
            }
        }

        private void addStaff_Click(object sender, EventArgs e)
        {
            staffCreate form = new staffCreate();
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.сотрудникиTableAdapter.Update(this.planetaDatabaseDataSet1.Сотрудники);
                this.сотрудникиTableAdapter.Fill(this.planetaDatabaseDataSet1.Сотрудники);
            }
        }

        private void delOrg_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow != null) 
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбранный заказ?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        заказыBindingSource.RemoveCurrent();
                        this.заказыTableAdapter.Update(this.planetaDatabaseDataSet1.Заказы);
                        this.заказыTableAdapter.Fill(this.planetaDatabaseDataSet1.Заказы);
                        this.детали_заказаTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_заказа);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Не выбрана запись для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void delOrdDet_Click(object sender, EventArgs e)
        {
            if (dgvOrdersDet.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбранную деталь?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        детали_заказаBindingSource.RemoveCurrent();
                        this.детали_заказаTableAdapter.Update(this.planetaDatabaseDataSet1.Детали_заказа);
                        this.детали_заказаTableAdapter.Fill(this.planetaDatabaseDataSet1.Детали_заказа);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Не выбрана запись для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void delSup_Click(object sender, EventArgs e)
        {
            if (dgvSupply.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбраную поставку?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        поставкиBindingSource.RemoveCurrent();
                        поставкиTableAdapter.Update(planetaDatabaseDataSet1.Поставки);
                        поставкиTableAdapter.Fill(planetaDatabaseDataSet1.Поставки);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
            else MessageBox.Show("Не выбрана запись для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void delSupDet_Click(object sender, EventArgs e)
        {
            if (dgvSupplyDet.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбранные детали поставки?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        детали_поставкиBindingSource.RemoveCurrent();
                        детали_поставкиTableAdapter.Update(planetaDatabaseDataSet1.Детали_поставки);
                        детали_поставкиTableAdapter.Fill(planetaDatabaseDataSet1.Детали_поставки);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
            else MessageBox.Show("Не выбрана запись для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void delSupliers_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбраного поставщика?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        поставщикиBindingSource.RemoveCurrent();
                        поставщикиTableAdapter.Update(planetaDatabaseDataSet1.Поставщики);
                        поставщикиTableAdapter.Fill(planetaDatabaseDataSet1.Поставщики);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void delMat_Click(object sender, EventArgs e)
        {
            var selectedMaterial = dgvMaterials.CurrentRow?.DataBoundItem;
            if (!DeleteService.CanDelete(selectedMaterial))
            {
                MessageBox.Show("Не выбрана запись для удаления");
                return;
            }

            if (dgvMaterials.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбранный материал?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        материалыBindingSource.RemoveCurrent();
                        материалыTableAdapter.Update(planetaDatabaseDataSet1.Материалы);
                        материалыTableAdapter.Fill(planetaDatabaseDataSet1.Материалы);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void delSer_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбранную услугу?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        услугиBindingSource.RemoveCurrent();
                        услугиTableAdapter.Update(planetaDatabaseDataSet1.Услуги);
                        услугиTableAdapter.Fill(planetaDatabaseDataSet1.Услуги);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void delMatSer_Click(object sender, EventArgs e)
        {
            if (dgvMatSer.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбранную запись?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        услуги_МатериалыBindingSource.RemoveCurrent();
                        услуги_МатериалыTableAdapter.Update(planetaDatabaseDataSet1.Услуги_Материалы);
                        услуги_МатериалыTableAdapter.Fill(planetaDatabaseDataSet1.Услуги_Материалы);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void delPart_Click(object sender, EventArgs e)
        {
            if (dgvPartners.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбранного партнера?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        партнерыBindingSource.RemoveCurrent();
                        партнерыTableAdapter.Update(planetaDatabaseDataSet1.Партнеры);
                        партнерыTableAdapter.Fill(planetaDatabaseDataSet1.Партнеры);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void delStaff_Click(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить выбраного сотрудника?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        сотрудникиBindingSource.RemoveCurrent();
                        сотрудникиTableAdapter.Update(planetaDatabaseDataSet1.Сотрудники);
                        сотрудникиTableAdapter.Fill(planetaDatabaseDataSet1.Сотрудники);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void formHistory_Click_1(object sender, EventArgs e)
        {
            if (dgvPartners.CurrentRow != null)
            {
                int partnerId = Convert.ToInt32(dgvPartners.CurrentRow.Cells["ID_Партнера"].Value);
                PartnerHistoryForm historyForm = new PartnerHistoryForm(partnerId);
                historyForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите партнера для просмотра истории услуг.");
            }
        }
    }
}
