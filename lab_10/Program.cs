// Program.cs
using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace WorkerApp
{
    public class Worker : IDisposable
    {
        private string lastName;
        private double salary;
        private int birthYear;

        public static event Action<string> DestructionMessage;

        public string LastName { get { return lastName; } set { lastName = value; } }
        public double Salary { get { return salary; } set { salary = value; } }
        public int BirthYear { get { return birthYear; } set { birthYear = value; } }

        // конструктор по умолчанию (значения-константы)
        public Worker()
        {
            lastName = "Юлдашходжаев";
            salary = 50000;
            birthYear = 1990;
        }

        // конструктор-перегрузка с параметрами
        public Worker(string _lastName, double _salary, int _birthYear)
        {
            LastName = _lastName;
            Salary = _salary;
            BirthYear = _birthYear;
        }

        // деструктор (сообщение об уничтожении объекта)
        ~Worker()
        {
            DestructionMessage?.Invoke("Объект Worker \"" + lastName + "\" уничтожен (деструктор).");
        }

        public void Dispose()
        {
            DestructionMessage?.Invoke("Объект Worker \"" + lastName + "\" уничтожен (Dispose).");
            GC.SuppressFinalize(this);
        }

        // функция обработки данных 1: возраст работника
        public int CalcAge()
        {
            return DateTime.Now.Year - birthYear;
        }

        // функция обработки данных 2: календарных дней до 50 лет
        public int DaysTo50()
        {
            DateTime d50 = new DateTime(birthYear, 1, 1).AddYears(50);
            return (d50 - DateTime.Now).Days;
        }

        // функция формирования строки информации об объекте
        public string GetInfo()
        {
            return "Фамилия: " + LastName + Environment.NewLine +
                   "Оклад: " + Salary + Environment.NewLine +
                   "Год рождения: " + BirthYear + Environment.NewLine +
                   "Возраст: " + CalcAge() + Environment.NewLine +
                   "Календарных дней до 50 лет: " + DaysTo50();
        }
    }

    public class Form1 : Form
    {
        private TextBox txtLastName, txtSalary, txtBirthYear, memo;
        private Button btnConst, btnInput, btnDispose;
        private Worker currentWorker;

        public Form1()
        {
            Text = "Средний уровень, вариант 16 - Работник";
            ClientSize = new Size(640, 480);

            Controls.Add(new Label { Text = "Фамилия:", Location = new Point(15, 18), AutoSize = true });
            txtLastName = new TextBox { Location = new Point(140, 15), Width = 170, Text = "Зиновьев" };
            Controls.Add(txtLastName);

            Controls.Add(new Label { Text = "Оклад:", Location = new Point(15, 48), AutoSize = true });
            txtSalary = new TextBox { Location = new Point(140, 45), Width = 170, Text = "75000" };
            Controls.Add(txtSalary);

            Controls.Add(new Label { Text = "Год рождения:", Location = new Point(15, 78), AutoSize = true });
            txtBirthYear = new TextBox { Location = new Point(140, 75), Width = 170, Text = "1980" };
            Controls.Add(txtBirthYear);

            btnConst = new Button { Text = "Объект с константами", Location = new Point(330, 15), Width = 150 };
            btnInput = new Button { Text = "Объект из полей ввода", Location = new Point(330, 45), Width = 150 };
            btnDispose = new Button { Text = "Уничтожить объект", Location = new Point(330, 75), Width = 150 };
            Controls.Add(btnConst);
            Controls.Add(btnInput);
            Controls.Add(btnDispose);

            memo = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Location = new Point(15, 115),
                Width = 610,
                Height = 350
            };
            Controls.Add(memo);

            btnConst.Click += (s, e) =>
            {
                currentWorker = new Worker();
                memo.AppendText("=== Объект со значениями-константами ===" + Environment.NewLine);
                memo.AppendText(currentWorker.GetInfo() + Environment.NewLine + Environment.NewLine);
            };

            btnInput.Click += (s, e) =>
            {
                try
                {
                    double sal = double.Parse(txtSalary.Text);
                    int year = int.Parse(txtBirthYear.Text);
                    currentWorker = new Worker(txtLastName.Text, sal, year);
                    memo.AppendText("=== Объект с введёнными значениями (Edit) ===" + Environment.NewLine);
                    memo.AppendText(currentWorker.GetInfo() + Environment.NewLine + Environment.NewLine);
                }
                catch
                {
                    MessageBox.Show("Проверьте ввод оклада и года рождения!");
                }
            };

            btnDispose.Click += (s, e) =>
            {
                if (currentWorker != null)
                {
                    currentWorker.Dispose();
                    currentWorker = null;
                    GC.Collect();
                }
                else MessageBox.Show("Нет объекта для уничтожения.");
            };

            Worker.DestructionMessage += OnDestruction;
        }

        private void OnDestruction(string msg)
        {
            if (memo.IsDisposed) return;
            if (memo.InvokeRequired) memo.Invoke(new Action<string>(OnDestruction), msg);
            else memo.AppendText(msg + Environment.NewLine + Environment.NewLine);
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
    }
}
