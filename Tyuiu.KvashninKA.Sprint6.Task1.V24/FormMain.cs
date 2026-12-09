using System.Text;
using Tyuiu.KvashninKA.Sprint6.Task1.V24.Lib;

namespace Tyuiu.KvashninKA.Sprint6.Task1.V24
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonDone_KKA_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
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
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("+----------+----------+");
                sb.AppendLine("|    X     |   f(x)   |");
                sb.AppendLine("+----------+----------+");

                for (int i = 0; i < valueArray.Length; i++)
                {
                    int x = startStep + i;
                    sb.AppendLine($"| {x,8} | {valueArray[i],8:f2} |");
                }

                sb.AppendLine("+----------+----------+");
                textBoxResult_KKA.Text = sb.ToString();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KKA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ТЮИУ-... Квашнин Кирилл Алексеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBoxStartStep_KKA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void textBoxStopStep_KKA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }
    }
}