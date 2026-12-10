using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.KvashninKA.Sprint6.Task5.V17.Lib;

namespace Tyuiu.KvashninKA.Sprint6.Task5.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private string GetInputFilePath()
        {
            string localPath = Path.Combine(Directory.GetCurrentDirectory(), "InPutFileTask5V17.txt");
            if (File.Exists(localPath))
            {
                return localPath;
            }

            string dataDirPath = Path.Combine(Directory.GetCurrentDirectory(), "DataSprint5", "InPutFileTask5V17.txt");
            return File.Exists(dataDirPath) ? dataDirPath : localPath;
        }

        private void buttonDone_KKA_Click(object sender, EventArgs e)
        {
            try
            {
                string path = GetInputFilePath();
                if (!File.Exists(path))
                {
                    MessageBox.Show($"Файл не найден:\n{path}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double[] numsMass = ds.LoadFromDataFile(path);

                dataGridViewResult_KKA.Columns.Clear();
                dataGridViewResult_KKA.Rows.Clear();
                dataGridViewResult_KKA.ColumnCount = 2;
                dataGridViewResult_KKA.Columns[0].Name = "№";
                dataGridViewResult_KKA.Columns[0].Width = 50;
                dataGridViewResult_KKA.Columns[1].Name = "Значение";
                dataGridViewResult_KKA.Columns[1].Width = 110;

                if (chartFunction_KKA.ChartAreas.Count == 0)
                {
                    chartFunction_KKA.ChartAreas.Add(new ChartArea("ChartArea1"));
                }

                if (chartFunction_KKA.Series.Count == 0)
                {
                    chartFunction_KKA.Series.Add(new Series("Отрицательные значения"));
                }

                Series series = chartFunction_KKA.Series[0];
                series.Points.Clear();
                series.ChartType = SeriesChartType.Column;
                series.Name = "Отрицательные значения";
                series.IsValueShownAsLabel = true;
                chartFunction_KKA.ChartAreas[0].AxisX.Title = "Индекс";
                chartFunction_KKA.ChartAreas[0].AxisY.Title = "Значение";

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewResult_KKA.Rows.Add(i + 1, numsMass[i].ToString("F3"));
                    series.Points.AddXY(i + 1, numsMass[i]);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при обработке файла данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_KKA_Click(object sender, EventArgs e)
        {
            try
            {
                string path = GetInputFilePath();
                if (!File.Exists(path))
                {
                    MessageBox.Show($"Файл не найден:\n{path}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Process txt = new System.Diagnostics.Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
            catch
            {
                MessageBox.Show("Не удалось открыть файл", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KKA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент Квашнин Кирилл Алексеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

