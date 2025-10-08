namespace PlanetaChistoti
{
    partial class matCreate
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
            System.Windows.Forms.Label наименованиеLabel;
            System.Windows.Forms.Label единица_измеренияLabel;
            System.Windows.Forms.Label стоимостьLabel;
            System.Windows.Forms.Label количество_на_складеLabel;
            System.Windows.Forms.Label минимальный_запасLabel;
            System.Windows.Forms.Label типLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(matCreate));
            this.planetaDatabaseDataSet1 = new PlanetaChistoti.PlanetaDatabaseDataSet1();
            this.материалыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.материалыTableAdapter = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.МатериалыTableAdapter();
            this.tableAdapterManager = new PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager();
            this.материалыBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.материалыBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.наименованиеTextBox = new System.Windows.Forms.TextBox();
            this.единица_измеренияTextBox = new System.Windows.Forms.TextBox();
            this.стоимостьTextBox = new System.Windows.Forms.TextBox();
            this.количество_на_складеTextBox = new System.Windows.Forms.TextBox();
            this.минимальный_запасTextBox = new System.Windows.Forms.TextBox();
            this.типComboBox = new System.Windows.Forms.ComboBox();
            наименованиеLabel = new System.Windows.Forms.Label();
            единица_измеренияLabel = new System.Windows.Forms.Label();
            стоимостьLabel = new System.Windows.Forms.Label();
            количество_на_складеLabel = new System.Windows.Forms.Label();
            минимальный_запасLabel = new System.Windows.Forms.Label();
            типLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingNavigator)).BeginInit();
            this.материалыBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // наименованиеLabel
            // 
            наименованиеLabel.AutoSize = true;
            наименованиеLabel.Location = new System.Drawing.Point(12, 35);
            наименованиеLabel.Name = "наименованиеLabel";
            наименованиеLabel.Size = new System.Drawing.Size(86, 13);
            наименованиеLabel.TabIndex = 3;
            наименованиеLabel.Text = "Наименование:";
            // 
            // единица_измеренияLabel
            // 
            единица_измеренияLabel.AutoSize = true;
            единица_измеренияLabel.Location = new System.Drawing.Point(12, 87);
            единица_измеренияLabel.Name = "единица_измеренияLabel";
            единица_измеренияLabel.Size = new System.Drawing.Size(112, 13);
            единица_измеренияLabel.TabIndex = 7;
            единица_измеренияLabel.Text = "Единица измерения:";
            // 
            // стоимостьLabel
            // 
            стоимостьLabel.AutoSize = true;
            стоимостьLabel.Location = new System.Drawing.Point(12, 113);
            стоимостьLabel.Name = "стоимостьLabel";
            стоимостьLabel.Size = new System.Drawing.Size(65, 13);
            стоимостьLabel.TabIndex = 9;
            стоимостьLabel.Text = "Стоимость:";
            // 
            // количество_на_складеLabel
            // 
            количество_на_складеLabel.AutoSize = true;
            количество_на_складеLabel.Location = new System.Drawing.Point(12, 139);
            количество_на_складеLabel.Name = "количество_на_складеLabel";
            количество_на_складеLabel.Size = new System.Drawing.Size(123, 13);
            количество_на_складеLabel.TabIndex = 11;
            количество_на_складеLabel.Text = "Количество на складе:";
            // 
            // минимальный_запасLabel
            // 
            минимальный_запасLabel.AutoSize = true;
            минимальный_запасLabel.Location = new System.Drawing.Point(12, 165);
            минимальный_запасLabel.Name = "минимальный_запасLabel";
            минимальный_запасLabel.Size = new System.Drawing.Size(116, 13);
            минимальный_запасLabel.TabIndex = 13;
            минимальный_запасLabel.Text = "Минимальный запас:";
            // 
            // типLabel
            // 
            типLabel.AutoSize = true;
            типLabel.Location = new System.Drawing.Point(12, 61);
            типLabel.Name = "типLabel";
            типLabel.Size = new System.Drawing.Size(29, 13);
            типLabel.TabIndex = 14;
            типLabel.Text = "Тип:";
            // 
            // planetaDatabaseDataSet1
            // 
            this.planetaDatabaseDataSet1.DataSetName = "PlanetaDatabaseDataSet1";
            this.planetaDatabaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // материалыBindingSource
            // 
            this.материалыBindingSource.DataMember = "Материалы";
            this.материалыBindingSource.DataSource = this.planetaDatabaseDataSet1;
            // 
            // материалыTableAdapter
            // 
            this.материалыTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = PlanetaChistoti.PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Детали_заказаTableAdapter = null;
            this.tableAdapterManager.Детали_поставкиTableAdapter = null;
            this.tableAdapterManager.ЗаказыTableAdapter = null;
            this.tableAdapterManager.МатериалыTableAdapter = this.материалыTableAdapter;
            this.tableAdapterManager.ПартнерыTableAdapter = null;
            this.tableAdapterManager.ПоставкиTableAdapter = null;
            this.tableAdapterManager.ПоставщикиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.Услуги_МатериалыTableAdapter = null;
            this.tableAdapterManager.УслугиTableAdapter = null;
            // 
            // материалыBindingNavigator
            // 
            this.материалыBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.материалыBindingNavigator.BindingSource = this.материалыBindingSource;
            this.материалыBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.материалыBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.материалыBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.материалыBindingNavigatorSaveItem});
            this.материалыBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.материалыBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.материалыBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.материалыBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.материалыBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.материалыBindingNavigator.Name = "материалыBindingNavigator";
            this.материалыBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.материалыBindingNavigator.Size = new System.Drawing.Size(293, 25);
            this.материалыBindingNavigator.TabIndex = 0;
            this.материалыBindingNavigator.Text = "bindingNavigator1";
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
            // материалыBindingNavigatorSaveItem
            // 
            this.материалыBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.материалыBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("материалыBindingNavigatorSaveItem.Image")));
            this.материалыBindingNavigatorSaveItem.Name = "материалыBindingNavigatorSaveItem";
            this.материалыBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.материалыBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.материалыBindingNavigatorSaveItem.Click += new System.EventHandler(this.материалыBindingNavigatorSaveItem_Click);
            // 
            // наименованиеTextBox
            // 
            this.наименованиеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Наименование", true));
            this.наименованиеTextBox.Location = new System.Drawing.Point(141, 32);
            this.наименованиеTextBox.Name = "наименованиеTextBox";
            this.наименованиеTextBox.Size = new System.Drawing.Size(120, 20);
            this.наименованиеTextBox.TabIndex = 4;
            // 
            // единица_измеренияTextBox
            // 
            this.единица_измеренияTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Единица_измерения", true));
            this.единица_измеренияTextBox.Location = new System.Drawing.Point(141, 84);
            this.единица_измеренияTextBox.Name = "единица_измеренияTextBox";
            this.единица_измеренияTextBox.Size = new System.Drawing.Size(120, 20);
            this.единица_измеренияTextBox.TabIndex = 8;
            // 
            // стоимостьTextBox
            // 
            this.стоимостьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Стоимость", true));
            this.стоимостьTextBox.Location = new System.Drawing.Point(141, 110);
            this.стоимостьTextBox.Name = "стоимостьTextBox";
            this.стоимостьTextBox.Size = new System.Drawing.Size(120, 20);
            this.стоимостьTextBox.TabIndex = 10;
            // 
            // количество_на_складеTextBox
            // 
            this.количество_на_складеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Количество_на_складе", true));
            this.количество_на_складеTextBox.Location = new System.Drawing.Point(141, 136);
            this.количество_на_складеTextBox.Name = "количество_на_складеTextBox";
            this.количество_на_складеTextBox.Size = new System.Drawing.Size(120, 20);
            this.количество_на_складеTextBox.TabIndex = 12;
            // 
            // минимальный_запасTextBox
            // 
            this.минимальный_запасTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Минимальный_запас", true));
            this.минимальный_запасTextBox.Location = new System.Drawing.Point(141, 162);
            this.минимальный_запасTextBox.Name = "минимальный_запасTextBox";
            this.минимальный_запасTextBox.Size = new System.Drawing.Size(120, 20);
            this.минимальный_запасTextBox.TabIndex = 14;
            // 
            // типComboBox
            // 
            this.типComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.материалыBindingSource, "Тип", true));
            this.типComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.типComboBox.FormattingEnabled = true;
            this.типComboBox.Items.AddRange(new object[] {
            "Моющее средство",
            "Растворитель",
            "Отбеливатель",
            "Пакеты",
            "Теги-ярлыки"});
            this.типComboBox.Location = new System.Drawing.Point(141, 58);
            this.типComboBox.Name = "типComboBox";
            this.типComboBox.Size = new System.Drawing.Size(121, 21);
            this.типComboBox.TabIndex = 15;
            // 
            // matCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(293, 203);
            this.Controls.Add(типLabel);
            this.Controls.Add(this.типComboBox);
            this.Controls.Add(наименованиеLabel);
            this.Controls.Add(this.наименованиеTextBox);
            this.Controls.Add(единица_измеренияLabel);
            this.Controls.Add(this.единица_измеренияTextBox);
            this.Controls.Add(стоимостьLabel);
            this.Controls.Add(this.стоимостьTextBox);
            this.Controls.Add(количество_на_складеLabel);
            this.Controls.Add(this.количество_на_складеTextBox);
            this.Controls.Add(минимальный_запасLabel);
            this.Controls.Add(this.минимальный_запасTextBox);
            this.Controls.Add(this.материалыBindingNavigator);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "matCreate";
            this.Text = "Добавить материал";
            this.Load += new System.EventHandler(this.matCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.planetaDatabaseDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.материалыBindingNavigator)).EndInit();
            this.материалыBindingNavigator.ResumeLayout(false);
            this.материалыBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PlanetaDatabaseDataSet1 planetaDatabaseDataSet1;
        private System.Windows.Forms.BindingSource материалыBindingSource;
        private PlanetaDatabaseDataSet1TableAdapters.МатериалыTableAdapter материалыTableAdapter;
        private PlanetaDatabaseDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator материалыBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton материалыBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox наименованиеTextBox;
        private System.Windows.Forms.TextBox единица_измеренияTextBox;
        private System.Windows.Forms.TextBox стоимостьTextBox;
        private System.Windows.Forms.TextBox количество_на_складеTextBox;
        private System.Windows.Forms.TextBox минимальный_запасTextBox;
        private System.Windows.Forms.ComboBox типComboBox;
    }
}