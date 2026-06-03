using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Windows.Forms;
using System.Xml;
using System.Data.SQLite;

namespace Laba8
{
    public partial class Form1 : Form
    {
        // Путь к файлу базы данных SQLite
        private readonly string dbPath = "news_data.db";
        private string ConnectionString => $"Data Source={dbPath};Version=3;";

        // Список распарсенных новостей
        private List<NewsItem> parsedNewsList = new List<NewsItem>();

        public Form1()
        {
            InitializeComponent();
            txtUrl.Text = "https://lenta.ru/rss/news";

            // Инициализируем базу данных при запуске
            InitDb();
        }

        /// <summary>
        /// Создание таблицы News в SQLite, если она не существует.
        /// </summary>
        private void InitDb()
        {
            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS News (
                            id          INTEGER PRIMARY KEY AUTOINCREMENT,
                            title       TEXT,
                            description TEXT,
                            link        TEXT,
                            pubDate     TEXT
                        );";

                    using (var cmd = new SQLiteCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                toolStripStatusLabel.Text = $"БД инициализирована: {Path.GetFullPath(dbPath)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации БД: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  КНОПКА: ЗАГРУЗИТЬ ЛЕНТУ
        //  Используем HttpWebRequest / HttpWebResponse по методичке,
        //  а также HttpClient (async) как современную альтернативу.
        // =====================================================================
        private async void btnDownload_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Укажите адрес RSS-ленты.");
                return;
            }

            btnDownload.Enabled = false;
            toolStripStatusLabel.Text = "Загрузка RSS-ленты...";

            try
            {
                string strNews;

                // ---- Способ 1: HttpWebRequest (как в методичке) ----
                // HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                // HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                // Stream stream = response.GetResponseStream();
                // StreamReader reader = new StreamReader(stream);
                // strNews = reader.ReadToEnd();

                // ---- Способ 2: HttpClient (рекомендуемый, async) ----
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        (message, cert, chain, errors) => true
                };

                using (HttpClient client = new HttpClient(handler))
                {
                    client.DefaultRequestHeaders.Add("User-Agent",
                        "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
                    strNews = await client.GetStringAsync(url);
                }

                // Выводим «сырой» XML на первую вкладку
                rtbRawXml.Text = strNews;

                // Парсим и выводим структурированные новости
                ParseXml(strNews);

                // Переключаемся на вкладку с новостями
                tabControl.SelectedTab = tabFormattedNews;
                toolStripStatusLabel.Text = $"Загружено новостей: {parsedNewsList.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сети: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                toolStripStatusLabel.Text = "Ошибка загрузки";
            }
            finally
            {
                btnDownload.Enabled = true;
            }
        }

        // =====================================================================
        //  РАЗБОР XML (DOM-парсер XmlDocument)
        //  Извлекаем заголовок, аннотацию, дату/время, ссылку.
        // =====================================================================
        private void ParseXml(string xmlData)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlData);

                rtbFormattedNews.Clear();
                parsedNewsList.Clear();

                // Каждый элемент <item> — это отдельная новость в RSS
                XmlNodeList items = doc.GetElementsByTagName("item");

                foreach (XmlNode item in items)
                {
                    string title       = item["title"]?.InnerText       ?? "Без заголовка";
                    string description = item["description"]?.InnerText ?? "Описание отсутствует";
                    string link        = item["link"]?.InnerText        ?? "";
                    string pubDate     = item["pubDate"]?.InnerText     ?? "Дата отсутствует";

                    parsedNewsList.Add(new NewsItem
                    {
                        Title       = title,
                        Description = description,
                        Link        = link,
                        PubDate     = pubDate
                    });

                    // Вывод во вторую вкладку
                    rtbFormattedNews.AppendText($"ЗАГОЛОВОК: {title}\n");
                    rtbFormattedNews.AppendText($"ДАТА/ВРЕМЯ: {pubDate}\n");
                    rtbFormattedNews.AppendText($"АННОТАЦИЯ: {description}\n");
                    rtbFormattedNews.AppendText($"ССЫЛКА: {link}\n");
                    rtbFormattedNews.AppendText(new string('-', 60) + "\n\n");
                }

                MessageBox.Show($"Успешно обработано новостей: {parsedNewsList.Count}",
                    "Разбор XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка XML: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  КНОПКА: ЗАПИСАТЬ В БД
        //  Старые новости удаляются, новые вставляются через транзакцию.
        //  Используется параметризация для защиты от SQL-инъекций.
        // =====================================================================
        private void btnSaveToDb_Click(object sender, EventArgs e)
        {
            if (parsedNewsList.Count == 0)
            {
                MessageBox.Show("Сначала загрузите и распарсите RSS-ленту.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        // Удаляем старые новости
                        using (var deleteCmd = new SQLiteCommand("DELETE FROM News;", conn, transaction))
                        {
                            deleteCmd.ExecuteNonQuery();
                        }

                        // Вставляем новые
                        string insertQuery = @"INSERT INTO News (title, description, link, pubDate)
                                               VALUES (@title, @desc, @link, @date);";

                        using (var insertCmd = new SQLiteCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.Add("@title", System.Data.DbType.String);
                            insertCmd.Parameters.Add("@desc",  System.Data.DbType.String);
                            insertCmd.Parameters.Add("@link",  System.Data.DbType.String);
                            insertCmd.Parameters.Add("@date",  System.Data.DbType.String);

                            foreach (var news in parsedNewsList)
                            {
                                insertCmd.Parameters["@title"].Value = news.Title;
                                insertCmd.Parameters["@desc"].Value  = news.Description;
                                insertCmd.Parameters["@link"].Value  = news.Link;
                                insertCmd.Parameters["@date"].Value  = news.PubDate;

                                insertCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                toolStripStatusLabel.Text = $"Записано в БД: {parsedNewsList.Count} новостей";
                MessageBox.Show($"Данные успешно сохранены в SQLite!\nЗаписей: {parsedNewsList.Count}",
                    "Запись в БД", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка записи в БД: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  КНОПКА: ВЫВЕСТИ ИЗ БД
        //  Считываем все записи из таблицы News и отображаем на третьей вкладке.
        // =====================================================================
        private void btnLoadFromDb_Click(object sender, EventArgs e)
        {
            rtbDbOutput.Clear();

            try
            {
                using (var conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    string selectQuery = "SELECT id, title, description, link, pubDate FROM News ORDER BY id;";

                    using (var cmd = new SQLiteCommand(selectQuery, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        int counter = 0;
                        while (reader.Read())
                        {
                            counter++;
                            int    id          = reader.GetInt32(0);
                            string title       = reader["title"].ToString();
                            string description = reader["description"].ToString();
                            string link        = reader["link"].ToString();
                            string pubDate     = reader["pubDate"].ToString();

                            rtbDbOutput.AppendText($"[#{id}] Новость из БД SQLite:\n");
                            rtbDbOutput.AppendText($"  Заголовок: {title}\n");
                            rtbDbOutput.AppendText($"  Дата:      {pubDate}\n");
                            rtbDbOutput.AppendText($"  Аннотация: {description}\n");
                            rtbDbOutput.AppendText($"  Ссылка:    {link}\n");
                            rtbDbOutput.AppendText(new string('=', 60) + "\n\n");
                        }

                        if (counter == 0)
                        {
                            rtbDbOutput.Text = "База данных пуста. Сначала загрузите ленту и сохраните.";
                        }
                        else
                        {
                            toolStripStatusLabel.Text = $"Прочитано из БД: {counter} записей";
                        }
                    }
                }

                // Переключаемся на вкладку БД
                tabControl.SelectedTab = tabDatabase;

                // Открываем проводник с файлом БД (только на Windows)
                try
                {
                    string realPath = Path.GetFullPath(dbPath);
                    if (File.Exists(realPath))
                    {
                        System.Diagnostics.Process.Start("explorer.exe",
                            $"/select,\"{realPath}\"");
                    }
                }
                catch { /* Игнорируем — может не работать вне Windows */ }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения БД: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Модель данных для одной новости из RSS-ленты.
    /// </summary>
    public class NewsItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public string PubDate { get; set; }
    }
}
