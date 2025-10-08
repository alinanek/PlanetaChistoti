namespace PlanetaChistoti
{
    partial class partCreate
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
            System.Windows.Forms.Label тип_партнераLabel;
            System.Windows.Forms.Label наименованиеLabel;
            System.Windows.Forms.Label иННLabel;
            System.Windows.Forms.Label фИО_руководителяLabel;
            System.Windows.Forms.Label телефонLabel;
            System.Windows.Forms.Label emailLabel;
            System.Windows.Forms.Label рейтингLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(partCreate));
            this.planetaDatabaseDataSet1 = new PlanetaChistoti.PlanetaDatabaseDataSet1();
            this.партнерыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.партнерыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.ПартнерыTableAdapter();
            this.tableAdapterManager = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager();
            this.партнерыBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.партнерыBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.тип_партнераComboBox = new System.Windows.Forms.ComboBox();
            this.наименованиеTextBox = new System.Windows.Forms.TextBox();
            this.иННTextBox = new System.Windows.Forms.TextBox();
            this.фИО_руководителяTextBox = new System.Windows.Forms.TextBox();
            this.телефонTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.рейтингTextBox = new System.Windows.Forms.TextBox();
            тип_партнераLabel = new System.Windows.Forms.Label();
            наименованиеLabel = new System.Windows.Forms.Label();
            иННLabel = new System.Windows.Forms.Label();
            фИО_руководителяLabel = new System.Windows.Forms.Label();
            телефонLabel = new System.Windows.Forms.Label();
            emailLabel = new System.Windows.Forms.Label();
            рейтингLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingNavigator)).BeginInit();
            this.партнерыBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // тип_партнераLabel
            // 
            тип_партнераLabel.AutoSize = true;
            тип_партнераLabel.Location = new System.Drawing.Point(12, 34);
            тип_партнераLabel.Name = "тип_партнераLabel";
            тип_партнераLabel.Size = new System.Drawing.Size(79, 13);
            тип_партнераLabel.TabIndex = 1;
            тип_партнераLabel.Text = "Тип партнера:";
            // 
            // наименованиеLabel
            // 
            наименованиеLabel.AutoSize = true;
            наименованиеLabel.Location = new System.Drawing.Point(12, 61);
            наименованиеLabel.Name = "наименованиеLabel";
            наименованиеLabel.Size = new System.Drawing.Size(86, 13);
            наименованиеLabel.TabIndex = 3;
            наименованиеLabel.Text = "Наименование:";
            // 
            // иННLabel
            // 
            иННLabel.AutoSize = true;
            иННLabel.Location = new System.Drawing.Point(12, 87);
            иННLabel.Name = "иННLabel";
            иННLabel.Size = new System.Drawing.Size(34, 13);
            иННLabel.TabIndex = 5;
            иННLabel.Text = "ИНН:";
            // 
            // фИО_руководителяLabel
            // 
            фИО_руководителяLabel.AutoSize = true;
            фИО_руководителяLabel.Location = new System.Drawing.Point(12, 113);
            фИО_руководителяLabel.Name = "фИО_руководителяLabel";
            фИО_руководителяLabel.Size = new System.Drawing.Size(110, 13);
            фИО_руководителяLabel.TabIndex = 7;
            фИО_руководителяLabel.Text = "ФИО руководителя:";
            // 
            // телефонLabel
            // 
            телефонLabel.AutoSize = true;
            телефонLabel.Location = new System.Drawing.Point(12, 139);
            телефонLabel.Name = "телефонLabel";
            телефонLabel.Size = new System.Drawing.Size(55, 13);
            телефонLabel.TabIndex = 9;
            телефонLabel.Text = "Телефон:";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new System.Drawing.Point(12, 165);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new System.Drawing.Size(35, 13);
            emailLabel.TabIndex = 11;
            emailLabel.Text = "Email:";
            // 
            // рейтингLabel
            // 
            рейтингLabel.AutoSize = true;
            рейтингLabel.Location = new System.Drawing.Point(12, 191);
            рейтингLabel.Name = "рейтингLabel";
            рейтингLabel.Size = new System.Drawing.Size(51, 13);
            рейтингLabel.TabIndex = 13;
            рейтингLabel.Text = "Рейтинг:";
            // 
            // planetaDatabaseDataSet1
            // 
            this.planetaDatabaseDataSet1.DataSetName = "PlanetaDatabaseDataSet1";
            this.planetaDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Детали_заказаTableAdapter = null;
            this.tableAdapterManager.Детали_поставкиTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.МатериалыTableAdapter = null;
            this.tableAdapterManager.ПартнерыTableAdapter = this.партнерыTableAdapter;
            this.tableAdapterManager.ПоставкиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Услуги_МатериалыTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // партнерыBindingNavigator
            // 
            this.партнерыBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.партнерыBindingNavigator.BindingSource = this.партнерыBindingSource;
            this.партнерыBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.партнерыBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.партнерыBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.bindingNavigatorDeleteItem,
            this.партнерыBindingNavigatorSaveItem});
            this.партнерыBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.партнерыBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.партнерыBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.партнерыBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.партнерыBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.партнерыBindingNavigator.Name = "партнерыBindingNavigator";
            this.партнерыBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.партнерыBindingNavigator.Size = new System.Drawing.Size(367, 25);
            this.партнерыBindingNavigator.TabIndex = 0;
            this.партнерыBindingNavigator.Text = "bindingNavigator1";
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
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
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
            // партнерыBindingNavigatorSaveItem
            // 
            this.партнерыBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.партнерыBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("партнерыBindingNavigatorSaveItem.Image")));
            this.партнерыBindingNavigatorSaveItem.Name = "партнерыBindingNavigatorSaveItem";
            this.партнерыBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.партнерыBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.партнерыBindingNavigatorSaveItem.Click += new System.EventHandler(this.партнерыBindingNavigatorSaveItem_Click);
            // 
            // тип_партнераComboBox
            // 
            this.тип_партнераComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "Тип_партнера", true));
            this.тип_партнераComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.тип_партнераComboBox.FormattingEnabled = true;
            this.тип_партнераComboBox.Items.AddRange(new object[] {
            "Розничный пункт",
            "Корпоративный клиент"});
            this.тип_партнераComboBox.Location = new System.Drawing.Point(128, 31);
            this.тип_партнераComboBox.Name = "тип_партнераComboBox";
            this.тип_партнераComboBox.Size = new System.Drawing.Size(121, 21);
            this.тип_партнераComboBox.TabIndex = 2;
            // 
            // наименованиеTextBox
            // 
            this.наименованиеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "Наименование", true));
            this.наименованиеTextBox.Location = new System.Drawing.Point(128, 58);
            this.наименованиеTextBox.Name = "наименованиеTextBox";
            this.наименованиеTextBox.Size = new System.Drawing.Size(121, 20);
            this.наименованиеTextBox.TabIndex = 4;
            // 
            // иННTextBox
            // 
            this.иННTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "ИНН", true));
            this.иННTextBox.Location = new System.Drawing.Point(128, 84);
            this.иННTextBox.Name = "иННTextBox";
            this.иННTextBox.Size = new System.Drawing.Size(192, 20);
            this.иННTextBox.TabIndex = 6;
            // 
            // фИО_руководителяTextBox
            // 
            this.фИО_руководителяTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "ФИО_руководителя", true));
            this.фИО_руководителяTextBox.Location = new System.Drawing.Point(128, 110);
            this.фИО_руководителяTextBox.Name = "фИО_руководителяTextBox";
            this.фИО_руководителяTextBox.Size = new System.Drawing.Size(211, 20);
            this.фИО_руководителяTextBox.TabIndex = 8;
            // 
            // телефонTextBox
            // 
            this.телефонTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "Телефон", true));
            this.телефонTextBox.Location = new System.Drawing.Point(128, 136);
            this.телефонTextBox.Name = "телефонTextBox";
            this.телефонTextBox.Size = new System.Drawing.Size(121, 20);
            this.телефонTextBox.TabIndex = 10;
            // 
            // emailTextBox
            // 
            this.emailTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "Email", true));
            this.emailTextBox.Location = new System.Drawing.Point(128, 162);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(121, 20);
            this.emailTextBox.TabIndex = 12;
            // 
            // рейтингTextBox
            // 
            this.рейтингTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.партнерыBindingSource, "Рейтинг", true));
            this.рейтингTextBox.Location = new System.Drawing.Point(128, 188);
            this.рейтингTextBox.Name = "рейтингTextBox";
            this.рейтингTextBox.Size = new System.Drawing.Size(121, 20);
            this.рейтингTextBox.TabIndex = 14;
            // 
            // partCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(367, 229);
            this.Controls.Add(тип_партнераLabel);
            this.Controls.Add(this.тип_партнераComboBox);
            this.Controls.Add(наименованиеLabel);
            this.Controls.Add(this.наименованиеTextBox);
            this.Controls.Add(иННLabel);
            this.Controls.Add(this.иННTextBox);
            this.Controls.Add(фИО_руководителяLabel);
            this.Controls.Add(this.фИО_руководителяTextBox);
            this.Controls.Add(телефонLabel);
            this.Controls.Add(this.телефонTextBox);
            this.Controls.Add(emailLabel);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(рейтингLabel);
            this.Controls.Add(this.рейтингTextBox);
            this.Controls.Add(this.партнерыBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "partCreate";
            this.Text = "Добавить партнера";
            this.Load += new System.EventHandler(this.partCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерыBindingNavigator)).EndInit();
            this.партнерыBindingNavigator.ResumeLayout(false);
            this.партнерыBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PlanetaDatabaseDataSet1 planetaDatabaseDataSet1;
        private System.Windows.Forms.BindingSource партнерыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.ПартнерыTableAdapter партнерыTableAdapter;
        private PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator партнерыBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton партнерыBindingNavigatorSaveItem;
        private System.Windows.Forms.ComboBox тип_партнераComboBox;
        private System.Windows.Forms.TextBox наименованиеTextBox;
        private System.Windows.Forms.TextBox иННTextBox;
        private System.Windows.Forms.TextBox фИО_руководителяTextBox;
        private System.Windows.Forms.TextBox телефонTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox рейтингTextBox;
    }
}