using Npgsql;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SPB_PP
{
    public partial class SellCarForm : Form
    {
        private Car _car;
        private NpgsqlConnection _connection;

        public SellCarForm(Car car, NpgsqlConnection connection)
        {
            InitializeComponent();
            _car = car;
            _connection = connection;

            lblCarInfo.Text = $"{_car.Manufacturer} {_car.Model} ({_car.StockNumber ?? _car.VIN})";
            tbPrice.Text = _car.Price?.ToString() ?? "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидируем
            if (string.IsNullOrWhiteSpace(tbFirstName.Text) || string.IsNullOrWhiteSpace(tbLastName.Text) || string.IsNullOrWhiteSpace(tbPhone.Text) || string.IsNullOrWhiteSpace(tbPrice.Text))
            {
                MessageBox.Show("Заполните ФИО, телефон и цену продажи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(tbPrice.Text.Trim(), out decimal salePrice))
            {
                MessageBox.Show("Неверная цена продажи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var tran = _connection.BeginTransaction())
            {
                try
                {
                    int buyerId = 0;
                    // Вставляем покупателя
                    using (var cmd = new NpgsqlCommand(
                        "INSERT INTO покупатели (фамилия, имя, отчество, номер_телефона, электронная_почта, документ) " +
                        "VALUES (@last, @first, @middle, @phone, @email, @doc) RETURNING id_покупателя", _connection, tran))
                    {
                        cmd.Parameters.AddWithValue("@last", tbLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@first", tbFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@middle", string.IsNullOrWhiteSpace(tbMiddleName.Text) ? (object)DBNull.Value : tbMiddleName.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", tbPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(tbEmail.Text) ? (object)DBNull.Value : tbEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@doc", string.IsNullOrWhiteSpace(tbDocument.Text) ? (object)DBNull.Value : tbDocument.Text.Trim());

                        buyerId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Вставляем продажу
                    using (var cmd = new NpgsqlCommand(
                        "INSERT INTO продажи (id_автомобиля, id_покупателя, сумма, продано_пользователем, способ_оплаты, примечания) " +
                        "VALUES (@carId, @buyerId, @sum, @seller, @payMethod, @notes)", _connection, tran))
                    {
                        cmd.Parameters.AddWithValue("@carId", _car.Id);
                        cmd.Parameters.AddWithValue("@buyerId", buyerId);
                        cmd.Parameters.AddWithValue("@sum", salePrice);
                        cmd.Parameters.AddWithValue("@seller", 1); // текущий пользователь (замени при необходимости)
                        cmd.Parameters.AddWithValue("@payMethod", string.IsNullOrWhiteSpace(cbPaymentMethod.Text) ? (object)DBNull.Value : cbPaymentMethod.Text.Trim());
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(tbNotes.Text) ? (object)DBNull.Value : tbNotes.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    // Обновляем статус автомобиля
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE автомобили SET текущий_статус = 'Продан'::статус_автомобиля WHERE id_автомобиля = @id", _connection, tran))
                    {
                        cmd.Parameters.AddWithValue("@id", _car.Id);
                        cmd.ExecuteNonQuery();
                    }

                    // Генерируем чек
                    bool receiptGenerated = GenerateReceipt(
                        _car,
                        tbLastName.Text.Trim(),
                        tbFirstName.Text.Trim(),
                        tbMiddleName.Text.Trim(),
                        tbPhone.Text.Trim(),
                        salePrice,
                        cbPaymentMethod.Text.Trim(),
                        tbNotes.Text.Trim()
                    );

                    tran.Commit();

                    if (receiptGenerated)
                    {
                        MessageBox.Show("Продажа успешно оформлена и чек создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Продажа оформлена, но не удалось создать чек.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show($"Ошибка оформления продажи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool GenerateReceipt(Car car, string customerLastName, string customerFirstName,
            string customerMiddleName, string customerPhone, decimal salePrice, string paymentMethod,
            string notes)
        {
            try
            {
                // Путь для сохранения чеков - папка "Чеки" в директории приложения
                string appDirectory = Application.StartupPath;
                string savePath = Path.Combine(appDirectory, "Чеки_продаж");

                // Создаем папку если не существует
                if (!Directory.Exists(savePath))
                {
                    Directory.CreateDirectory(savePath);
                }

                // Генерируем имя файла
                string fileName = $"Чек_{car.StockNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string fullPath = Path.Combine(savePath, fileName);

                // Создаем содержимое чека
                StringBuilder receipt = new StringBuilder();
                receipt.AppendLine("=============================================");
                receipt.AppendLine("           АВТОСАЛОН 'AUTOCAR'");
                receipt.AppendLine("              ЧЕК ПРОДАЖИ АВТО");
                receipt.AppendLine("=============================================");
                receipt.AppendLine($"Дата: {DateTime.Now:dd.MM.yyyy}");
                receipt.AppendLine($"Время: {DateTime.Now:HH:mm:ss}");
                receipt.AppendLine();
                receipt.AppendLine("=== ИНФОРМАЦИЯ О АВТОМОБИЛЕ ===");
                receipt.AppendLine($"Складской номер: {car.StockNumber}");
                receipt.AppendLine($"VIN: {car.VIN}");
                receipt.AppendLine($"Марка: {car.Manufacturer}");
                receipt.AppendLine($"Модель: {car.Model}");
                receipt.AppendLine($"Тип кузова: {car.BodyType}");
                receipt.AppendLine($"Год выпуска: {car.Year}");
                receipt.AppendLine($"Цвет: {car.Color}");
                receipt.AppendLine($"Пробег: {car.Mileage} км");
                receipt.AppendLine($"Дата поступления: {car.ArrivalDate:dd.MM.yyyy}");
                receipt.AppendLine();
                receipt.AppendLine("=== ИНФОРМАЦИЯ О ПОКУПАТЕЛЕ ===");
                receipt.AppendLine($"Фамилия: {customerLastName}");
                receipt.AppendLine($"Имя: {customerFirstName}");
                receipt.AppendLine($"Отчество: {customerMiddleName}");
                receipt.AppendLine($"Телефон: {customerPhone}");
                receipt.AppendLine();
                receipt.AppendLine("=== ИНФОРМАЦИЯ О СДЕЛКЕ ===");
                receipt.AppendLine($"Цена продажи: {salePrice:N0} ₽");
                receipt.AppendLine($"Способ оплаты: {paymentMethod}");
                receipt.AppendLine();

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    receipt.AppendLine("=== ДОПОЛНИТЕЛЬНЫЕ ПРИМЕЧАНИЯ ===");
                    receipt.AppendLine(notes);
                    receipt.AppendLine();
                }

                receipt.AppendLine("=============================================");
                receipt.AppendLine($"Итого к оплате: {salePrice:N0} ₽");
                receipt.AppendLine("=============================================");
                receipt.AppendLine("         СДЕЛКА УСПЕШНО ЗАВЕРШЕНА");
                receipt.AppendLine("=============================================");
                receipt.AppendLine();
                receipt.AppendLine($"Чек сгенерирован автоматически");
                receipt.AppendLine($"{DateTime.Now:dd.MM.yyyy HH:mm:ss}");

                // Сохраняем файл
                File.WriteAllText(fullPath, receipt.ToString(), Encoding.UTF8);

                // Показываем пользователю где сохранен чек
                MessageBox.Show($"Чек сохранен по пути:\n{fullPath}", "Чек создан", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании чека: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void SellCarForm_Load(object sender, EventArgs e)
        {
            // Автозаполнение цены из данных автомобиля
            if (_car.Price.HasValue)
            {
                tbPrice.Text = _car.Price.Value.ToString("N0");
            }
        }

        private void tbPrice_TextChanged(object sender, EventArgs e)
        {
            // Можно добавить форматирование цены
        }

        private void btnGenerateReceiptPreview_Click(object sender, EventArgs e)
        {
            // Предпросмотр чека (опционально)
            if (ValidateForm())
            {
                PreviewReceipt();
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(tbFirstName.Text) ||
                string.IsNullOrWhiteSpace(tbLastName.Text) ||
                string.IsNullOrWhiteSpace(tbPhone.Text) ||
                string.IsNullOrWhiteSpace(tbPrice.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Фамилия, Имя, Телефон и Цена продажи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!decimal.TryParse(tbPrice.Text.Trim(), out _))
            {
                MessageBox.Show("Неверная цена продажи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void PreviewReceipt()
        {
            try
            {
                decimal salePrice = decimal.Parse(tbPrice.Text.Trim());

                StringBuilder preview = new StringBuilder();
                preview.AppendLine("=== ПРЕДПРОСМОТР ЧЕКА ===");
                preview.AppendLine($"Автомобиль: {_car.Manufacturer} {_car.Model} ({_car.StockNumber})");
                preview.AppendLine($"Покупатель: {tbLastName.Text.Trim()} {tbFirstName.Text.Trim()} {tbMiddleName.Text.Trim()}");
                preview.AppendLine($"Телефон: {tbPhone.Text.Trim()}");
                preview.AppendLine($"Цена: {salePrice:N0} ₽");
                preview.AppendLine($"Оплата: {cbPaymentMethod.Text}");
                preview.AppendLine("==========================");

                MessageBox.Show(preview.ToString(), "Предпросмотр чека", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка предпросмотра: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}