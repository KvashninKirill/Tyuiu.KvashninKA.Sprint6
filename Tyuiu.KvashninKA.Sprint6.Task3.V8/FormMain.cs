using Tyuiu.KvashninKA.Sprint6.Task3.V8.Lib;

namespace Tyuiu.KvashninKA.Sprint6.Task3.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            { -10,  10,  -7,  19,   6 },
            {  15, -13, -19,   9,   1 },
            { -20, -15,  -6,   8,  -4 },
            {  10,  18,  -5,   9,  -6 },
            {  16, -10,   4,  15,  16 }
        };

        private void buttonDone_KKA_Click(object sender, EventArgs e)
        {
            int[,] resMatrix = ds.Calculate(mtrx);

            int rows = resMatrix.GetLength(0);
            int columns = resMatrix.GetLength(1);

            dataGridViewMatrix_KKA.ColumnCount = columns;
            dataGridViewMatrix_KKA.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_KKA.Columns[i].Width = 55;
            }

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewMatrix_KKA.Rows[r].Cells[c].Value = Convert.ToString(resMatrix[r, c]);
                }
            }
        }

        private void buttonHelp_KKA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент Квашнин Кирилл Алексеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
