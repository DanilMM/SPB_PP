using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using System.Collections.Generic;
using System.Linq;

namespace SPB_PP
{
    public partial class AdminForm : Form
    {
        private NpgsqlConnection connection;
        private string connectionString = "Host=localhost;Username=postgres;Password=18273645;Database=SPB";
        private DataTable currentTable;
        private Dictionary<string, Dictionary<string, ComboBox>> foreignKeyComboBoxes = new Dictionary<string, Dictionary<string, ComboBox>>();
        private bool isExiting = false;

        public AdminForm()
        {

            InitializeComponent();
            InitializeConnection();
            LoadTables();
        }

        private void InitializeConnection()
        {
            try
            {
                connection = new NpgsqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTables()
        {
            try
            {
                string query = @"
                    SELECT table_name 
                    FROM information_schema.tables 
                    WHERE table_schema = 'public' 
                    AND table_type = 'BASE TABLE'
                    ORDER BY table_name";

                using (var command = new NpgsqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    cbTables.Items.Clear();
                    while (reader.Read())
                    {
                        cbTables.Items.Add(reader["table_name"].ToString());
                    }
                }

                if (cbTables.Items.Count > 0)
                    cbTables.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки таблиц: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTableData();
        }

        private void LoadTableData()
        {
            if (cbTables.SelectedItem == null) return;

            string tableName = cbTables.SelectedItem.ToString();

            try
            {
                // Получаем информацию о столбцах, чтобы скрыть первичные ключи
                var primaryKeys = GetPrimaryKeys(tableName);
                var foreignKeys = GetForeignKeys(tableName);

                // Формируем список столбцов для SELECT, исключая первичные ключи
                var columns = GetTableColumns(tableName);
                var visibleColumns = columns.Where(c => !primaryKeys.Contains(c)).ToList();

                string columnList = string.Join(", ", visibleColumns);
                string query = $"SELECT {columnList} FROM {tableName}";

                using (var adapter = new NpgsqlDataAdapter(query, connection))
                {
                    currentTable = new DataTable();
                    adapter.Fill(currentTable);
                    dataGridView.DataSource = currentTable;
                }

                // Настраиваем выпадающие списки для внешних ключей
                SetupForeignKeyComboBoxes(tableName, foreignKeys, visibleColumns);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> GetTableColumns(string tableName)
        {
            var columns = new List<string>();
            string query = @"
                SELECT column_name 
                FROM information_schema.columns 
                WHERE table_name = @tableName 
                ORDER BY ordinal_position";

            using (var command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@tableName", tableName);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        columns.Add(reader["column_name"].ToString());
                    }
                }
            }
            return columns;
        }

        private List<string> GetPrimaryKeys(string tableName)
        {
            var primaryKeys = new List<string>();
            string query = @"
                SELECT column_name 
                FROM information_schema.key_column_usage 
                WHERE table_name = @tableName 
                AND constraint_name LIKE '%pkey%'";

            using (var command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@tableName", tableName);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        primaryKeys.Add(reader["column_name"].ToString());
                    }
                }
            }
            return primaryKeys;
        }

        private Dictionary<string, string> GetForeignKeys(string tableName)
        {
            var foreignKeys = new Dictionary<string, string>();
            string query = @"
                SELECT 
                    kcu.column_name AS fk_column,
                    ccu.table_name AS referenced_table
                FROM 
                    information_schema.table_constraints AS tc 
                    JOIN information_schema.key_column_usage AS kcu
                        ON tc.constraint_name = kcu.constraint_name
                    JOIN information_schema.constraint_column_usage AS ccu
                        ON ccu.constraint_name = tc.constraint_name
                WHERE 
                    tc.constraint_type = 'FOREIGN KEY' 
                    AND tc.table_name = @tableName";

            using (var command = new NpgsqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@tableName", tableName);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        foreignKeys[reader["fk_column"].ToString()] = reader["referenced_table"].ToString();
                    }
                }
            }
            return foreignKeys;
        }

        private void SetupForeignKeyComboBoxes(string tableName, Dictionary<string, string> foreignKeys, List<string> visibleColumns)
        {
            foreignKeyComboBoxes.Clear();

            foreach (var fk in foreignKeys)
            {
                string columnName = fk.Key;
                string referencedTable = fk.Value;

                if (!visibleColumns.Contains(columnName))
                    continue;

                // Создаем ComboBox для внешнего ключа
                var comboBoxColumn = new DataGridViewComboBoxColumn();
                comboBoxColumn.HeaderText = columnName;
                comboBoxColumn.Name = columnName;
                comboBoxColumn.DataPropertyName = columnName;
                comboBoxColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                comboBoxColumn.DisplayStyleForCurrentCellOnly = true;

                // Загружаем данные для выпадающего списка
                LoadForeignKeyData(comboBoxColumn, referencedTable);

                // Заменяем текстовую колонку на ComboBox
                int columnIndex = -1;
                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    if (dataGridView.Columns[i].Name == columnName)
                    {
                        columnIndex = i;
                        break;
                    }
                }

                if (columnIndex >= 0)
                {
                    dataGridView.Columns.RemoveAt(columnIndex);
                    dataGridView.Columns.Insert(columnIndex, comboBoxColumn);
                }
            }
        }

        private void LoadForeignKeyData(DataGridViewComboBoxColumn comboBoxColumn, string referencedTable)
        {
            try
            {
                // Получаем первичный ключ и отображаемые поля
                var primaryKey = GetPrimaryKeys(referencedTable).FirstOrDefault() ?? "id";
                var displayFields = GetDisplayFields(referencedTable);

                string displayExpression = string.Join(" || ' - ' || ", displayFields.Take(2));
                string query = $"SELECT {primaryKey}, {displayExpression} AS display_text FROM {referencedTable} ORDER BY display_text";

                using (var command = new NpgsqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        comboBoxColumn.Items.Add(new KeyValuePair<int, string>(
                            reader.GetInt32(0),
                            reader.GetString(1)
                        ));
                    }
                }

                comboBoxColumn.DisplayMember = "Value";
                comboBoxColumn.ValueMember = "Key";
                comboBoxColumn.ValueType = typeof(int);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных для внешнего ключа {referencedTable}: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> GetDisplayFields(string tableName)
        {
            var displayFields = new List<string>();

            // Для разных таблиц выбираем подходящие поля для отображения
            switch (tableName.ToLower())
            {
                case "производители":
                    displayFields.Add("название_бренда");
                    break;
                case "модели":
                    displayFields.Add("название_модели");
                    break;
                case "типы_кузова":
                    displayFields.Add("название_типа");
                    break;
                case "пользователи":
                    displayFields.Add("фамилия");
                    displayFields.Add("имя");
                    break;
                case "покупатели":
                    displayFields.Add("фамилия");
                    displayFields.Add("имя");
                    break;
                default:
                    // Для неизвестных таблиц берем первые текстовые поля
                    string query = @"
                        SELECT column_name 
                        FROM information_schema.columns 
                        WHERE table_name = @tableName 
                        AND data_type IN ('character varying', 'text')
                        ORDER BY ordinal_position
                        LIMIT 2";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@tableName", tableName);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                displayFields.Add(reader["column_name"].ToString());
                            }
                        }
                    }
                    break;
            }

            return displayFields.Count > 0 ? displayFields : new List<string> { "id" };
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadTableData();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView.EndEdit();

                string tableName = cbTables.SelectedItem.ToString();
                var primaryKeys = GetPrimaryKeys(tableName);
                var allColumns = GetTableColumns(tableName);

                // Формируем список видимых столбцов (без первичных ключей)
                var visibleColumns = allColumns.Where(c => !primaryKeys.Contains(c)).ToList();
                string columnList = string.Join(", ", visibleColumns);
                string parameterList = string.Join(", ", visibleColumns.Select(c => "@" + c));

                using (var adapter = new NpgsqlDataAdapter($"SELECT {columnList} FROM {tableName}", connection))
                {
                    var commandBuilder = new NpgsqlCommandBuilder(adapter);

                    // Настраиваем команды для INSERT, UPDATE, DELETE
                    adapter.InsertCommand = commandBuilder.GetInsertCommand();
                    adapter.UpdateCommand = commandBuilder.GetUpdateCommand();
                    adapter.DeleteCommand = commandBuilder.GetDeleteCommand();

                    // Выполняем обновление
                    int rowsAffected = adapter.Update(currentTable);

                    MessageBox.Show($"Изменения сохранены. Затронуто строк: {rowsAffected}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Перезагружаем данные для обновления интерфейса
                LoadTableData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            // Отменяем изменения и перезагружаем данные
            if (currentTable != null)
            {
                currentTable.RejectChanges();
            }
            LoadTableData();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            // Проверяем есть ли несохраненные изменения
            if (currentTable != null && currentTable.GetChanges() != null)
            {
                var result = MessageBox.Show("Есть несохраненные изменения. Вы уверены, что хотите выйти без сохранения?",
                    "Несохраненные изменения",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    return;
                }
            }

            // Устанавливаем флаг выхода
            isExiting = true;

            // Закрываем текущую форму
            this.Close();

            // Открываем форму авторизации
            Form1 loginForm = new Form1();
            loginForm.Show();
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Если закрытие не вызвано кнопкой "Выйти", проверяем несохраненные изменения
            if (!isExiting && currentTable != null && currentTable.GetChanges() != null)
            {
                var result = MessageBox.Show("Есть несохраненные изменения. Вы уверены, что хотите выйти без сохранения?",
                    "Несохраненные изменения",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

            // Закрываем соединение с БД
            connection?.Close();
            connection?.Dispose();
        }

        private void DataGridView_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            // Автоматически разрешаем редактирование
        }

        private void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show($"Ошибка в данных: {e.Exception.Message}", "Ошибка данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            e.Cancel = true;
        }

        private void FormClosingevent(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); // Завершаем приложение
        }
    }
}