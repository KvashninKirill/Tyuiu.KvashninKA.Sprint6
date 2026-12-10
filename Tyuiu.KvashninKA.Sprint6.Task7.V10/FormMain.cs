using Tyuiu.KvashninKA.Sprint6.Task7.V10.Lib;
namespace Tyuiu.KvashninKA.Sprint6.Task7.V10

{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            openFileDialogTask_KKA.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_KKA.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_KKA.FileName = "OutPutFileTask7.csv";

            toolTipInfo_KKA.ToolTipIcon = ToolTipIcon.Info;
            toolTipInfo_KKA.IsBalloon = true;
        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            rows = lines.Length;
            columns = lines[0].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_KKA_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialogTask_KKA.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialogTask_KKA.FileName;
                    int[,] arrayValues = LoadFromFileData(openFilePath);

                    dataGridViewIn_KKA.ColumnCount = columns;
                    dataGridViewIn_KKA.RowCount = rows;
                    dataGridViewOut_KKA.ColumnCount = columns;
                    dataGridViewOut_KKA.RowCount = rows;

                    for (int i = 0; i < columns; i++)
                    {
                        dataGridViewIn_KKA.Columns[i].Width = 35;
                        dataGridViewOut_KKA.Columns[i].Width = 35;
                    }

                    for (int r = 0; r < rows; r++)
                    {
                        for (int c = 0; c < columns; c++)
                        {
                            dataGridViewIn_KKA.Rows[r].Cells[c].Value = arrayValues[r, c];
                        }
                    }

                    groupBoxOut_KKA.Text = "Вывод: " + Path.GetFileName(openFilePath);
                    buttonDone_KKA.Enabled = true;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при открытии файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_KKA_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] arrayValues = ds.GetMatrix(openFilePath);

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewOut_KKA.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonSaveFile_KKA.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Ошибка при обработке матрицы", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveFile_KKA_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogMatrix_KKA.FileName = "OutPutFileTask7.csv";
                saveFileDialogMatrix_KKA.InitialDirectory = Directory.GetCurrentDirectory();

                if (saveFileDialogMatrix_KKA.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialogMatrix_KKA.FileName;

                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }

                    int rowCount = dataGridViewOut_KKA.RowCount;
                    int columnCount = dataGridViewOut_KKA.ColumnCount;
                    string str = "";

                    for (int i = 0; i < rowCount; i++)
                    {
                        for (int j = 0; j < columnCount; j++)
                        {
                            if (j != columnCount - 1)
                            {
                                str += dataGridViewOut_KKA.Rows[i].Cells[j].Value + ";";
                            }
                            else
                            {
                                str += dataGridViewOut_KKA.Rows[i].Cells[j].Value;
                            }
                        }

                        File.AppendAllText(path, str + Environment.NewLine);
                        str = "";
                    }
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KKA_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void buttonOpenFile_KKA_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_KKA.ToolTipTitle = "Открыть файл";
        }

        private void buttonDone_KKA_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_KKA.ToolTipTitle = "Выполнить";
        }

        private void buttonSaveFile_KKA_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_KKA.ToolTipTitle = "Сохранить файл";
        }

        private void buttonHelp_KKA_MouseEnter(object sender, EventArgs e)
        {
            toolTipInfo_KKA.ToolTipTitle = "Справка";
        }
    }
}