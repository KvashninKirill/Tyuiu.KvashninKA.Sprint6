using Tyuiu.KvashninKA.Sprint6.Task4.V22.Lib;

namespace Tyuiu.KvashninKA.Sprint6.Task4.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void buttonDone_KKA_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KKA.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KKA.Text);

                if (stopStep < startStep)
                {
                    MessageBox.Show("Конец шага должен быть не меньше старта шага", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_KKA.Clear();
                textBoxResult_KKA.AppendText("   X      F(x)" + Environment.NewLine);
                textBoxResult_KKA.AppendText("----------------" + Environment.NewLine);

                for (int i = 0; i < valueArray.Length; i++)
                {
                    int x = startStep + i;
                    double y = valueArray[i];
                    textBoxResult_KKA.AppendText($"{x,4}    {y,6:F2}" + Environment.NewLine);
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_KKA_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "OutPutFileTask4V22.txt");
                File.WriteAllText(path, textBoxResult_KKA.Text);

                DialogResult dialogResult = MessageBox.Show(
                    $"Файл {path} сохранен успешно!\nОткрыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KKA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент Квашнин Кирилл Алексеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}