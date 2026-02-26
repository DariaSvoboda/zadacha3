namespace zadacha3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] array = new int[15];
            Random rnd = new Random();

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rnd.Next(10, 51);
            }

            int evenCount = 0;
            int oddCount = 0;

            foreach (int num in array)
            {
                if (num % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            label1.Text =
                "Массив:\n" +
                string.Join(", ", array) +
                $"\n\nЧетных: {evenCount}\nНечетных: {oddCount}";
        }
    }
}
