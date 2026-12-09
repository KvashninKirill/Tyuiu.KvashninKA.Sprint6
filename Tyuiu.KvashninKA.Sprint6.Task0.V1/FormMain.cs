namespace Tyuiu.KvashninKA.Sprint6.Task0.V1;
using Tyuiu.KvashninKA.Sprint6.Task0.V1.Lib;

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
            textBoxResult_KKA.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX_KKA.Text)));
        }
        catch
        {
            MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void textBoxVarX_KKA_KeyPress(object sender, KeyPressEventArgs e)
    {
        if ((e.KeyChar <= 47 || e.KeyChar >= 58) && e.KeyChar != 8)
        {
            e.Handled = true;
        }
    }

    private void buttonHelp_KKA_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 0 выполнил студент группы ТЮИУ-... Квашнин Кирилл Алексеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

