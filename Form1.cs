using System;
using System.Linq;
using System.Windows.Forms;

namespace lab18
{
    public partial class Form1 : Form
    {
        double[] oneDArray;
        double[,] twoDArray;

        public Form1()
        {
            InitializeComponent();

            oneDArray = new double[] { -3.5, 2.0, -1.2, 4.6, -0.7, 3.1 };

            twoDArray = new double[,]
            {
                { 1.1, 2.2, 3.3 },
                { 4.4, 5.5, 6.6 },
                { 7.7, 8.8, 9.9 }
            };
        }

        private void buttonShow1D_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text = "Одновимірний масив:\r\n" + string.Join("\t", oneDArray);
        }

        private void buttonCalc1D_Click(object sender, EventArgs e)
        {
            int negativeCount = oneDArray.Count(x => x < 0);

            int minIndex = 0;
            double minAbs = Math.Abs(oneDArray[0]);
            for (int i = 1; i < oneDArray.Length; i++)
            {
                if (Math.Abs(oneDArray[i]) < minAbs)
                {
                    minAbs = Math.Abs(oneDArray[i]);
                    minIndex = i;
                }
            }
            double sumAfterMin = 0;
            for (int i = minIndex + 1; i < oneDArray.Length; i++)
                sumAfterMin += Math.Abs(oneDArray[i]);

            for (int i = 0; i < oneDArray.Length; i++)
            {
                if (oneDArray[i] < 0)
                    oneDArray[i] = oneDArray[i] * oneDArray[i];
            }

            Array.Sort(oneDArray);

            textBoxOutput.Text = $"Кількість від’ємних елементів: {negativeCount}\r\n";
            textBoxOutput.Text += $"Сума модулів після мінімального за модулем: {sumAfterMin}\r\n";
            textBoxOutput.Text += "Масив після перетворень:\r\n";
            textBoxOutput.Text += string.Join("\t", oneDArray);
        }

        private void buttonShow2D_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text = "Двовимірний масив:\r\n";
            int rows = twoDArray.GetLength(0);
            int cols = twoDArray.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    textBoxOutput.Text += twoDArray[i, j] + "\t";
                textBoxOutput.Text += "\r\n";
            }
        }

        private void buttonSwap2D_Click(object sender, EventArgs e)
        {
            int rows = twoDArray.GetLength(0);
            int cols = twoDArray.GetLength(1);

            double temp = twoDArray[0, cols - 1];
            twoDArray[0, cols - 1] = twoDArray[rows - 1, 0];
            twoDArray[rows - 1, 0] = temp;

            temp = twoDArray[0, 0];
            twoDArray[0, 0] = twoDArray[rows - 1, cols - 1];
            twoDArray[rows - 1, cols - 1] = temp;

            textBoxOutput.Text = "Двовимірний масив після перестановок:\r\n";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    textBoxOutput.Text += twoDArray[i, j] + "\t";
                textBoxOutput.Text += "\r\n";
            }
        }
    }
}