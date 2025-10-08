namespace PlanetaChistoti
{
    partial class supDetCreate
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
            System.Windows.Forms.Label iD_ПоставкиLabel;
            System.Windows.Forms.Label iD_МатериалаLabel;
            System.Windows.Forms.Label количествоLabel;
            System.Windows.Forms.Label стоимостьLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(supDetCreate));
            this.planetaDatabaseDataSet1 = new PlanetaChistoti.PlanetaDatabaseDataSet1();
            this.детали_поставкиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.детали_поставкиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.Детали_поставкиTableAdapter();
            this.tableAdapterManager = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager();
            this.детали_поставкиBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.детали_поставкиBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.iD_ПоставкиComboBox = new System.Windows.Forms.ComboBox();
            this.поставкиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iD_МатериалаComboBox = new System.Windows.Forms.ComboBox();
            this.материалыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.количествоTextBox = new System.Windows.Forms.TextBox();
            this.стоимостьTextBox = new System.Windows.Forms.TextBox();
            this.поставкиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.ПоставкиTableAdapter();
            this.материалыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.МатериалыTableAdapter();
            iD_ПоставкиLabel = new System.Windows.Forms.Label();
            iD_МатериалаLabel = new System.Windows.Forms.Label();
            количествоLabel = new System.Windows.Forms.Label();
            стоимостьLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_поставкиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_поставкиBindingNavigator)).BeginInit();
            this.детали_поставкиBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.поставкиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_ПоставкиLabel
            // 
            iD_ПоставкиLabel.AutoSize = true;
            iD_ПоставкиLabel.Location = new System.Drawing.Point(12, 37);
            iD_ПоставкиLabel.Name = "iD_ПоставкиLabel";
            iD_ПоставкиLabel.Size = new System.Drawing.Size(73, 13);
            iD_ПоставкиLabel.TabIndex = 1;
            iD_ПоставкиLabel.Text = "ID Поставки:";
            // 
            // iD_МатериалаLabel
            // 
            iD_МатериалаLabel.AutoSize = true;
            iD_МатериалаLabel.Location = new System.Drawing.Point(12, 64);
            iD_МатериалаLabel.Name = "iD_МатериалаLabel";
            iD_МатериалаLabel.Size = new System.Drawing.Size(80, 13);
            iD_МатериалаLabel.TabIndex = 3;
            iD_МатериалаLabel.Text = "ID Материала:";
            // 
            // количествоLabel
            // 
            количествоLabel.AutoSize = true;
            количествоLabel.Location = new System.Drawing.Point(12, 91);
            количествоLabel.Name = "количествоLabel";
            количествоLabel.Size = new System.Drawing.Size(69, 13);
            количествоLabel.TabIndex = 5;
            количествоLabel.Text = "Количество:";
            // 
            // стоимостьLabel
            // 
            стоимостьLabel.AutoSize = true;
            стоимостьLabel.Location = new System.Drawing.Point(12, 117);
            стоимостьLabel.Name = "стоимостьLabel";
            стоимостьLabel.Size = new System.Drawing.Size(65, 13);
            стоимостьLabel.TabIndex = 7;
            стоимостьLabel.Text = "Стоимость:";
            // 
            // planetaDatabaseDataSet1
            // 
            this.planetaDatabaseDataSet1.DataSetName = "PlanetaDatabaseDataSet1";
            this.planetaDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // детали_поставкиBindingSource
            // 
            this.детали_поставкиBindingSource.DataMember = "Детали_поставки";
            this.детали_поставкиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // детали_поставкиTableAdapter
            // 
            this.детали_поставкиTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Детали_заказаTableAdapter = null;
            this.tableAdapterManager.Детали_поставкиTableAdapter = this.детали_поставкиTableAdapter;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.МатериалыTableAdapter = null;
            this.tableAdapterManager.ПартнерыTableAdapter = null;
            this.tableAdapterManager.ПоставкиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Услуги_МатериалыTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // детали_поставкиBindingNavigator
            // 
            this.детали_поставкиBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.детали_поставкиBindingNavigator.BindingSource = this.детали_поставкиBindingSource;
            this.детали_поставкиBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.детали_поставкиBindingNavigator.DeleteItem = null;
            this.детали_поставкиBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.детали_поставкиBindingNavigatorSaveItem});
            this.детали_поставкиBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.детали_поставкиBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.детали_поставкиBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.детали_поставкиBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.детали_поставкиBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.детали_поставкиBindingNavigator.Name = "детали_поставкиBindingNavigator";
            this.детали_поставкиBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.детали_поставкиBindingNavigator.Size = new System.Drawing.Size(320, 25);
            this.детали_поставкиBindingNavigator.TabIndex = 0;
            this.детали_поставкиBindingNavigator.Text = "bindingNavigator1";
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
            // детали_поставкиBindingNavigatorSaveItem
            // 
            this.детали_поставкиBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.детали_поставкиBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("детали_поставкиBindingNavigatorSaveItem.Image")));
            this.детали_поставкиBindingNavigatorSaveItem.Name = "детали_поставкиBindingNavigatorSaveItem";
            this.детали_поставкиBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.детали_поставкиBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.детали_поставкиBindingNavigatorSaveItem.Click += new System.EventHandler(this.детали_поставкиBindingNavigatorSaveItem_Click);
            // 
            // iD_ПоставкиComboBox
            // 
            this.iD_ПоставкиComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.поставкиBindingSource, "ID_Поставки", true));
            this.iD_ПоставкиComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.детали_поставкиBindingSource, "ID_Поставки", true));
            this.iD_ПоставкиComboBox.DataSource = this.поставкиBindingSource;
            this.iD_ПоставкиComboBox.DisplayMember = "ID_Поставки";
            this.iD_ПоставкиComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_ПоставкиComboBox.FormattingEnabled = true;
            this.iD_ПоставкиComboBox.Location = new System.Drawing.Point(98, 34);
            this.iD_ПоставкиComboBox.Name = "iD_ПоставкиComboBox";
            this.iD_ПоставкиComboBox.Size = new System.Drawing.Size(121, 21);
            this.iD_ПоставкиComboBox.TabIndex = 2;
            this.iD_ПоставкиComboBox.ValueMember = "ID_Поставки";
            // 
            // поставкиBindingSource
            // 
            this.поставкиBindingSource.DataMember = "Поставки";
            this.поставкиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // iD_МатериалаComboBox
            // 
            this.iD_МатериалаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Наименование", true));
            this.iD_МатериалаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.детали_поставкиBindingSource, "ID_Материала", true));
            this.iD_МатериалаComboBox.DataSource = this.материалыBindingSource;
            this.iD_МатериалаComboBox.DisplayMember = "Наименование";
            this.iD_МатериалаComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_МатериалаComboBox.FormattingEnabled = true;
            this.iD_МатериалаComboBox.Location = new System.Drawing.Point(98, 61);
            this.iD_МатериалаComboBox.Name = "iD_МатериалаComboBox";
            this.iD_МатериалаComboBox.Size = new System.Drawing.Size(121, 21);
            this.iD_МатериалаComboBox.TabIndex = 4;
            this.iD_МатериалаComboBox.ValueMember = "ID_Материала";
            // 
            // материалыBindingSource
            // 
            this.материалыBindingSource.DataMember = "Материалы";
            this.материалыBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // количествоTextBox
            // 
            this.количествоTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.детали_поставкиBindingSource, "Количество", true));
            this.количествоTextBox.Location = new System.Drawing.Point(98, 88);
            this.количествоTextBox.Name = "количествоTextBox";
            this.количествоTextBox.Size = new System.Drawing.Size(121, 20);
            this.количествоTextBox.TabIndex = 6;
            // 
            // стоимостьTextBox
            // 
            this.стоимостьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.детали_поставкиBindingSource, "Стоимость", true));
            this.стоимостьTextBox.Location = new System.Drawing.Point(98, 114);
            this.стоимостьTextBox.Name = "стоимостьTextBox";
            this.стоимостьTextBox.Size = new System.Drawing.Size(121, 20);
            this.стоимостьTextBox.TabIndex = 8;
            // 
            // поставкиTableAdapter
            // 
            this.поставкиTableAdapter.ClearBeforeFill = true;
            // 
            // материалыTableAdapter
            // 
            this.материалыTableAdapter.ClearBeforeFill = true;
            // 
            // supDetCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 145);
            this.Controls.Add(iD_ПоставкиLabel);
            this.Controls.Add(this.iD_ПоставкиComboBox);
            this.Controls.Add(iD_МатериалаLabel);
            this.Controls.Add(this.iD_МатериалаComboBox);
            this.Controls.Add(количествоLabel);
            this.Controls.Add(this.количествоTextBox);
            this.Controls.Add(стоимостьLabel);
            this.Controls.Add(this.стоимостьTextBox);
            this.Controls.Add(this.детали_поставкиBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "supDetCreate";
            this.Text = "Добавить детали поставки";
            this.Load += new System.EventHandler(this.supDetCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_поставкиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.детали_поставкиBindingNavigator)).EndInit();
            this.детали_поставкиBindingNavigator.ResumeLayout(false);
            this.детали_поставкиBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.поставкиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PlanetaDatabaseDataSet1 planetaDatabaseDataSet1;
        private System.Windows.Forms.BindingSource детали_поставкиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.Детали_поставкиTableAdapter детали_поставкиTableAdapter;
        private PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator детали_поставкиBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton детали_поставкиBindingNavigatorSaveItem;
        private System.Windows.Forms.ComboBox iD_ПоставкиComboBox;
        private System.Windows.Forms.ComboBox iD_МатериалаComboBox;
        private System.Windows.Forms.TextBox количествоTextBox;
        private System.Windows.Forms.TextBox стоимостьTextBox;
        private System.Windows.Forms.BindingSource поставкиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.ПоставкиTableAdapter поставкиTableAdapter;
        private System.Windows.Forms.BindingSource материалыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.МатериалыTableAdapter материалыTableAdapter;
    }
}