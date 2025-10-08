namespace PlanetaChistoti
{
    partial class ordersCreate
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
            System.Windows.Forms.Label iD_ПартнераLabel;
            System.Windows.Forms.Label iD_МенеджераLabel;
            System.Windows.Forms.Label дата_созданияLabel;
            System.Windows.Forms.Label статусLabel;
            System.Windows.Forms.Label общая_стоимостьLabel;
            System.Windows.Forms.Label предоплатаLabel;
            System.Windows.Forms.Label скидкаLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ordersCreate));
            this.planetaDatabaseDataSet1 = new PlanetaChistoti.PlanetaDatabaseDataSet1();
            this.заказыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.заказыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.ЗаказыTableAdapter();
            this.tableAdapterManager = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager();
            this.заказыBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.заказыBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.детали_заказаBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.детали_заказаTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.Детали_заказаTableAdapter();
            this.партнерыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.партнерыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.ПартнерыTableAdapter();
            this.сотрудникиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.сотрудникиTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.СотрудникиTableAdapter();
            this.iD_ПартнераComboBox = new System.Windows.Forms.ComboBox();
            this.iD_МенеджераComboBox = new System.Windows.Forms.ComboBox();
            this.дата_созданияDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.статусComboBox = new System.Windows.Forms.ComboBox();
            this.общая_стоимостьTextBox = new System.Windows.Forms.TextBox();
            this.предоплатаTextBox = new System.Windows.Forms.TextBox();
            this.скидкаTextBox = new System.Windows.Forms.TextBox();
            iD_ПартнераLabel = new System.Windows.Forms.Label();
            iD_МенеджераLabel = new System.Windows.Forms.Label();
            дата_созданияLabel = new System.Windows.Forms.Label();
            статусLabel = new System.Windows.Forms.Label();
            общая_стоимостьLabel = new System.Windows.Forms.Label();
            предоплатаLabel = new System.Windows.Forms.Label();
            скидкаLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingNavigator)).BeginInit();
            this.заказыBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.детали_заказаBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.сотрудникиBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_ПартнераLabel
            // 
            iD_ПартнераLabel.AutoSize = true;
            iD_ПартнераLabel.Location = new System.Drawing.Point(12, 35);
            iD_ПартнераLabel.Name = "iD_ПартнераLabel";
            iD_ПартнераLabel.Size = new System.Drawing.Size(73, 13);
            iD_ПартнераLabel.TabIndex = 1;
            iD_ПартнераLabel.Text = "ID Партнера:";
            // 
            // iD_МенеджераLabel
            // 
            iD_МенеджераLabel.AutoSize = true;
            iD_МенеджераLabel.Location = new System.Drawing.Point(12, 62);
            iD_МенеджераLabel.Name = "iD_МенеджераLabel";
            iD_МенеджераLabel.Size = new System.Drawing.Size(83, 13);
            iD_МенеджераLabel.TabIndex = 3;
            iD_МенеджераLabel.Text = "ID Менеджера:";
            // 
            // дата_созданияLabel
            // 
            дата_созданияLabel.AutoSize = true;
            дата_созданияLabel.Location = new System.Drawing.Point(12, 90);
            дата_созданияLabel.Name = "дата_созданияLabel";
            дата_созданияLabel.Size = new System.Drawing.Size(87, 13);
            дата_созданияLabel.TabIndex = 5;
            дата_созданияLabel.Text = "Дата создания:";
            // 
            // статусLabel
            // 
            статусLabel.AutoSize = true;
            статусLabel.Location = new System.Drawing.Point(12, 115);
            статусLabel.Name = "статусLabel";
            статусLabel.Size = new System.Drawing.Size(44, 13);
            статусLabel.TabIndex = 7;
            статусLabel.Text = "Статус:";
            // 
            // общая_стоимостьLabel
            // 
            общая_стоимостьLabel.AutoSize = true;
            общая_стоимостьLabel.Location = new System.Drawing.Point(12, 142);
            общая_стоимостьLabel.Name = "общая_стоимостьLabel";
            общая_стоимостьLabel.Size = new System.Drawing.Size(102, 13);
            общая_стоимостьLabel.TabIndex = 9;
            общая_стоимостьLabel.Text = "Общая стоимость:";
            // 
            // предоплатаLabel
            // 
            предоплатаLabel.AutoSize = true;
            предоплатаLabel.Location = new System.Drawing.Point(12, 168);
            предоплатаLabel.Name = "предоплатаLabel";
            предоплатаLabel.Size = new System.Drawing.Size(71, 13);
            предоплатаLabel.TabIndex = 11;
            предоплатаLabel.Text = "Предоплата:";
            // 
            // скидкаLabel
            // 
            скидкаLabel.AutoSize = true;
            скидкаLabel.Location = new System.Drawing.Point(12, 194);
            скидкаLabel.Name = "скидкаLabel";
            скидкаLabel.Size = new System.Drawing.Size(47, 13);
            скидкаLabel.TabIndex = 13;
            скидкаLabel.Text = "Скидка:";
            // 
            // planetaDatabaseDataSet1
            // 
            this.planetaDatabaseDataSet1.DataSetName = "PlanetaDatabaseDataSet1";
            this.planetaDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // заказыBindingSource
            // 
            this.заказыBindingSource.DataMember = "Заказы";
            this.заказыBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // заказыTableAdapter
            // 
            this.заказыTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Детали_заказаTableAdapter = null;
            this.tableAdapterManager.Детали_поставкиTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = this.заказыTableAdapter;
            this.tableAdapterManager.МатериалыTableAdapter = null;
            this.tableAdapterManager.ПартнерыTableAdapter = null;
            this.tableAdapterManager.ПоставкиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Услуги_МатериалыTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // заказыBindingNavigator
            // 
            this.заказыBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.заказыBindingNavigator.BindingSource = this.заказыBindingSource;
            this.заказыBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.заказыBindingNavigator.DeleteItem = null;
            this.заказыBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.заказыBindingNavigatorSaveItem});
            this.заказыBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.заказыBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.заказыBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.заказыBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.заказыBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.заказыBindingNavigator.Name = "заказыBindingNavigator";
            this.заказыBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.заказыBindingNavigator.Size = new System.Drawing.Size(357, 25);
            this.заказыBindingNavigator.TabIndex = 0;
            this.заказыBindingNavigator.Text = "bindingNavigator1";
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
            // заказыBindingNavigatorSaveItem
            // 
            this.заказыBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.заказыBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("заказыBindingNavigatorSaveItem.Image")));
            this.заказыBindingNavigatorSaveItem.Name = "заказыBindingNavigatorSaveItem";
            this.заказыBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.заказыBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.заказыBindingNavigatorSaveItem.Click += new System.EventHandler(this.заказыBindingNavigatorSaveItem_Click);
            // 
            // детали_заказаBindingSource
            // 
            this.детали_заказаBindingSource.DataMember = "FK__Детали_за__ID_За__4F7CD00D";
            this.детали_заказаBindingSource.DataSource = this.заказыBindingSource;
            // 
            // детали_заказаTableAdapter
            // 
            this.детали_заказаTableAdapter.ClearBeforeFill = true;
            // 
            // партнерыBindingSource
            // 
            this.партнерыBindingSource.DataMember = "Партнеры";
            this.партнерыBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // партнерыTableAdapter
            // 
            this.партнерыTableAdapter.ClearBeforeFill = true;
            // 
            // сотрудникиBindingSource
            // 
            this.сотрудникиBindingSource.DataMember = "Сотрудники";
            this.сотрудникиBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // сотрудникиTableAdapter
            // 
            this.сотрудникиTableAdapter.ClearBeforeFill = true;
            // 
            // iD_ПартнераComboBox
            // 
            this.iD_ПартнераComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.заказыBindingSource, "ID_Партнера", true));
            this.iD_ПартнераComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "Наименование", true));
            this.iD_ПартнераComboBox.DataSource = this.партнерыBindingSource;
            this.iD_ПартнераComboBox.DisplayMember = "Наименование";
            this.iD_ПартнераComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_ПартнераComboBox.FormattingEnabled = true;
            this.iD_ПартнераComboBox.Location = new System.Drawing.Point(120, 32);
            this.iD_ПартнераComboBox.Name = "iD_ПартнераComboBox";
            this.iD_ПартнераComboBox.Size = new System.Drawing.Size(200, 21);
            this.iD_ПартнераComboBox.TabIndex = 2;
            this.iD_ПартнераComboBox.ValueMember = "ID_Партнера";
            // 
            // iD_МенеджераComboBox
            // 
            this.iD_МенеджераComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.заказыBindingSource, "ID_Менеджера", true));
            this.iD_МенеджераComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.сотрудникиBindingSource, "ФИО", true));
            this.iD_МенеджераComboBox.DataSource = this.сотрудникиBindingSource;
            this.iD_МенеджераComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.iD_МенеджераComboBox.FormattingEnabled = true;
            this.iD_МенеджераComboBox.Location = new System.Drawing.Point(120, 59);
            this.iD_МенеджераComboBox.Name = "iD_МенеджераComboBox";
            this.iD_МенеджераComboBox.Size = new System.Drawing.Size(200, 21);
            this.iD_МенеджераComboBox.TabIndex = 4;
            this.iD_МенеджераComboBox.ValueMember = "ID_Сотрудника";
            // 
            // дата_созданияDateTimePicker
            // 
            this.дата_созданияDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.заказыBindingSource, "Дата_создания", true));
            this.дата_созданияDateTimePicker.Location = new System.Drawing.Point(120, 86);
            this.дата_созданияDateTimePicker.Name = "дата_созданияDateTimePicker";
            this.дата_созданияDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.дата_созданияDateTimePicker.TabIndex = 6;
            // 
            // статусComboBox
            // 
            this.статусComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Статус", true));
            this.статусComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.статусComboBox.FormattingEnabled = true;
            this.статусComboBox.Items.AddRange(new object[] {
            "Создан",
            "Завершен",
            "Отменен"});
            this.статусComboBox.Location = new System.Drawing.Point(120, 112);
            this.статусComboBox.Name = "статусComboBox";
            this.статусComboBox.Size = new System.Drawing.Size(200, 21);
            this.статусComboBox.TabIndex = 8;
            // 
            // общая_стоимостьTextBox
            // 
            this.общая_стоимостьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Общая_стоимость", true));
            this.общая_стоимостьTextBox.Location = new System.Drawing.Point(120, 139);
            this.общая_стоимостьTextBox.Name = "общая_стоимостьTextBox";
            this.общая_стоимостьTextBox.Size = new System.Drawing.Size(200, 20);
            this.общая_стоимостьTextBox.TabIndex = 10;
            // 
            // предоплатаTextBox
            // 
            this.предоплатаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Предоплата", true));
            this.предоплатаTextBox.Location = new System.Drawing.Point(120, 165);
            this.предоплатаTextBox.Name = "предоплатаTextBox";
            this.предоплатаTextBox.Size = new System.Drawing.Size(200, 20);
            this.предоплатаTextBox.TabIndex = 12;
            // 
            // скидкаTextBox
            // 
            this.скидкаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.заказыBindingSource, "Скидка", true));
            this.скидкаTextBox.Location = new System.Drawing.Point(120, 191);
            this.скидкаTextBox.Name = "скидкаTextBox";
            this.скидкаTextBox.Size = new System.Drawing.Size(200, 20);
            this.скидкаTextBox.TabIndex = 14;
            // 
            // ordersCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(357, 244);
            this.Controls.Add(iD_ПартнераLabel);
            this.Controls.Add(this.iD_ПартнераComboBox);
            this.Controls.Add(iD_МенеджераLabel);
            this.Controls.Add(this.iD_МенеджераComboBox);
            this.Controls.Add(дата_созданияLabel);
            this.Controls.Add(this.дата_созданияDateTimePicker);
            this.Controls.Add(статусLabel);
            this.Controls.Add(this.статусComboBox);
            this.Controls.Add(общая_стоимостьLabel);
            this.Controls.Add(this.общая_стоимостьTextBox);
            this.Controls.Add(предоплатаLabel);
            this.Controls.Add(this.предоплатаTextBox);
            this.Controls.Add(скидкаLabel);
            this.Controls.Add(this.скидкаTextBox);
            this.Controls.Add(this.заказыBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ordersCreate";
            this.Text = "Создать заказ";
            this.Load += new System.EventHandler(this.ordersCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.заказыBindingNavigator)).EndInit();
            this.заказыBindingNavigator.ResumeLayout(false);
            this.заказыBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.детали_заказаBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.сотрудникиBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PlanetaDatabaseDataSet1 planetaDatabaseDataSet1;
        private System.Windows.Forms.BindingSource заказыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.ЗаказыTableAdapter заказыTableAdapter;
        private PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator заказыBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton заказыBindingNavigatorSaveItem;
        private System.Windows.Forms.BindingSource детали_заказаBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.Детали_заказаTableAdapter детали_заказаTableAdapter;
        private System.Windows.Forms.BindingSource партнерыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.ПартнерыTableAdapter партнерыTableAdapter;
        private System.Windows.Forms.BindingSource сотрудникиBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.СотрудникиTableAdapter сотрудникиTableAdapter;
        private System.Windows.Forms.ComboBox iD_ПартнераComboBox;
        private System.Windows.Forms.ComboBox iD_МенеджераComboBox;
        private System.Windows.Forms.DateTimePicker дата_созданияDateTimePicker;
        private System.Windows.Forms.ComboBox статусComboBox;
        private System.Windows.Forms.TextBox общая_стоимостьTextBox;
        private System.Windows.Forms.TextBox предоплатаTextBox;
        private System.Windows.Forms.TextBox скидкаTextBox;
    }
}