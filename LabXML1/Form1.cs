using LabXML;
using System;
using System.Windows.Forms;
using System.Xml; // Подключаем библиотеку для работы с XML

namespace LabXML1
{
    // Обязательно добавляем ключевое слово partial, чтобы связать код с дизайнером формы
    public partial class Form1 : Form
    {
        public Form1()
        {
            // Этот метод инициализирует ListBox и PropertyGrid на форме. 
            // Мы его вернули, и теперь ошибки CS0103 исчезнут!
            InitializeComponent();

            // Запускаем чтение XML сразу при создании формы
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load("xmltext.xml"); // Загружаем наш файл

                XmlNodeList employeeNodes = doc.SelectNodes("//Employee");

                if (employeeNodes != null)
                {
                    listBox1.Items.Clear(); // Очищаем список на всякий случай

                    foreach (XmlNode node in employeeNodes)
                    {
                        // Вытягиваем имя из атрибута name="..."
                        string name = node.Attributes?["name"]?.Value ?? "Неизвестно";

                        // Вытягиваем значения из внутренних тегов <Age> и <Programmer>
                        int age = int.Parse(node.SelectSingleNode("Age")?.InnerText ?? "0");
                        bool isProgrammer = bool.Parse(node.SelectSingleNode("Programmer")?.InnerText ?? "false");

                        // Создаем объект сотрудника
                        Employee emp = new Employee(name, age, isProgrammer);

                        // Добавляем объект целиком в ListBox (выведется имя благодаря ToString)
                        listBox1.Items.Add(emp);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении XML: {ex.Message}");
            }
        }

        // Этот метод свяжет клик по ListBox и вывод в PropertyGrid
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Employee selectedEmployee)
            {
                propertyGrid1.SelectedObject = selectedEmployee;
            }
        }
    }
}