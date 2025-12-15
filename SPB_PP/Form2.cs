using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Linq;

namespace SPB_PP
{
    public partial class Form2 : Form
    {
        private NpgsqlConnection connection;
        private string connectionString = "Host=localhost;Username=postgres;Password=18273645;Database=SPB";

        // Переводы/подписи статусов (пример)
        private Dictionary<string, string> statusTranslations = new Dictionary<string, string>
        {
            {"На_складе", "In Stock"},
            {"В_продаже", "On Sale"},
            {"Продан", "Sold"},
            {"Забронирован", "Reserved"},
            {"В_сервисе", "In Service"},
            {"Списан", "Written Off"},
            {"Резерв", "Reserve"},
            {"Тест-драйв", "Test Drive"},
            {"Все статусы", "All Statuses"}
        };

        public Form2()
        {
            this.FormClosing += new FormClosingEventHandler(FormClosingevent); // Обработчик закрытия формы

            InitializeComponent();
            InitializeDatabaseConnection();
            LoadFilterData();
            LoadAllCars(); // Загружаем все автомобили при старте
        }

        private void InitializeDatabaseConnection()
        {
            try
            {
                connection = new NpgsqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Закрываем текущую форму
            this.Hide();

            // Открываем форму авторизации
            Form1 loginForm = new Form1();
            loginForm.Show();
        }

        private void LoadFilterData()
        {
            // Загрузка типов кузова с добавлением "Все типы"
            cbType.Items.Clear();
            cbType.Items.Add(new KeyValuePair<int, string>(-1, "Все типы"));
            using (var cmd = new NpgsqlCommand("SELECT id_типа, название_типа FROM типы_кузова ORDER BY название_типа", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbType.Items.Add(new KeyValuePair<int, string>(reader.GetInt32(0), reader.GetString(1)));
                }
            }
            cbType.DisplayMember = "Value";
            cbType.ValueMember = "Key";
            cbType.SelectedIndex = 0;

            // Загрузка производителей с добавлением "Все производители"
            cbManufacturer.Items.Clear();
            cbManufacturer.Items.Add(new KeyValuePair<int, string>(-1, "Все производители"));
            using (var cmd = new NpgsqlCommand("SELECT id_производителя, название_бренда FROM производители ORDER BY название_бренда", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbManufacturer.Items.Add(new KeyValuePair<int, string>(reader.GetInt32(0), reader.GetString(1)));
                }
            }
            cbManufacturer.DisplayMember = "Value";
            cbManufacturer.ValueMember = "Key";
            cbManufacturer.SelectedIndex = 0;

            // Загрузка статусов авто с добавлением "Все статусы"
            cbStatusFilter.Items.Clear();
            cbStatusFilter.Items.Add("Все статусы");
            using (var cmd = new NpgsqlCommand("SELECT unnest(enum_range(NULL::статус_автомобиля))::text", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cbStatusFilter.Items.Add(reader.GetString(0));
                }
            }
            cbStatusFilter.SelectedIndex = 0;
        }

        private void LoadAllCars()
        {
            flowLayoutPanel1.Controls.Clear();
            lblStatusTitle.Text = "Все автомобили";

            string query = @"SELECT a.id_автомобиля, a.складской_номер, t.название_типа, 
                        p.название_бренда, mo.название_модели, a.vin,
                        a.год_выпуска, a.цвет, a.пробег, a.цена, a.дата_поступления, a.изображение,
                        a.текущий_статус::text, a.примечания
                    FROM автомобили a
                    JOIN типы_кузова t ON a.id_типа = t.id_типа
                    JOIN производители p ON a.id_производителя = p.id_производителя
                    JOIN модели mo ON a.id_модели = mo.id_модели
                    WHERE 1=1";

            if (cbType.SelectedItem != null && ((KeyValuePair<int, string>)cbType.SelectedItem).Key != -1)
            {
                query += " AND a.id_типа = @typeId";
            }

            if (cbManufacturer.SelectedItem != null && ((KeyValuePair<int, string>)cbManufacturer.SelectedItem).Key != -1)
            {
                query += " AND a.id_производителя = @manufacturerId";
            }

            if (cbStatusFilter.SelectedItem != null && cbStatusFilter.SelectedItem.ToString() != "Все статусы")
            {
                query += " AND a.текущий_статус = @status::статус_автомобиля";
            }

            // Сортировка по статусу, бренду, типу
            query += " ORDER BY a.текущий_статус, p.название_бренда, t.название_типа";

            List<Car> carList = new List<Car>();

            using (var cmd = new NpgsqlCommand(query, connection))
            {
                if (cbType.SelectedItem != null && ((KeyValuePair<int, string>)cbType.SelectedItem).Key != -1)
                {
                    var selectedType = (KeyValuePair<int, string>)cbType.SelectedItem;
                    cmd.Parameters.AddWithValue("@typeId", selectedType.Key);
                }

                if (cbManufacturer.SelectedItem != null && ((KeyValuePair<int, string>)cbManufacturer.SelectedItem).Key != -1)
                {
                    var selectedManufacturer = (KeyValuePair<int, string>)cbManufacturer.SelectedItem;
                    cmd.Parameters.AddWithValue("@manufacturerId", selectedManufacturer.Key);
                }

                if (cbStatusFilter.SelectedItem != null && cbStatusFilter.SelectedItem.ToString() != "Все статусы")
                {
                    cmd.Parameters.AddWithValue("@status", cbStatusFilter.SelectedItem.ToString());
                }

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var car = new Car
                        {
                            Id = reader.GetInt32(0),
                            StockNumber = reader.GetString(1),
                            BodyType = reader.GetString(2),
                            Manufacturer = reader.GetString(3),
                            Model = reader.GetString(4),
                            VIN = reader.GetString(5),
                            Year = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6),
                            Color = reader.IsDBNull(7) ? null : reader.GetString(7),
                            Mileage = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                            Price = reader.IsDBNull(9) ? (decimal?)null : reader.GetDecimal(9),
                            ArrivalDate = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
                            ImageData = reader.IsDBNull(11) ? null : (byte[])reader[11],
                            Status = reader.IsDBNull(12) ? null : reader.GetString(12),
                            Notes = reader.IsDBNull(13) ? null : reader.GetString(13)
                        };
                        carList.Add(car);
                    }
                }
            }

            // Сортируем по желаемому порядку статусов
            var sortedCars = carList.OrderBy(c =>
            {
                if (statusOrder.TryGetValue(c.Status, out int order))
                {
                    return order;
                }
                return int.MaxValue;
            }).ThenBy(c => c.Manufacturer).ThenBy(c => c.BodyType);

            // Добавляем карточки в flowLayoutPanel1
            foreach (var car in sortedCars)
            {
                // Здесь предполагается, что у вас либо есть CarCard, либо используйте старый EquipmentCard.
                // Если у вас класс называется EquipmentCard, замените ниже на EquipmentCard.
                var card = new CarCard(car); // <-- переименуйте/замените на ваш класс карточки
                card.EditClicked += Card_EditClicked;
                card.DeleteClicked += Card_DeleteClicked;
                card.SaleClicked += Card_SaleClicked;
                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void LoadCarsByStatus(string status)
        {
            if (status == "Все статусы")
            {
                LoadAllCars();
                return;
            }

            flowLayoutPanel1.Controls.Clear();
            lblStatusTitle.Text = statusTranslations.ContainsKey(status) ? statusTranslations[status] : status;

            string query = @"SELECT a.id_автомобиля, a.складской_номер, t.название_типа, 
                        p.название_бренда, mo.название_модели, a.vin,
                        a.год_выпуска, a.цвет, a.пробег, a.цена, a.дата_поступления, a.изображение,
                        a.текущий_статус::text, a.примечания
                    FROM автомобили a
                    JOIN типы_кузова t ON a.id_типа = t.id_типа
                    JOIN производители p ON a.id_производителя = p.id_производителя
                    JOIN модели mo ON a.id_модели = mo.id_модели
                    WHERE a.текущий_статус = @status::статус_автомобиля";

            if (cbType.SelectedItem != null && ((KeyValuePair<int, string>)cbType.SelectedItem).Key != -1)
            {
                query += " AND a.id_типа = @typeId";
            }

            if (cbManufacturer.SelectedItem != null && ((KeyValuePair<int, string>)cbManufacturer.SelectedItem).Key != -1)
            {
                query += " AND a.id_производителя = @manufacturerId";
            }

            query += " ORDER BY p.название_бренда, t.название_типа";

            using (var cmd = new NpgsqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@status", status);

                if (cbType.SelectedItem != null && ((KeyValuePair<int, string>)cbType.SelectedItem).Key != -1)
                {
                    var selectedType = (KeyValuePair<int, string>)cbType.SelectedItem;
                    cmd.Parameters.AddWithValue("@typeId", selectedType.Key);
                }

                if (cbManufacturer.SelectedItem != null && ((KeyValuePair<int, string>)cbManufacturer.SelectedItem).Key != -1)
                {
                    var selectedManufacturer = (KeyValuePair<int, string>)cbManufacturer.SelectedItem;
                    cmd.Parameters.AddWithValue("@manufacturerId", selectedManufacturer.Key);
                }

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var car = new Car
                        {
                            Id = reader.GetInt32(0),
                            StockNumber = reader.GetString(1),
                            BodyType = reader.GetString(2),
                            Manufacturer = reader.GetString(3),
                            Model = reader.GetString(4),
                            VIN = reader.GetString(5),
                            Year = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6),
                            Color = reader.IsDBNull(7) ? null : reader.GetString(7),
                            Mileage = reader.IsDBNull(8) ? (int?)null : reader.GetInt32(8),
                            Price = reader.IsDBNull(9) ? (decimal?)null : reader.GetDecimal(9),
                            ArrivalDate = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
                            ImageData = reader.IsDBNull(11) ? null : (byte[])reader[11],
                            Status = reader.IsDBNull(12) ? null : reader.GetString(12),
                            Notes = reader.IsDBNull(13) ? null : reader.GetString(13)
                        };

                        var card = new CarCard(car); // <-- замените при необходимости
                        card.EditClicked += Card_EditClicked;
                        card.DeleteClicked += Card_DeleteClicked;
                        card.SaleClicked += Card_SaleClicked;
                        flowLayoutPanel1.Controls.Add(card);
                    }
                }
            }
        }

        private void Card_SaleClicked(object sender, Car car)
        {
            var sellForm = new SellCarForm(car, connection);

            if (sellForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Продажа успешно оформлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadCars();
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (cbStatusFilter.SelectedItem != null)
            {
                if (cbStatusFilter.SelectedItem.ToString() == "Все статусы")
                {
                    LoadAllCars();
                }
                else
                {
                    LoadCarsByStatus(cbStatusFilter.SelectedItem.ToString());
                }
            }
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cbType.SelectedIndex = 0; // "Все типы"
            cbManufacturer.SelectedIndex = 0; // "Все производители"
            cbStatusFilter.SelectedIndex = 0; // "Все статусы"
            LoadAllCars();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            var editForm = new EditCarForm(null, connection);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                ReloadCars();
            }
        }


        private void Card_EditClicked(object sender, Car car)
        {
            var editForm = new EditCarForm(car, connection);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Если нажали "Оформить продажу"
                if (editForm.Tag?.ToString() == "SELL")
                {
                    SellCar(car);
                    return;
                }

                // Если нажали "Удалить"
                if (editForm.Tag?.ToString() == "DELETE")
                {
                    DeleteCar(car);
                    return;
                }

                // Обычное сохранение
                ReloadCars();
            }
        }

        private void ReloadCars()
        {
            if (cbStatusFilter.SelectedItem != null &&
                cbStatusFilter.SelectedItem.ToString() != "Все статусы")
                LoadCarsByStatus(cbStatusFilter.SelectedItem.ToString());
            else
                LoadAllCars();
        }

        private void DeleteCar(Car car)
        {
            Card_DeleteClicked(this, car);
        }

        private void SellCar(Car car)
        {
            var sellForm = new SellCarForm(car, connection);
            if (sellForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Автомобиль успешно продан!");
                ReloadCars();
            }
        }


        private void Card_DeleteClicked(object sender, Car car)
        {
            if (MessageBox.Show($"Вы уверены, что хотите удалить автомобиль {car.StockNumber} (VIN {car.VIN})?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Удаляем связанные записи (история статусов, техобслуживание, фото и т.д.)
                        using (var cmd = new NpgsqlCommand("DELETE FROM история_статусов_авто WHERE id_автомобиля = @id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", car.Id);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new NpgsqlCommand("DELETE FROM техобслуживание_авто WHERE id_автомобиля = @id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", car.Id);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new NpgsqlCommand("DELETE FROM фото_автомобиля WHERE id_автомобиля = @id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", car.Id);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new NpgsqlCommand("DELETE FROM бронирования WHERE id_автомобиля = @id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", car.Id);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new NpgsqlCommand("DELETE FROM продажи WHERE id_автомобиля = @id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", car.Id);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new NpgsqlCommand("DELETE FROM автомобили WHERE id_автомобиля = @id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", car.Id);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        if (cbStatusFilter.SelectedItem != null && cbStatusFilter.SelectedItem.ToString() != "Все статусы")
                            LoadCarsByStatus(cbStatusFilter.SelectedItem.ToString());
                        else
                            LoadAllCars();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            connection?.Close();
        }

        private void btnExportToExcel_Click_1(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.Title = "Сохранить файл Excel";
                saveFileDialog.FileName = "Автомобили_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Создаем новую книгу Excel
                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    excelApp.Workbooks.Add();

                    // Получаем активный лист
                    Microsoft.Office.Interop.Excel._Worksheet worksheet = excelApp.ActiveSheet;

                    // Заголовки столбцов
                    worksheet.Cells[1, 1] = "Складской номер";
                    worksheet.Cells[1, 2] = "Тип кузова";
                    worksheet.Cells[1, 3] = "Производитель";
                    worksheet.Cells[1, 4] = "Модель";
                    worksheet.Cells[1, 5] = "VIN";
                    worksheet.Cells[1, 6] = "Год";
                    worksheet.Cells[1, 7] = "Цвет";
                    worksheet.Cells[1, 8] = "Пробег";
                    worksheet.Cells[1, 9] = "Цена";
                    worksheet.Cells[1, 10] = "Дата поступления";
                    worksheet.Cells[1, 11] = "Статус";

                    // Форматируем заголовки
                    Microsoft.Office.Interop.Excel.Range headerRange = worksheet.Range["A1:K1"];
                    headerRange.Font.Bold = true;
                    headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);

                    // Получаем данные из базы
                    string query = @"SELECT a.складской_номер, t.название_типа, 
                            p.название_бренда, mo.название_модели, a.vin,
                            a.год_выпуска, a.цвет, a.пробег, a.цена, a.дата_поступления, a.текущий_статус::text
                            FROM автомобили a
                            JOIN типы_кузова t ON a.id_типа = t.id_типа
                            JOIN производители p ON a.id_производителя = p.id_производителя
                            JOIN модели mo ON a.id_модели = mo.id_модели
                            ORDER BY p.название_бренда, t.название_типа";

                    using (var cmd = new NpgsqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        int row = 2;
                        while (reader.Read())
                        {
                            worksheet.Cells[row, 1] = reader.GetString(0);
                            worksheet.Cells[row, 2] = reader.GetString(1);
                            worksheet.Cells[row, 3] = reader.GetString(2);
                            worksheet.Cells[row, 4] = reader.GetString(3);
                            worksheet.Cells[row, 5] = reader.GetString(4);
                            worksheet.Cells[row, 6] = reader.IsDBNull(5) ? "" : reader.GetInt32(5).ToString();
                            worksheet.Cells[row, 7] = reader.IsDBNull(6) ? "" : reader.GetString(6);
                            worksheet.Cells[row, 8] = reader.IsDBNull(7) ? "" : reader.GetInt32(7).ToString();
                            worksheet.Cells[row, 9] = reader.IsDBNull(8) ? "" : reader.GetDecimal(8).ToString();
                            worksheet.Cells[row, 10] = reader.IsDBNull(9) ? "" : reader.GetDateTime(9).ToString("dd.MM.yyyy");
                            worksheet.Cells[row, 11] = reader.IsDBNull(10) ? "" : reader.GetString(10);
                            row++;
                        }
                    }

                    // Автонастройка ширины столбцов
                    worksheet.Columns.AutoFit();

                    // Сохраняем файл
                    worksheet.SaveAs(saveFileDialog.FileName);
                    excelApp.Quit();

                    MessageBox.Show("Данные успешно экспортированы в Excel", "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Dictionary<string, int> statusOrder = new Dictionary<string, int>
        {
            {"На_складе", 1},
            {"В_продаже", 2},
            {"Резерв", 3},
            {"Забронирован", 4},
            {"Тест-драйв", 5},
            {"В_сервисе", 6},
            {"Продан", 7},
            {"Списан", 8}
        };

        // Обработчик закрытия формы
        private void FormClosingevent(object sender, FormClosingEventArgs e)
        {
            // Если форма закрывается не по кнопке "Выйти", завершаем приложение
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("Вы уверены, что хотите выйти из приложения?",
                    "Подтверждение выхода",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

    }

    // Модель данных автомобиля (для отображения в UI)
    public class Car
    {
        public int Id { get; set; }
        public string StockNumber { get; set; } // складской_номер
        public string VIN { get; set; }
        public string BodyType { get; set; } // название_типа
        public string Manufacturer { get; set; } // название_бренда
        public string Model { get; set; } // модель
        public int? Year { get; set; }
        public string Color { get; set; }
        public int? Mileage { get; set; }
        public decimal? Price { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public byte[] ImageData { get; set; }
        public string Status { get; set; } // текущий_статус
        public string Notes { get; set; }
    }
}
