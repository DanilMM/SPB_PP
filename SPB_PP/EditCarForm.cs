using Npgsql;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SPB_PP
{
    public partial class EditCarForm : Form
    {
        private Car _car;
        private NpgsqlConnection _connection;
        private bool _isNew = false;

        public EditCarForm(Car car, NpgsqlConnection connection)
        {
            InitializeComponent();
            _car = car ?? new Car();
            _connection = connection;
            _isNew = car == null;

            InitializeForm();
        }

        private void InitializeForm()
        {
            // Типы кузова
            cbType.Items.Clear();
            using (var cmd = new NpgsqlCommand("SELECT id_типа, название_типа FROM типы_кузова ORDER BY название_типа", _connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbType.Items.Add(new KeyValuePair<int, string>(reader.GetInt32(0), reader.GetString(1)));
                }
            }
            cbType.DisplayMember = "Value";
            cbType.ValueMember = "Key";

            // Производители
            cbManufacturer.Items.Clear();
            using (var cmd = new NpgsqlCommand("SELECT id_производителя, название_бренда FROM производители ORDER BY название_бренда", _connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbManufacturer.Items.Add(new KeyValuePair<int, string>(reader.GetInt32(0), reader.GetString(1)));
                }
            }
            cbManufacturer.DisplayMember = "Value";
            cbManufacturer.ValueMember = "Key";

            LoadModels(null);

            // Статусы
            cbStatus.Items.Clear();
            using (var cmd = new NpgsqlCommand("SELECT unnest(enum_range(NULL::статус_автомобиля))::text", _connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbStatus.Items.Add(reader.GetString(0));
                }
            }

            if (!_isNew)
            {
                this.Text = "Редактирование автомобиля";
                lblFormTitle.Text = "Редактирование автомобиля";

                txtStockNumber.Text = _car.StockNumber ?? "";
                txtVIN.Text = _car.VIN ?? "";

                foreach (KeyValuePair<int, string> item in cbType.Items)
                {
                    if (item.Value == _car.BodyType)
                    {
                        cbType.SelectedItem = item;
                        break;
                    }
                }

                foreach (KeyValuePair<int, string> item in cbManufacturer.Items)
                {
                    if (item.Value == _car.Manufacturer)
                    {
                        cbManufacturer.SelectedItem = item;
                        break;
                    }
                }

                if (cbManufacturer.SelectedItem != null)
                {
                    var sel = (KeyValuePair<int, string>)cbManufacturer.SelectedItem;
                    LoadModels(sel.Key);
                    foreach (KeyValuePair<int, string> m in cbModel.Items)
                    {
                        if (m.Value == _car.Model)
                        {
                            cbModel.SelectedItem = m;
                            break;
                        }
                    }
                }

                txtYear.Text = _car.Year?.ToString() ?? "";
                txtColor.Text = _car.Color ?? "";
                txtMileage.Text = _car.Mileage?.ToString() ?? "";
                txtPrice.Text = _car.Price?.ToString() ?? "";
                dtpArrivalDate.Value = _car.ArrivalDate ?? DateTime.Now;
                cbStatus.SelectedItem = _car.Status;
                txtNotes.Text = _car.Notes ?? "";

                if (_car.ImageData != null && _car.ImageData.Length > 0)
                {
                    using (var ms = new MemoryStream(_car.ImageData))
                    {
                        pbImage.Image = (Image)Image.FromStream(ms).Clone();
                    }
                }
                else
                {
                    pbImage.Image = Properties.Resources.no_image;
                }
            }
            else
            {
                this.Text = "Добавление нового автомобиля";
                lblFormTitle.Text = "Добавление нового автомобиля";
                dtpArrivalDate.Value = DateTime.Now;
                pbImage.Image = Properties.Resources.no_image;
            }

            cbManufacturer.SelectedIndexChanged += CbManufacturer_SelectedIndexChanged;
        }

        private void LoadModels(int? manufacturerId)
        {
            cbModel.Items.Clear();
            string sql;
            if (manufacturerId.HasValue)
                sql = "SELECT id_модели, название_модели FROM модели WHERE id_производителя = @mId ORDER BY название_модели";
            else
                sql = "SELECT id_модели, название_модели FROM модели ORDER BY название_модели";

            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                if (manufacturerId.HasValue)
                    cmd.Parameters.AddWithValue("@mId", manufacturerId.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cbModel.Items.Add(new KeyValuePair<int, string>(reader.GetInt32(0), reader.GetString(1)));
                    }
                }
            }
            cbModel.DisplayMember = "Value";
            cbModel.ValueMember = "Key";
            if (cbModel.Items.Count > 0)
                cbModel.SelectedIndex = 0;
        }

        private void CbManufacturer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbManufacturer.SelectedItem != null)
            {
                var sel = (KeyValuePair<int, string>)cbManufacturer.SelectedItem;
                LoadModels(sel.Key);
            }
        }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.bmp;*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Читаем байты файла (не используем Image.FromFile)
                        byte[] bytes = File.ReadAllBytes(ofd.FileName);
                        _car.ImageData = bytes;
                        using (var ms = new MemoryStream(bytes))
                        {
                            pbImage.Image = (Image)Image.FromStream(ms).Clone();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось загрузить изображение: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (cbType.SelectedItem == null || cbManufacturer.SelectedItem == null || cbModel.SelectedItem == null || string.IsNullOrWhiteSpace(txtVIN.Text) || cbStatus.SelectedItem == null || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля: VIN, марка, модель, тип кузова, статус и цена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var selectedType = (KeyValuePair<int, string>)cbType.SelectedItem;
                var selectedManufacturer = (KeyValuePair<int, string>)cbManufacturer.SelectedItem;
                var selectedModel = (KeyValuePair<int, string>)cbModel.SelectedItem;
                var status = cbStatus.SelectedItem.ToString();

                byte[] imageData = _car.ImageData; // уже безопасно в памяти

                int? year = null;
                if (int.TryParse(txtYear.Text.Trim(), out int tmpYear)) year = tmpYear;
                int? mileage = null;
                if (int.TryParse(txtMileage.Text.Trim(), out int tmpMileage)) mileage = tmpMileage;
                if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
                {
                    MessageBox.Show("Неверный формат цены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_isNew)
                {
                    using (var cmd = new NpgsqlCommand(
                        "INSERT INTO автомобили (vin, id_модели, id_производителя, id_типа, год_выпуска, цвет, пробег, цена, дата_поступления, изображение, текущий_статус, примечания, создано_пользователем) " +
                        "VALUES (@vin, @modelId, @manufacturerId, @typeId, @year, @color, @mileage, @price, @arrival, @image, @status::статус_автомобиля, @notes, 1) " +
                        "RETURNING id_автомобиля, складской_номер", _connection))
                    {
                        cmd.Parameters.AddWithValue("@vin", txtVIN.Text.Trim());
                        cmd.Parameters.AddWithValue("@modelId", selectedModel.Key);
                        cmd.Parameters.AddWithValue("@manufacturerId", selectedManufacturer.Key);
                        cmd.Parameters.AddWithValue("@typeId", selectedType.Key);
                        cmd.Parameters.AddWithValue("@year", (object)year ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@color", string.IsNullOrWhiteSpace(txtColor.Text) ? (object)DBNull.Value : txtColor.Text.Trim());
                        cmd.Parameters.AddWithValue("@mileage", (object)mileage ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@arrival", dtpArrivalDate.Value.Date);
                        cmd.Parameters.AddWithValue("@image", imageData ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _car.Id = reader.GetInt32(0);
                                _car.StockNumber = reader.IsDBNull(1) ? null : reader.GetString(1);
                                txtStockNumber.Text = _car.StockNumber;
                            }
                        }
                    }
                }
                else
                {
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE автомобили SET vin = @vin, id_модели = @modelId, id_производителя = @manufacturerId, id_типа = @typeId, " +
                        "год_выпуска = @year, цвет = @color, пробег = @mileage, цена = @price, дата_поступления = @arrival, изображение = @image, текущий_статус = @status::статус_автомобиля, примечания = @notes " +
                        "WHERE id_автомобиля = @id", _connection))
                    {
                        cmd.Parameters.AddWithValue("@vin", txtVIN.Text.Trim());
                        cmd.Parameters.AddWithValue("@modelId", selectedModel.Key);
                        cmd.Parameters.AddWithValue("@manufacturerId", selectedManufacturer.Key);
                        cmd.Parameters.AddWithValue("@typeId", selectedType.Key);
                        cmd.Parameters.AddWithValue("@year", (object)year ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@color", string.IsNullOrWhiteSpace(txtColor.Text) ? (object)DBNull.Value : txtColor.Text.Trim());
                        cmd.Parameters.AddWithValue("@mileage", (object)mileage ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@arrival", dtpArrivalDate.Value.Date);
                        cmd.Parameters.AddWithValue("@image", imageData ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", _car.Id);

                        cmd.ExecuteNonQuery();
                    }
                }

                // обновляем локальную модель
                _car.VIN = txtVIN.Text.Trim();
                _car.BodyType = selectedType.Value;
                _car.Manufacturer = selectedManufacturer.Value;
                _car.Model = selectedModel.Value;
                _car.Year = year;
                _car.Color = string.IsNullOrWhiteSpace(txtColor.Text) ? null : txtColor.Text.Trim();
                _car.Mileage = mileage;
                _car.Price = price;
                _car.ArrivalDate = dtpArrivalDate.Value.Date;
                _car.ImageData = imageData;
                _car.Status = status;
                _car.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении автомобиля: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnDeleteCar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить автомобиль?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Передаёшь событие наружу или вызываешь удаление здесь
                this.Tag = "DELETE";
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnSellCar_Click(object sender, EventArgs e)
        {
            // Отмечаем, что нужно оформить продажу
            this.Tag = "SELL";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
