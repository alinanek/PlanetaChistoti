namespace PlanetaChistoti
{
    partial class matSerCreate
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
            System.Windows.Forms.Label iD_УслугиLabel;
            System.Windows.Forms.Label iD_МатериалаLabel;
            System.Windows.Forms.Label количествоLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(matSerCreate));
            this.planetaDatabaseDataSet1 = new PlanetaChistoti.PlanetaDatabaseDataSet1();
            this.услуги_МатериалыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.услуги_МатериалыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.Услуги_МатериалыTableAdapter();
            this.tableAdapterManager = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager();
            this.услуги_МатериалыBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.услуги_МатериалыBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.iD_УслугиComboBox = new System.Windows.Forms.ComboBox();
            this.услугиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iD_МатериалаComboBox = new System.Windows.Forms.ComboBox();
            this.материалыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtRequiredMaterial = new System.Windows.Forms.TextBox();
            this.услугиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.УслугиTableAdapter();
            this.материалыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.МатериалыTableAdapter();
            this.btnCalculate_Click = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nudServiceCount = new System.Windows.Forms.NumericUpDown();
            this.nudParam1 = new System.Windows.Forms.NumericUpDown();
            this.nudParam2 = new System.Windows.Forms.NumericUpDown();
            this.nudServiceCoef = new System.Windows.Forms.NumericUpDown();
            this.nudWastePercent = new System.Windows.Forms.NumericUpDown();
            iD_УслугиLabel = new System.Windows.Forms.Label();
            iD_МатериалаLabel = new System.Windows.Forms.Label();
            количествоLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.услуги_МатериалыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.услуги_МатериалыBindingNavigator)).BeginInit();
            this.услуги_МатериалыBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.услугиBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudServiceCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudServiceCoef)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWastePercent)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_УслугиLabel
            // 
            iD_УслугиLabel.AutoSize = true;
            iD_УслугиLabel.Location = new System.Drawing.Point(12, 35);
            iD_УслугиLabel.Name = "iD_УслугиLabel";
            iD_УслугиLabel.Size = new System.Drawing.Size(60, 13);
            iD_УслугиLabel.TabIndex = 1;
            iD_УслугиLabel.Text = "ID Услуги:";
            // 
            // iD_МатериалаLabel
            // 
            iD_МатериалаLabel.AutoSize = true;
            iD_МатериалаLabel.Location = new System.Drawing.Point(12, 62);
            iD_МатериалаLabel.Name = "iD_МатериалаLabel";
            iD_МатериалаLabel.Size = new System.Drawing.Size(80, 13);
            iD_МатериалаLabel.TabIndex = 3;
            iD_МатериалаLabel.Text = "ID Материала:";
            // 
            // количествоLabel
            // 
            количествоLabel.AutoSize = true;
            количествоLabel.Location = new System.Drawing.Point(12, 89);
            количествоLabel.Name = "количествоLabel";
            количествоLabel.Size = new System.Drawing.Size(69, 13);
            количествоLabel.TabIndex = 5;
            количествоLabel.Text = "Количество:";
            // 
            // planetaDatabaseDataSet1
            // 
            this.planetaDatabaseDataSet1.DataSetName = "PlanetaDatabaseDataSet1";
            this.planetaDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // услуги_МатериалыBindingSource
            // 
            this.услуги_МатериалыBindingSource.DataMember = "Услуги_Материалы";
            this.услуги_МатериалыBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // услуги_МатериалыTableAdapter
            // 
            this.услуги_МатериалыTableAdapter.ClearBeforeFill = true;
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
            this.tableAdapterManager.ПоставкиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Услуги_МатериалыTableAdapter = this.услуги_МатериалыTableAdapter;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // услуги_МатериалыBindingNavigator
            // 
            this.услуги_МатериалыBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.услуги_МатериалыBindingNavigator.BindingSource = this.услуги_МатериалыBindingSource;
            this.услуги_МатериалыBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.услуги_МатериалыBindingNavigator.DeleteItem = null;
            this.услуги_МатериалыBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.услуги_МатериалыBindingNavigatorSaveItem});
            this.услуги_МатериалыBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.услуги_МатериалыBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.услуги_МатериалыBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.услуги_МатериалыBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.услуги_МатериалыBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.услуги_МатериалыBindingNavigator.Name = "услуги_МатериалыBindingNavigator";
            this.услуги_МатериалыBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.услуги_МатериалыBindingNavigator.Size = new System.Drawing.Size(283, 25);
            this.услуги_МатериалыBindingNavigator.TabIndex = 0;
            this.услуги_МатериалыBindingNavigator.Text = "bindingNavigator1";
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
            // услуги_МатериалыBindingNavigatorSaveItem
            // 
            this.услуги_МатериалыBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.услуги_МатериалыBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("услуги_МатериалыBindingNavigatorSaveItem.Image")));
            this.услуги_МатериалыBindingNavigatorSaveItem.Name = "услуги_МатериалыBindingNavigatorSaveItem";
            this.услуги_МатериалыBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.услуги_МатериалыBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.услуги_МатериалыBindingNavigatorSaveItem.Click += new System.EventHandler(this.услуги_МатериалыBindingNavigatorSaveItem_Click);
            // 
            // iD_УслугиComboBox
            // 
            this.iD_УслугиComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.услугиBindingSource, "Наименование", true));
            this.iD_УслугиComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.услуги_МатериалыBindingSource, "ID_Услуги", true));
            this.iD_УслугиComboBox.DataSource = this.услугиBindingSource;
            this.iD_УслугиComboBox.DisplayMember = "Наименование";
            this.iD_УслугиComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_УслугиComboBox.FormattingEnabled = true;
            this.iD_УслугиComboBox.Location = new System.Drawing.Point(98, 32);
            this.iD_УслугиComboBox.Name = "iD_УслугиComboBox";
            this.iD_УслугиComboBox.Size = new System.Drawing.Size(121, 21);
            this.iD_УслугиComboBox.TabIndex = 2;
            this.iD_УслугиComboBox.ValueMember = "ID_Услуги";
            // 
            // услугиBindingSource
            // 
            this.услугиBindingSource.DataMember = "Услуги";
            this.услугиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // iD_МатериалаComboBox
            // 
            this.iD_МатериалаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Наименование", true));
            this.iD_МатериалаComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.услуги_МатериалыBindingSource, "ID_Материала", true));
            this.iD_МатериалаComboBox.DataSource = this.материалыBindingSource;
            this.iD_МатериалаComboBox.DisplayMember = "Наименование";
            this.iD_МатериалаComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_МатериалаComboBox.FormattingEnabled = true;
            this.iD_МатериалаComboBox.Location = new System.Drawing.Point(98, 59);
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
            // txtRequiredMaterial
            // 
            this.txtRequiredMaterial.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.услуги_МатериалыBindingSource, "Количество", true));
            this.txtRequiredMaterial.Location = new System.Drawing.Point(98, 86);
            this.txtRequiredMaterial.Name = "txtRequiredMaterial";
            this.txtRequiredMaterial.ReadOnly = true;
            this.txtRequiredMaterial.Size = new System.Drawing.Size(121, 20);
            this.txtRequiredMaterial.TabIndex = 6;
            // 
            // услугиTableAdapter
            // 
            this.услугиTableAdapter.ClearBeforeFill = true;
            // 
            // материалыTableAdapter
            // 
            this.материалыTableAdapter.ClearBeforeFill = true;
            // 
            // btnCalculate_Click
            // 
            this.btnCalculate_Click.Location = new System.Drawing.Point(196, 290);
            this.btnCalculate_Click.Name = "btnCalculate_Click";
            this.btnCalculate_Click.Size = new System.Drawing.Size(75, 23);
            this.btnCalculate_Click.TabIndex = 7;
            this.btnCalculate_Click.Text = "Рассчитать";
            this.btnCalculate_Click.UseVisualStyleBackColor = true;
            this.btnCalculate_Click.Click += new System.EventHandler(this.btnCalculate_Click_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Количество услуг";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 156);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Параметр 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Параметр 2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Коэффициент услуги";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 223);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Процент перерасхода";
            // 
            // nudServiceCount
            // 
            this.nudServiceCount.Location = new System.Drawing.Point(136, 130);
            this.nudServiceCount.Name = "nudServiceCount";
            this.nudServiceCount.Size = new System.Drawing.Size(120, 20);
            this.nudServiceCount.TabIndex = 13;
            // 
            // nudParam1
            // 
            this.nudParam1.Location = new System.Drawing.Point(136, 153);
            this.nudParam1.Name = "nudParam1";
            this.nudParam1.Size = new System.Drawing.Size(120, 20);
            this.nudParam1.TabIndex = 14;
            // 
            // nudParam2
            // 
            this.nudParam2.Location = new System.Drawing.Point(136, 175);
            this.nudParam2.Name = "nudParam2";
            this.nudParam2.Size = new System.Drawing.Size(120, 20);
            this.nudParam2.TabIndex = 15;
            // 
            // nudServiceCoef
            // 
            this.nudServiceCoef.Location = new System.Drawing.Point(136, 198);
            this.nudServiceCoef.Name = "nudServiceCoef";
            this.nudServiceCoef.Size = new System.Drawing.Size(120, 20);
            this.nudServiceCoef.TabIndex = 16;
            // 
            // nudWastePercent
            // 
            this.nudWastePercent.Location = new System.Drawing.Point(136, 220);
            this.nudWastePercent.Name = "nudWastePercent";
            this.nudWastePercent.Size = new System.Drawing.Size(120, 20);
            this.nudWastePercent.TabIndex = 17;
            // 
            // matSerCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(283, 325);
            this.Controls.Add(this.nudWastePercent);
            this.Controls.Add(this.nudServiceCoef);
            this.Controls.Add(this.nudParam2);
            this.Controls.Add(this.nudParam1);
            this.Controls.Add(this.nudServiceCount);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCalculate_Click);
            this.Controls.Add(iD_УслугиLabel);
            this.Controls.Add(this.iD_УслугиComboBox);
            this.Controls.Add(iD_МатериалаLabel);
            this.Controls.Add(this.iD_МатериалаComboBox);
            this.Controls.Add(количествоLabel);
            this.Controls.Add(this.txtRequiredMaterial);
            this.Controls.Add(this.услуги_МатериалыBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "matSerCreate";
            this.Text = "Добавить связь материал-услуга";
            this.Load += new System.EventHandler(this.matSerCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.услуги_МатериалыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.услуги_МатериалыBindingNavigator)).EndInit();
            this.услуги_МатериалыBindingNavigator.ResumeLayout(false);
            this.услуги_МатериалыBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.услугиBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudServiceCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudServiceCoef)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWastePercent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PlanetaDatabaseDataSet1 planetaDatabaseDataSet1;
        private System.Windows.Forms.BindingSource услуги_МатериалыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.Услуги_МатериалыTableAdapter услуги_МатериалыTableAdapter;
        private PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator услуги_МатериалыBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton услуги_МатериалыBindingNavigatorSaveItem;
        private System.Windows.Forms.ComboBox iD_УслугиComboBox;
        private System.Windows.Forms.ComboBox iD_МатериалаComboBox;
        private System.Windows.Forms.TextBox txtRequiredMaterial;
        private System.Windows.Forms.BindingSource услугиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.УслугиTableAdapter услугиTableAdapter;
        private System.Windows.Forms.BindingSource материалыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.МатериалыTableAdapter материалыTableAdapter;
        private System.Windows.Forms.Button btnCalculate_Click;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudServiceCount;
        private System.Windows.Forms.NumericUpDown nudParam1;
        private System.Windows.Forms.NumericUpDown nudParam2;
        private System.Windows.Forms.NumericUpDown nudServiceCoef;
        private System.Windows.Forms.NumericUpDown nudWastePercent;
    }
}