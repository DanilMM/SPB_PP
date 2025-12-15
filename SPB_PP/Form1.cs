using Npgsql;
using System;
using System.Windows.Forms;

namespace SPB_PP
{
    // Основной класс формы авторизации
    public partial class Form1 : Form
    {
        // Объект соединения с базой данных
        private NpgsqlConnection connection;

        // Строка подключения к базе данных PostgreSQL
        private string connectionString = "Host=localhost;Username=postgres;Password=18273645;Database=SPB";

        // Конструктор формы
        public Form1()
        {
            this.FormClosing += new FormClosingEventHandler(FormClosingevent); // Обработчик закрытия формы
            InitializeComponent(); // Инициализация компонентов формы

            // Создание и открытие подключения к базе данных при запуске формы
            // (Используем поле класса, чтобы не перекрывать его локальной переменной)
            try
            {
                this.connection = new NpgsqlConnection(connectionString);
                this.connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось подключиться к базе данных: {ex.Message}", "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик события нажатия на кнопку "Войти"
        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text;

            // Проверка на admin
            if (username.ToLower() == "admin" && password.ToLower() == "admin")
            {
                MessageBox.Show("Успешная аутентификация! Добро пожаловать, Администратор!");
                AdminForm adminForm = new AdminForm();
                this.Hide();
                adminForm.Show();
                return;
            }

            if (AuthenticateUser(username, password))
            {
                MessageBox.Show("Успешная аутентификация! Добро пожаловать, " + username + "!");
                Form f2 = new Form2();
                this.Hide();
                f2.Show();
            }
            else
            {
                MessageBox.Show("Ошибка аутентификации. Пользователь с такими данными не найден.");
            }
        }

        // Метод для проверки существования пользователя в базе данных
        private bool AuthenticateUser(string username, string password)
        {
            // Используем локальное подключение, если основное не открыто
            string cs = connectionString;
            try
            {
                using (var conn = new NpgsqlConnection(cs))
                {
                    conn.Open();

                    // SQL-запрос с параметрами для безопасного поиска пользователя
                    // В рабочей системе пароль должен храниться в хэшированном виде!
                    string query = "SELECT COUNT(*) FROM пользователи WHERE логин = @Username AND пароль = @Password";

                    using (var command = new NpgsqlCommand(query, conn))
                    {
                        // Передача параметров в запрос
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        // Выполнение запроса и получение количества совпадений
                        int count = Convert.ToInt32(command.ExecuteScalar());

                        // Если есть хотя бы одно совпадение — возвращаем true
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при проверке пользователя: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            try
            {
                connection?.Close();
                connection?.Dispose();
            }
            catch { }
        }

        private void FormClosingevent(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); // Завершаем приложение
        }
    }
}
