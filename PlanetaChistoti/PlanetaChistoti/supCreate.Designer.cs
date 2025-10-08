namespace PlanetaChistoti
{
    partial class supCreate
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
            System.Windows.Forms.Label iD_СотрудникаLabel;
            System.Windows.Forms.Label iD_ПоставщикаLabel;
            System.Windows.Forms.Label дата_поставкиLabel;
            System.Windows.Forms.Label общая_стоимостьLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(supCreate));
            this.planetaDatabaseDataSet1 = new PlanetaChistoti.PlanetaDatabaseDataSet1();
            this.поставкиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.поставкиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.ПоставкиTableAdapter();
            this.tableAdapterManager = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager();
            this.поставкиBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.поставкиBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.iD_СотрудникаComboBox = new System.Windows.Forms.ComboBox();
            this.сотрудникиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iD_ПоставщикаComboBox = new System.Windows.Forms.ComboBox();
            this.поставщикиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.дата_поставкиDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.общая_стоимостьTextBox = new System.Windows.Forms.TextBox();
            this.сотрудникиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.СотрудникиTableAdapter();
            this.поставщикиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.ПоставщикиTableAdapter();
            iD_СотрудникаLabel = new System.Windows.Forms.Label();
            iD_ПоставщикаLabel = new System.Windows.Forms.Label();
            дата_поставкиLabel = new System.Windows.Forms.Label();
            общая_стоимостьLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.поставкиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.поставкиBindingNavigator)).BeginInit();
            this.поставкиBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.сотрудникиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.поставщикиBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_СотрудникаLabel
            // 
            iD_СотрудникаLabel.AutoSize = true;
            iD_СотрудникаLabel.Location = new System.Drawing.Point(12, 36);
            iD_СотрудникаLabel.Name = "iD_СотрудникаLabel";
            iD_СотрудникаLabel.Size = new System.Drawing.Size(83, 13);
            iD_СотрудникаLabel.TabIndex = 1;
            iD_СотрудникаLabel.Text = "ID Сотрудника:";
            // 
            // iD_ПоставщикаLabel
            // 
            iD_ПоставщикаLabel.AutoSize = true;
            iD_ПоставщикаLabel.Location = new System.Drawing.Point(12, 63);
            iD_ПоставщикаLabel.Name = "iD_ПоставщикаLabel";
            iD_ПоставщикаLabel.Size = new System.Drawing.Size(88, 13);
            iD_ПоставщикаLabel.TabIndex = 3;
            iD_ПоставщикаLabel.Text = "ID Поставщика:";
            // 
            // дата_поставкиLabel
            // 
            дата_поставкиLabel.AutoSize = true;
            дата_поставкиLabel.Location = new System.Drawing.Point(12, 91);
            дата_поставкиLabel.Name = "дата_поставкиLabel";
            дата_поставкиLabel.Size = new System.Drawing.Size(86, 13);
            дата_поставкиLabel.TabIndex = 5;
            дата_поставкиLabel.Text = "Дата поставки:";
            // 
            // общая_стоимостьLabel
            // 
            общая_стоимостьLabel.AutoSize = true;
            общая_стоимостьLabel.Location = new System.Drawing.Point(12, 116);
            общая_стоимостьLabel.Name = "общая_стоимостьLabel";
            общая_стоимостьLabel.Size = new System.Drawing.Size(102, 13);
            общая_стоимостьLabel.TabIndex = 7;
            общая_стоимостьLabel.Text = "Общая стоимость:";
            // 
            // planetaDatabaseDataSet1
            // 
            this.planetaDatabaseDataSet1.DataSetName = "PlanetaDatabaseDataSet1";
            this.planetaDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // поставкиBindingSource
            // 
            this.поставкиBindingSource.DataMember = "Поставки";
            this.поставкиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // поставкиTableAdapter
            // 
            this.поставкиTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Детали_заказаTableAdapter = null;
            this.tableAdapterManager.Детали_поставкиTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.МатериалыTableAdapter = null;
            this.tableAdapterManager.ПартнерыTableAdapter = null;
            this.tableAdapterManager.ПоставкиTableAdapter = this.поставкиTableAdapter;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Услуги_МатериалыTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // поставкиBindingNavigator
            // 
            this.поставкиBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.поставкиBindingNavigator.BindingSource = this.поставкиBindingSource;
            this.поставкиBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.поставкиBindingNavigator.DeleteItem = null;
            this.поставкиBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.поставкиBindingNavigatorSaveItem});
            this.поставкиBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.поставкиBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.поставкиBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.поставкиBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.поставкиBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.поставкиBindingNavigator.Name = "поставкиBindingNavigator";
            this.поставкиBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.поставкиBindingNavigator.Size = new System.Drawing.Size(364, 25);
            this.поставкиBindingNavigator.TabIndex = 0;
            this.поставкиBindingNavigator.Text = "bindingNavigator1";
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
            // поставкиBindingNavigatorSaveItem
            // 
            this.поставкиBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.поставкиBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("поставкиBindingNavigatorSaveItem.Image")));
            this.поставкиBindingNavigatorSaveItem.Name = "поставкиBindingNavigatorSaveItem";
            this.поставкиBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.поставкиBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.поставкиBindingNavigatorSaveItem.Click += new System.EventHandler(this.поставкиBindingNavigatorSaveItem_Click);
            // 
            // iD_СотрудникаComboBox
            // 
            this.iD_СотрудникаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedItem", this.поставкиBindingSource, "ID_Сотрудника", true));
            this.iD_СотрудникаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.сотрудникиBindingSource, "ФИО", true));
            this.iD_СотрудникаComboBox.DataSource = this.сотрудникиBindingSource;
            this.iD_СотрудникаComboBox.DisplayMember = "ФИО";
            this.iD_СотрудникаComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_СотрудникаComboBox.FormattingEnabled = true;
            this.iD_СотрудникаComboBox.Location = new System.Drawing.Point(120, 33);
            this.iD_СотрудникаComboBox.Name = "iD_СотрудникаComboBox";
            this.iD_СотрудникаComboBox.Size = new System.Drawing.Size(200, 21);
            this.iD_СотрудникаComboBox.TabIndex = 2;
            this.iD_СотрудникаComboBox.ValueMember = "ID_Сотрудника";
            // 
            // сотрудникиBindingSource
            // 
            this.сотрудникиBindingSource.DataMember = "Сотрудники";
            this.сотрудникиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // iD_ПоставщикаComboBox
            // 
            this.iD_ПоставщикаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.поставкиBindingSource, "ID_Поставщика", true));
            this.iD_ПоставщикаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.поставщикиBindingSource, "Наименование", true));
            this.iD_ПоставщикаComboBox.DataSource = this.поставщикиBindingSource;
            this.iD_ПоставщикаComboBox.DisplayMember = "Наименование";
            this.iD_ПоставщикаComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_ПоставщикаComboBox.FormattingEnabled = true;
            this.iD_ПоставщикаComboBox.Location = new System.Drawing.Point(120, 60);
            this.iD_ПоставщикаComboBox.Name = "iD_ПоставщикаComboBox";
            this.iD_ПоставщикаComboBox.Size = new System.Drawing.Size(200, 21);
            this.iD_ПоставщикаComboBox.TabIndex = 4;
            this.iD_ПоставщикаComboBox.ValueMember = "ID_Поставщика";
            // 
            // поставщикиBindingSource
            // 
            this.поставщикиBindingSource.DataMember = "Поставщики";
            this.поставщикиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // дата_поставкиDateTimePicker
            // 
            this.дата_поставкиDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.поставкиBindingSource, "Дата_поставки", true));
            this.дата_поставкиDateTimePicker.Location = new System.Drawing.Point(120, 87);
            this.дата_поставкиDateTimePicker.Name = "дата_поставкиDateTimePicker";
            this.дата_поставкиDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.дата_поставкиDateTimePicker.TabIndex = 6;
            // 
            // общая_стоимостьTextBox
            // 
            this.общая_стоимостьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.поставкиBindingSource, "Общая_стоимость", true));
            this.общая_стоимостьTextBox.Location = new System.Drawing.Point(120, 113);
            this.общая_стоимостьTextBox.Name = "общая_стоимостьTextBox";
            this.общая_стоимостьTextBox.Size = new System.Drawing.Size(200, 20);
            this.общая_стоимостьTextBox.TabIndex = 8;
            // 
            // сотрудникиTableAdapter
            // 
            this.сотрудникиTableAdapter.ClearBeforeFill = true;
            // 
            // поставщикиTableAdapter
            // 
            this.поставщикиTableAdapter.ClearBeforeFill = true;
            // 
            // supCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 159);
            this.Controls.Add(iD_СотрудникаLabel);
            this.Controls.Add(this.iD_СотрудникаComboBox);
            this.Controls.Add(iD_ПоставщикаLabel);
            this.Controls.Add(this.iD_ПоставщикаComboBox);
            this.Controls.Add(дата_поставкиLabel);
            this.Controls.Add(this.дата_поставкиDateTimePicker);
            this.Controls.Add(общая_стоимостьLabel);
            this.Controls.Add(this.общая_стоимостьTextBox);
            this.Controls.Add(this.поставкиBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "supCreate";
            this.Text = "Добавить поставку";
            this.Load += new System.EventHandler(this.supCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.поставкиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.поставкиBindingNavigator)).EndInit();
            this.поставкиBindingNavigator.ResumeLayout(false);
            this.поставкиBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.сотрудникиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.поставщикиBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PlanetaDatabaseDataSet1 planetaDatabaseDataSet1;
        private System.Windows.Forms.BindingSource поставкиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.ПоставкиTableAdapter поставкиTableAdapter;
        private PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator поставкиBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton поставкиBindingNavigatorSaveItem;
        private System.Windows.Forms.ComboBox iD_СотрудникаComboBox;
        private System.Windows.Forms.ComboBox iD_ПоставщикаComboBox;
        private System.Windows.Forms.DateTimePicker дата_поставкиDateTimePicker;
        private System.Windows.Forms.TextBox общая_стоимостьTextBox;
        private System.Windows.Forms.BindingSource сотрудникиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.СотрудникиTableAdapter сотрудникиTableAdapter;
        private System.Windows.Forms.BindingSource поставщикиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.ПоставщикиTableAdapter поставщикиTableAdapter;
    }
}