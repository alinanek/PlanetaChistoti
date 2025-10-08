namespace PlanetaChistoti
{
    partial class ordDetCreate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label iD_ЗаказаLabel;
            System.Windows.Forms.Label iD_УслугиLabel;
            System.Windows.Forms.Label количествоLabel;
            System.Windows.Forms.Label цена_за_единицуLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ordDetCreate));
            this.planetaDatabaseDataSet1 = new PlanetaChistoti.PlanetaDatabaseDataSet1();
            this.детали_заказаBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.детали_заказаTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.Детали_заказаTableAdapter();
            this.tableAdapterManager = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager();
            this.детали_заказаBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.детали_заказаBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.iD_ЗаказаComboBox = new System.Windows.Forms.ComboBox();
            this.заказыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iD_УслугиComboBox = new System.Windows.Forms.ComboBox();
            this.услугиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.количествоNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.цена_за_единицуTextBox = new System.Windows.Forms.TextBox();
            this.заказыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.ЗаказыTableAdapter();
            this.услугиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.УслугиTableAdapter();
            iD_ЗаказаLabel = new System.Windows.Forms.Label();
            iD_УслугиLabel = new System.Windows.Forms.Label();
            количествоLabel = new System.Windows.Forms.Label();
            цена_за_единицуLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_заказаBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_заказаBindingNavigator)).BeginInit();
            this.детали_заказаBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.услугиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.количествоNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_ЗаказаLabel
            // 
            iD_ЗаказаLabel.AutoSize = true;
            iD_ЗаказаLabel.Location = new System.Drawing.Point(12, 39);
            iD_ЗаказаLabel.Name = "iD_ЗаказаLabel";
            iD_ЗаказаLabel.Size = new System.Drawing.Size(61, 13);
            iD_ЗаказаLabel.TabIndex = 1;
            iD_ЗаказаLabel.Text = "ID Заказа:";
            // 
            // iD_УслугиLabel
            // 
            iD_УслугиLabel.AutoSize = true;
            iD_УслугиLabel.Location = new System.Drawing.Point(12, 66);
            iD_УслугиLabel.Name = "iD_УслугиLabel";
            iD_УслугиLabel.Size = new System.Drawing.Size(60, 13);
            iD_УслугиLabel.TabIndex = 3;
            iD_УслугиLabel.Text = "ID Услуги:";
            // 
            // количествоLabel
            // 
            количествоLabel.AutoSize = true;
            количествоLabel.Location = new System.Drawing.Point(12, 90);
            количествоLabel.Name = "количествоLabel";
            количествоLabel.Size = new System.Drawing.Size(69, 13);
            количествоLabel.TabIndex = 5;
            количествоLabel.Text = "Количество:";
            // 
            // цена_за_единицуLabel
            // 
            цена_за_единицуLabel.AutoSize = true;
            цена_за_единицуLabel.Location = new System.Drawing.Point(12, 119);
            цена_за_единицуLabel.Name = "цена_за_единицуLabel";
            цена_за_единицуLabel.Size = new System.Drawing.Size(95, 13);
            цена_за_единицуLabel.TabIndex = 7;
            цена_за_единицуLabel.Text = "Цена за единицу:";
            // 
            // planetaDatabaseDataSet1
            // 
            this.planetaDatabaseDataSet1.DataSetName = "PlanetaDatabaseDataSet1";
            this.planetaDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // детали_заказаBindingSource
            // 
            this.детали_заказаBindingSource.DataMember = "Детали_заказа";
            this.детали_заказаBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // детали_заказаTableAdapter
            // 
            this.детали_заказаTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Детали_заказаTableAdapter = this.детали_заказаTableAdapter;
            this.tableAdapterManager.Детали_поставкиTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.МатериалыTableAdapter = null;
            this.tableAdapterManager.ПартнерыTableAdapter = null;
            this.tableAdapterManager.ПоставкиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Услуги_МатериалыTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // детали_заказаBindingNavigator
            // 
            this.детали_заказаBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.детали_заказаBindingNavigator.BindingSource = this.детали_заказаBindingSource;
            this.детали_заказаBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.детали_заказаBindingNavigator.DeleteItem = null;
            this.детали_заказаBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.детали_заказаBindingNavigatorSaveItem});
            this.детали_заказаBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.детали_заказаBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.детали_заказаBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.детали_заказаBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.детали_заказаBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.детали_заказаBindingNavigator.Name = "детали_заказаBindingNavigator";
            this.детали_заказаBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.детали_заказаBindingNavigator.Size = new System.Drawing.Size(279, 25);
            this.детали_заказаBindingNavigator.TabIndex = 0;
            this.детали_заказаBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // детали_заказаBindingNavigatorSaveItem
            // 
            this.детали_заказаBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.детали_заказаBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("детали_заказаBindingNavigatorSaveItem.Image")));
            this.детали_заказаBindingNavigatorSaveItem.Name = "детали_заказаBindingNavigatorSaveItem";
            this.детали_заказаBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.детали_заказаBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.детали_заказаBindingNavigatorSaveItem.Click += new System.EventHandler(this.детали_заказаBindingNavigatorSaveItem_Click);
            // 
            // iD_ЗаказаComboBox
            // 
            this.iD_ЗаказаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.детали_заказаBindingSource, "ID_Заказа", true));
            this.iD_ЗаказаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "ID_Заказа", true));
            this.iD_ЗаказаComboBox.DataSource = this.заказыBindingSource;
            this.iD_ЗаказаComboBox.DisplayMember = "ID_Заказа";
            this.iD_ЗаказаComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_ЗаказаComboBox.FormattingEnabled = true;
            this.iD_ЗаказаComboBox.Location = new System.Drawing.Point(113, 36);
            this.iD_ЗаказаComboBox.Name = "iD_ЗаказаComboBox";
            this.iD_ЗаказаComboBox.Size = new System.Drawing.Size(121, 21);
            this.iD_ЗаказаComboBox.TabIndex = 2;
            this.iD_ЗаказаComboBox.ValueMember = "ID_Заказа";
            // 
            // заказыBindingSource
            // 
            this.заказыBindingSource.DataMember = "Заказы";
            this.заказыBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // iD_УслугиComboBox
            // 
            this.iD_УслугиComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.услугиBindingSource, "Наименование", true));
            this.iD_УслугиComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.детали_заказаBindingSource, "ID_Услуги", true));
            this.iD_УслугиComboBox.DataSource = this.услугиBindingSource;
            this.iD_УслугиComboBox.DisplayMember = "Наименование";
            this.iD_УслугиComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_УслугиComboBox.FormattingEnabled = true;
            this.iD_УслугиComboBox.Location = new System.Drawing.Point(113, 63);
            this.iD_УслугиComboBox.Name = "iD_УслугиComboBox";
            this.iD_УслугиComboBox.Size = new System.Drawing.Size(121, 21);
            this.iD_УслугиComboBox.TabIndex = 4;
            this.iD_УслугиComboBox.ValueMember = "ID_Услуги";
            // 
            // услугиBindingSource
            // 
            this.услугиBindingSource.DataMember = "Услуги";
            this.услугиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // количествоNumericUpDown
            // 
            this.количествоNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.детали_заказаBindingSource, "Количество", true));
            this.количествоNumericUpDown.Location = new System.Drawing.Point(113, 90);
            this.количествоNumericUpDown.Name = "количествоNumericUpDown";
            this.количествоNumericUpDown.Size = new System.Drawing.Size(121, 20);
            this.количествоNumericUpDown.TabIndex = 6;
            // 
            // цена_за_единицуTextBox
            // 
            this.цена_за_единицуTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.детали_заказаBindingSource, "Цена_за_единицу", true));
            this.цена_за_единицуTextBox.Location = new System.Drawing.Point(113, 116);
            this.цена_за_единицуTextBox.Name = "цена_за_единицуTextBox";
            this.цена_за_единицуTextBox.Size = new System.Drawing.Size(121, 20);
            this.цена_за_единицуTextBox.TabIndex = 8;
            // 
            // заказыTableAdapter
            // 
            this.заказыTableAdapter.ClearBeforeFill = true;
            // 
            // услугиTableAdapter
            // 
            this.услугиTableAdapter.ClearBeforeFill = true;
            // 
            // ordDetCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(279, 157);
            this.Controls.Add(iD_ЗаказаLabel);
            this.Controls.Add(this.iD_ЗаказаComboBox);
            this.Controls.Add(iD_УслугиLabel);
            this.Controls.Add(this.iD_УслугиComboBox);
            this.Controls.Add(количествоLabel);
            this.Controls.Add(this.количествоNumericUpDown);
            this.Controls.Add(цена_за_единицуLabel);
            this.Controls.Add(this.цена_за_единицуTextBox);
            this.Controls.Add(this.детали_заказаBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ordDetCreate";
            this.Text = "Добавить деталь заказа";
            this.Load += new System.EventHandler(this.ordDetCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_заказаBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_заказаBindingNavigator)).EndInit();
            this.детали_заказаBindingNavigator.ResumeLayout(false);
            this.детали_заказаBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.услугиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.количествоNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PlanetaDatabaseDataSet1 planetaDatabaseDataSet1;
        private System.Windows.Forms.BindingSource детали_заказаBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.Детали_заказаTableAdapter детали_заказаTableAdapter;
        private PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator детали_заказаBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton детали_заказаBindingNavigatorSaveItem;
        private System.Windows.Forms.ComboBox iD_ЗаказаComboBox;
        private System.Windows.Forms.ComboBox iD_УслугиComboBox;
        private System.Windows.Forms.NumericUpDown количествоNumericUpDown;
        private System.Windows.Forms.TextBox цена_за_единицуTextBox;
        private System.Windows.Forms.BindingSource заказыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.ЗаказыTableAdapter заказыTableAdapter;
        private System.Windows.Forms.BindingSource услугиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.УслугиTableAdapter услугиTableAdapter;
    }
}