using System;
using System.Windows.Forms;

namespace BookApp2
{
    public partial class Form1 : Form
    {
        private Book myBook;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtYear;
        private Button btnShowInfo;
        private Button btnShowFields;
        private Label lblResult;

        public Form1()
        {
            InitializeComponent();

            // Создаем объект книги
            myBook = new Book();

            // Устанавливаем начальные значения
            myBook.title = "Мастер и Маргарита";
            myBook.author = "Михаил Булгаков";
            myBook.year = 1967;

            // Создаем элементы управления
            CreateControls();
        }

        private void CreateControls()
        {
            this.Text = "Книга";
            this.Size = new System.Drawing.Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Поле для названия
            Label lblTitle = new Label();
            lblTitle.Text = "Название:";
            lblTitle.Location = new System.Drawing.Point(30, 30);
            lblTitle.Size = new System.Drawing.Size(80, 25);
            this.Controls.Add(lblTitle);

            txtTitle = new TextBox();
            txtTitle.Location = new System.Drawing.Point(120, 30);
            txtTitle.Size = new System.Drawing.Size(200, 20);
            txtTitle.Text = myBook.title;
            this.Controls.Add(txtTitle);

            // Поле для автора
            Label lblAuthor = new Label();
            lblAuthor.Text = "Автор:";
            lblAuthor.Location = new System.Drawing.Point(30, 70);
            lblAuthor.Size = new System.Drawing.Size(80, 25);
            this.Controls.Add(lblAuthor);

            txtAuthor = new TextBox();
            txtAuthor.Location = new System.Drawing.Point(120, 70);
            txtAuthor.Size = new System.Drawing.Size(200, 20);
            txtAuthor.Text = myBook.author;
            this.Controls.Add(txtAuthor);

            // Поле для года
            Label lblYear = new Label();
            lblYear.Text = "Год:";
            lblYear.Location = new System.Drawing.Point(30, 110);
            lblYear.Size = new System.Drawing.Size(80, 25);
            this.Controls.Add(lblYear);

            txtYear = new TextBox();
            txtYear.Location = new System.Drawing.Point(120, 110);
            txtYear.Size = new System.Drawing.Size(200, 20);
            txtYear.Text = myBook.year.ToString();
            this.Controls.Add(txtYear);

            // Кнопка обновления
            Button btnUpdate = new Button();
            btnUpdate.Text = "Обновить книгу";
            btnUpdate.Location = new System.Drawing.Point(30, 150);
            btnUpdate.Size = new System.Drawing.Size(120, 30);
            btnUpdate.Click += new EventHandler(btnUpdate_Click);
            this.Controls.Add(btnUpdate);

            // Кнопка показа информации через метод DisplayInfo
            btnShowInfo = new Button();
            btnShowInfo.Text = "Метод DisplayInfo()";
            btnShowInfo.Location = new System.Drawing.Point(160, 150);
            btnShowInfo.Size = new System.Drawing.Size(120, 30);
            btnShowInfo.Click += new EventHandler(btnShowInfo_Click);
            this.Controls.Add(btnShowInfo);

            // Кнопка показа полей по отдельности
            btnShowFields = new Button();
            btnShowFields.Text = "Показать поля";
            btnShowFields.Location = new System.Drawing.Point(290, 150);
            btnShowFields.Size = new System.Drawing.Size(100, 30);
            btnShowFields.Click += new EventHandler(btnShowFields_Click);
            this.Controls.Add(btnShowFields);

            // Метка для вывода результата
            lblResult = new Label();
            lblResult.Location = new System.Drawing.Point(30, 200);
            lblResult.Size = new System.Drawing.Size(340, 100);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new System.Drawing.Font("Courier New", 10);
            this.Controls.Add(lblResult);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                myBook.title = txtTitle.Text;
                myBook.author = txtAuthor.Text;
                myBook.year = int.Parse(txtYear.Text);

                lblResult.Text = "✓ Книга обновлена!\n\n";
                lblResult.Text += $"Название: {myBook.title}\n";
                lblResult.Text += $"Автор: {myBook.author}\n";
                lblResult.Text += $"Год: {myBook.year}";
            }
            catch
            {
                MessageBox.Show("Ошибка! Введите корректный год (целое число)",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            if (myBook != null)
            {
                var writer = new System.IO.StringWriter();
                var originalOut = Console.Out;
                Console.SetOut(writer);

                myBook.DisplayInfo();

                Console.SetOut(originalOut);

                // Показываем результат
                lblResult.Text = "=== Метод DisplayInfo() ===\n\n";
                lblResult.Text += writer.ToString();
            }
        }

        private void btnShowFields_Click(object sender, EventArgs e)
        {
            if (myBook != null)
            {
                lblResult.Text = "=== Доступ к полям напрямую ===\n\n";
                lblResult.Text += $"Поле title: {myBook.title}\n";
                lblResult.Text += $"Поле author: {myBook.author}\n";
                lblResult.Text += $"Поле year: {myBook.year}\n\n";
                lblResult.Text += $"Начальное значение title: \"Неизвестно\"\n";
                lblResult.Text += $"Текущее значение: \"{myBook.title}\"";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}