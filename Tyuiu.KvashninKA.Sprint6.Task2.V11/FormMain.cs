using Tyuiu.KvashninKA.Sprint6.Task2.V11.Lib;

namespace Tyuiu.KvashninKA.Sprint6.Task2.V11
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

                dataGridViewFunction_KKA.Rows.Clear();

                for (int i = 0; i < valueArray.Length; i++)
                {
                    int x = startStep + i;
                    dataGridViewFunction_KKA.Rows.Add(x, valueArray[i].ToString("F2"));
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KKA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент Квашнин Кирилл Алексеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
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