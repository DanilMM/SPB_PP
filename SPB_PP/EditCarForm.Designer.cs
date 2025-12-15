namespace SPB_PP
{
    partial class EditCarForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditCarForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnSellCar = new System.Windows.Forms.Button();
            this.btnDeleteCar = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.labelNotes = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.dtpArrivalDate = new System.Windows.Forms.DateTimePicker();
            this.labelArrival = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.labelPrice = new System.Windows.Forms.Label();
            this.txtMileage = new System.Windows.Forms.TextBox();
            this.labelMileage = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.labelColor = new System.Windows.Forms.Label();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.labelYear = new System.Windows.Forms.Label();
            this.cbModel = new System.Windows.Forms.ComboBox();
            this.labelModel = new System.Windows.Forms.Label();
            this.cbManufacturer = new System.Windows.Forms.ComboBox();
            this.labelManufacturer = new System.Windows.Forms.Label();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.labelType = new System.Windows.Forms.Label();
            this.txtVIN = new System.Windows.Forms.TextBox();
            this.labelVIN = new System.Windows.Forms.Label();
            this.txtStockNumber = new System.Windows.Forms.TextBox();
            this.labelStock = new System.Windows.Forms.Label();
            this.btnUploadImage = new System.Windows.Forms.Button();
            this.pbImage = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panel1.Controls.Add(this.lblFormTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(700, 50);
            this.panel1.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblFormTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(700, 50);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Редактирование автомобиля";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panel2.Controls.Add(this.btnSellCar);
            this.panel2.Controls.Add(this.btnDeleteCar);
            this.panel2.Controls.Add(this.btnCancel);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.txtNotes);
            this.panel2.Controls.Add(this.labelNotes);
            this.panel2.Controls.Add(this.cbStatus);
            this.panel2.Controls.Add(this.labelStatus);
            this.panel2.Controls.Add(this.dtpArrivalDate);
            this.panel2.Controls.Add(this.labelArrival);
            this.panel2.Controls.Add(this.txtPrice);
            this.panel2.Controls.Add(this.labelPrice);
            this.panel2.Controls.Add(this.txtMileage);
            this.panel2.Controls.Add(this.labelMileage);
            this.panel2.Controls.Add(this.txtColor);
            this.panel2.Controls.Add(this.labelColor);
            this.panel2.Controls.Add(this.txtYear);
            this.panel2.Controls.Add(this.labelYear);
            this.panel2.Controls.Add(this.cbModel);
            this.panel2.Controls.Add(this.labelModel);
            this.panel2.Controls.Add(this.cbManufacturer);
            this.panel2.Controls.Add(this.labelManufacturer);
            this.panel2.Controls.Add(this.cbType);
            this.panel2.Controls.Add(this.labelType);
            this.panel2.Controls.Add(this.txtVIN);
            this.panel2.Controls.Add(this.labelVIN);
            this.panel2.Controls.Add(this.txtStockNumber);
            this.panel2.Controls.Add(this.labelStock);
            this.panel2.Controls.Add(this.btnUploadImage);
            this.panel2.Controls.Add(this.pbImage);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 50);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(20);
            this.panel2.Size = new System.Drawing.Size(700, 430);
            this.panel2.TabIndex = 1;
            // 
            // btnSellCar
            // 
            this.btnSellCar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(180)))), ((int)(((byte)(80)))));
            this.btnSellCar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSellCar.ForeColor = System.Drawing.Color.White;
            this.btnSellCar.Location = new System.Drawing.Point(240, 375);
            this.btnSellCar.Name = "btnSellCar";
            this.btnSellCar.Size = new System.Drawing.Size(200, 35);
            this.btnSellCar.TabIndex = 30;
            this.btnSellCar.Text = "Оформить продажу";
            this.btnSellCar.UseVisualStyleBackColor = false;
            this.btnSellCar.Click += new System.EventHandler(this.btnSellCar_Click);
            // 
            // btnDeleteCar
            // 
            this.btnDeleteCar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDeleteCar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCar.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCar.Location = new System.Drawing.Point(240, 330);
            this.btnDeleteCar.Name = "btnDeleteCar";
            this.btnDeleteCar.Size = new System.Drawing.Size(200, 35);
            this.btnDeleteCar.TabIndex = 29;
            this.btnDeleteCar.Text = "Удалить автомобиль";
            this.btnDeleteCar.UseVisualStyleBackColor = false;
            this.btnDeleteCar.Click += new System.EventHandler(this.btnDeleteCar_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(570, 330);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 28;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(460, 330);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 27;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Location = new System.Drawing.Point(20, 245);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(200, 135);
            this.txtNotes.TabIndex = 26;
            // 
            // labelNotes
            // 
            this.labelNotes.ForeColor = System.Drawing.Color.White;
            this.labelNotes.Location = new System.Drawing.Point(20, 225);
            this.labelNotes.Name = "labelNotes";
            this.labelNotes.Size = new System.Drawing.Size(200, 23);
            this.labelNotes.TabIndex = 25;
            this.labelNotes.Text = "Примечания";
            // 
            // cbStatus
            // 
            this.cbStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbStatus.Location = new System.Drawing.Point(500, 260);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(120, 25);
            this.cbStatus.TabIndex = 24;
            // 
            // labelStatus
            // 
            this.labelStatus.ForeColor = System.Drawing.Color.White;
            this.labelStatus.Location = new System.Drawing.Point(500, 240);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(120, 23);
            this.labelStatus.TabIndex = 23;
            this.labelStatus.Text = "Статус *";
            // 
            // dtpArrivalDate
            // 
            this.dtpArrivalDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.dtpArrivalDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpArrivalDate.Location = new System.Drawing.Point(370, 260);
            this.dtpArrivalDate.Name = "dtpArrivalDate";
            this.dtpArrivalDate.Size = new System.Drawing.Size(120, 25);
            this.dtpArrivalDate.TabIndex = 22;
            // 
            // labelArrival
            // 
            this.labelArrival.ForeColor = System.Drawing.Color.White;
            this.labelArrival.Location = new System.Drawing.Point(370, 240);
            this.labelArrival.Name = "labelArrival";
            this.labelArrival.Size = new System.Drawing.Size(120, 23);
            this.labelArrival.TabIndex = 21;
            this.labelArrival.Text = "Дата поступления";
            // 
            // txtPrice
            // 
            this.txtPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrice.Location = new System.Drawing.Point(240, 260);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(120, 25);
            this.txtPrice.TabIndex = 20;
            // 
            // labelPrice
            // 
            this.labelPrice.ForeColor = System.Drawing.Color.White;
            this.labelPrice.Location = new System.Drawing.Point(240, 240);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(120, 23);
            this.labelPrice.TabIndex = 19;
            this.labelPrice.Text = "Цена *";
            // 
            // txtMileage
            // 
            this.txtMileage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtMileage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMileage.Location = new System.Drawing.Point(460, 205);
            this.txtMileage.Name = "txtMileage";
            this.txtMileage.Size = new System.Drawing.Size(120, 25);
            this.txtMileage.TabIndex = 18;
            // 
            // labelMileage
            // 
            this.labelMileage.ForeColor = System.Drawing.Color.White;
            this.labelMileage.Location = new System.Drawing.Point(460, 185);
            this.labelMileage.Name = "labelMileage";
            this.labelMileage.Size = new System.Drawing.Size(120, 23);
            this.labelMileage.TabIndex = 17;
            this.labelMileage.Text = "Пробег";
            // 
            // txtColor
            // 
            this.txtColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtColor.Location = new System.Drawing.Point(330, 205);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(110, 25);
            this.txtColor.TabIndex = 16;
            // 
            // labelColor
            // 
            this.labelColor.ForeColor = System.Drawing.Color.White;
            this.labelColor.Location = new System.Drawing.Point(330, 185);
            this.labelColor.Name = "labelColor";
            this.labelColor.Size = new System.Drawing.Size(100, 23);
            this.labelColor.TabIndex = 15;
            this.labelColor.Text = "Цвет";
            // 
            // txtYear
            // 
            this.txtYear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYear.Location = new System.Drawing.Point(240, 205);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(80, 25);
            this.txtYear.TabIndex = 14;
            // 
            // labelYear
            // 
            this.labelYear.ForeColor = System.Drawing.Color.White;
            this.labelYear.Location = new System.Drawing.Point(240, 185);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(80, 23);
            this.labelYear.TabIndex = 13;
            this.labelYear.Text = "Год выпуска";
            // 
            // cbModel
            // 
            this.cbModel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.cbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbModel.Location = new System.Drawing.Point(240, 150);
            this.cbModel.Name = "cbModel";
            this.cbModel.Size = new System.Drawing.Size(200, 25);
            this.cbModel.TabIndex = 12;
            // 
            // labelModel
            // 
            this.labelModel.ForeColor = System.Drawing.Color.White;
            this.labelModel.Location = new System.Drawing.Point(240, 130);
            this.labelModel.Name = "labelModel";
            this.labelModel.Size = new System.Drawing.Size(200, 23);
            this.labelModel.TabIndex = 11;
            this.labelModel.Text = "Модель *";
            // 
            // cbManufacturer
            // 
            this.cbManufacturer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.cbManufacturer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbManufacturer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbManufacturer.Location = new System.Drawing.Point(460, 95);
            this.cbManufacturer.Name = "cbManufacturer";
            this.cbManufacturer.Size = new System.Drawing.Size(200, 25);
            this.cbManufacturer.TabIndex = 10;
            // 
            // labelManufacturer
            // 
            this.labelManufacturer.ForeColor = System.Drawing.Color.White;
            this.labelManufacturer.Location = new System.Drawing.Point(460, 75);
            this.labelManufacturer.Name = "labelManufacturer";
            this.labelManufacturer.Size = new System.Drawing.Size(200, 23);
            this.labelManufacturer.TabIndex = 9;
            this.labelManufacturer.Text = "Производитель *";
            // 
            // cbType
            // 
            this.cbType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.cbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbType.Location = new System.Drawing.Point(240, 95);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(200, 25);
            this.cbType.TabIndex = 8;
            // 
            // labelType
            // 
            this.labelType.ForeColor = System.Drawing.Color.White;
            this.labelType.Location = new System.Drawing.Point(240, 75);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(200, 23);
            this.labelType.TabIndex = 7;
            this.labelType.Text = "Тип кузова *";
            // 
            // txtVIN
            // 
            this.txtVIN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtVIN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVIN.Location = new System.Drawing.Point(460, 40);
            this.txtVIN.Name = "txtVIN";
            this.txtVIN.Size = new System.Drawing.Size(200, 25);
            this.txtVIN.TabIndex = 6;
            // 
            // labelVIN
            // 
            this.labelVIN.ForeColor = System.Drawing.Color.White;
            this.labelVIN.Location = new System.Drawing.Point(460, 20);
            this.labelVIN.Name = "labelVIN";
            this.labelVIN.Size = new System.Drawing.Size(200, 23);
            this.labelVIN.TabIndex = 5;
            this.labelVIN.Text = "VIN *";
            // 
            // txtStockNumber
            // 
            this.txtStockNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtStockNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStockNumber.Location = new System.Drawing.Point(240, 40);
            this.txtStockNumber.Name = "txtStockNumber";
            this.txtStockNumber.ReadOnly = true;
            this.txtStockNumber.Size = new System.Drawing.Size(200, 25);
            this.txtStockNumber.TabIndex = 4;
            // 
            // labelStock
            // 
            this.labelStock.ForeColor = System.Drawing.Color.White;
            this.labelStock.Location = new System.Drawing.Point(240, 20);
            this.labelStock.Name = "labelStock";
            this.labelStock.Size = new System.Drawing.Size(200, 23);
            this.labelStock.TabIndex = 3;
            this.labelStock.Text = "Складской номер";
            // 
            // btnUploadImage
            // 
            this.btnUploadImage.BackColor = System.Drawing.Color.White;
            this.btnUploadImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadImage.ForeColor = System.Drawing.Color.Black;
            this.btnUploadImage.Location = new System.Drawing.Point(20, 180);
            this.btnUploadImage.Name = "btnUploadImage";
            this.btnUploadImage.Size = new System.Drawing.Size(200, 35);
            this.btnUploadImage.TabIndex = 2;
            this.btnUploadImage.Text = "Загрузить изображение";
            this.btnUploadImage.UseVisualStyleBackColor = false;
            this.btnUploadImage.Click += new System.EventHandler(this.btnUploadImage_Click);
            // 
            // pbImage
            // 
            this.pbImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.pbImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbImage.Location = new System.Drawing.Point(20, 20);
            this.pbImage.Name = "pbImage";
            this.pbImage.Size = new System.Drawing.Size(200, 150);
            this.pbImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImage.TabIndex = 1;
            this.pbImage.TabStop = false;
            // 
            // EditCarForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(700, 480);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditCarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактирование автомобиля";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pbImage;
        private System.Windows.Forms.Button btnUploadImage;
        private System.Windows.Forms.Label labelStock;
        private System.Windows.Forms.TextBox txtStockNumber;
        private System.Windows.Forms.Label labelVIN;
        private System.Windows.Forms.TextBox txtVIN;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.ComboBox cbType;
        private System.Windows.Forms.Label labelManufacturer;
        private System.Windows.Forms.ComboBox cbManufacturer;
        private System.Windows.Forms.Label labelModel;
        private System.Windows.Forms.ComboBox cbModel;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label labelColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Label labelMileage;
        private System.Windows.Forms.TextBox txtMileage;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label labelArrival;
        private System.Windows.Forms.DateTimePicker dtpArrivalDate;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label labelNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnDeleteCar;
        private System.Windows.Forms.Button btnSellCar;
    }
}