using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Massive.Models;
using Massive.Services;

namespace Massive
{
    public partial class Form1 : Form
    {
        private ArrayHelper _arrayHelper;
        private ColumnAnalyzer _columnAnalyzer;

        private HashSet<string> correctWords = new HashSet<string>
        {
            "привет", "мир", "тест", "пример", "данные", "проверка","мы","я","написал","модуль","для","обработки","пользовательского","ввода","ввод","пользователь","может","как","дела","что","зачем","почему","когда","где","да","приложение","работает","отлично","острова","кс2","кс3","","","","","","","","","","","","","","","","","","","","",""
        };
        private bool isDarkTheme = false;

        public Form1()
        {

            {
                InitializeComponent();
                nudRows.Minimum = nudCols.Minimum = 1;
                nudRows.Maximum = nudCols.Maximum = 10;
                _columnAnalyzer = new ColumnAnalyzer();
                dataGridView1.Columns.Add("Word", "Слово");
                dataGridView1.Columns.Add("Status", "Статус");
            }
        }
        private void DisplayArray(double[,] array)
        {
            DgvArray.Columns.Clear();
            DgvArray.Rows.Clear();

            if (array == null) return;
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            for (int j = 0; j < cols; j++)
                DgvArray.Columns.Add($"c{j}", $"C{j}");

            for (int i = 0; i < rows; i++)
            {
                var values = new object[cols];
                for (int j = 0; j < cols; j++)
                    values[j] = array[i, j].ToString("0.00");
                DgvArray.Rows.Add(values);
            }

            DgvArray.AutoResizeColumns();
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear(); // Очистка предыдущих данных

            string userInput = textVvod.Text.ToLower();
            string[] words = userInput.Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                string status = correctWords.Contains(word) ? "Правильно" : "Ошибка";
              
                dataGridView1.Rows.Add(word, status);
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textVvod.Clear();
            dataGridView1.Rows.Clear();
        }

        private void buttonTheme_Click(object sender, EventArgs e)
        {
            if (!isDarkTheme)
            {
               
                this.BackColor = Color.Black;
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.BackColor = Color.Black;
                    ctrl.ForeColor = Color.White;
                }
                dataGridView1.BackgroundColor = Color.Black;
                dataGridView1.DefaultCellStyle.BackColor = Color.Black;
                dataGridView1.DefaultCellStyle.ForeColor = Color.White;
                isDarkTheme = true;
            }
            else
            {
               
                this.BackColor = SystemColors.Control;
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.BackColor = SystemColors.Control;
                    ctrl.ForeColor = SystemColors.ControlText;
                }
                dataGridView1.BackgroundColor = SystemColors.Window;
                dataGridView1.DefaultCellStyle.BackColor = SystemColors.Window;
                dataGridView1.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                isDarkTheme = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int rows = (int)nudRows.Value;
            int cols = (int)nudCols.Value;
            _arrayHelper = new ArrayHelper(rows, cols);
            _arrayHelper.FillRandomly();
            DisplayArray(_arrayHelper.GetArray());
            txtStatus.Text = $"Массив {rows}x{cols} сгенерирован.";
            lblPositiveColumns.Text = "Результат анализа:";
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblPositiveColumns_Click(object sender, EventArgs e)
        {

        }
    }
}
        
    




        

       
