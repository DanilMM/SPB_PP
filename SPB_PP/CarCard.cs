using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SPB_PP
{
    public partial class CarCard : UserControl
    {
        public event EventHandler<Car> EditClicked;
        public event EventHandler<Car> DeleteClicked;
        public event EventHandler<Car> SaleClicked;

        private Car _car;

        public CarCard(Car car)
        {
            InitializeComponent();
            _car = car;
            InitializeCard();
        }

        private void InitializeCard()
        {
            // Основная информация
            lblStockNumber.Text = _car.StockNumber ?? "";
            lblTitle.Text = $"{_car.Manufacturer} {_car.Model}";
            lblVIN.Text = $"VIN: {_car.VIN}";
            lblYear.Text = $"Год: {_car.Year}";
            lblPrice.Text = _car.Price.HasValue ? $"{_car.Price.Value:N0} ₽" : "Цена не указана";

            // Детальная информация
            lblBody.Text = $"Кузов: {_car.BodyType}";
            lblMileage.Text = $"Пробег: {(_car.Mileage.HasValue ? $"{_car.Mileage.Value:N0} км" : "не указан")}";
            lblColor.Text = $"Цвет: {_car.Color}";

            // Примечания (обрезаем если слишком длинные)
            var notes = _car.Notes ?? "";
            if (notes.Length > 50)
                notes = notes.Substring(0, 47) + "...";
            lblNotes.Text = $"Примечания: {notes}";

            // Загрузка изображения
            if (_car.ImageData != null && _car.ImageData.Length > 0)
            {
                try
                {
                    using (var ms = new MemoryStream(_car.ImageData))
                    {
                        pbImage.Image = Image.FromStream(ms);
                    }
                }
                catch
                {
                    SetDefaultImage();
                }
            }
            else
            {
                SetDefaultImage();
            }

            // Установка цвета статуса
            SetStatusColor(_car.Status);
        }

        private void SetDefaultImage()
        {
            pbImage.Image = Properties.Resources.no_image;
        }

        private void SetStatusColor(string status)
        {
            Color statusColor;
            string statusText = "";

            switch (status?.ToLower())
            {
                case "на_складе":
                    statusColor = Color.FromArgb(80, 180, 80); // Зеленый
                    statusText = "НА СКЛАДЕ";
                    break;
                case "в_продаже":
                    statusColor = Color.FromArgb(255, 193, 7); // Желтый/оранжевый
                    statusText = "В ПРОДАЖЕ";
                    break;
                case "забронирован":
                    statusColor = Color.FromArgb(80, 120, 180); // Синий
                    statusText = "ЗАБРОНИРОВАН";
                    break;
                case "продан":
                    statusColor = Color.FromArgb(120, 120, 120); // Серый
                    statusText = "ПРОДАН";
                    break;
                case "в_сервисе":
                    statusColor = Color.FromArgb(220, 80, 80); // Красный
                    statusText = "В СЕРВИСЕ";
                    break;
                default:
                    statusColor = Color.FromArgb(100, 100, 100); // Темно-серый
                    statusText = "НЕИЗВЕСТНО";
                    break;
            }

            panelStatus.BackColor = statusColor;
            lblStatus.Text = statusText;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditClicked?.Invoke(this, _car);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteClicked?.Invoke(this, _car);
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
            SaleClicked?.Invoke(this, _car);
        }
    }
}