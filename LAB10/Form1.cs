namespace LAB10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите имя участника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxAge.Text, out int age) || age < 0 || age > 120)
            {
                MessageBox.Show("Введите корректный возраст (целое число от 0 до 120)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxEvent.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите мероприятие из списка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string format = "";
            if (radioButtonInPerson.Checked)
            {
                format = "Очно";
            }
            else if (radioButtonOnline.Checked)
            {
                format = "Онлайн";
            }
            else
            {
                MessageBox.Show("Пожалуйста, укажите формат участия", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string notificationStatus = checkBoxNotify.Checked ? "Да" : "Нет";

            labelResult.Text = $"Имя: {textBoxName.Text}\n" + $"Возраст: {age}\n" + $"Мероприятие: {comboBoxEvent.SelectedItem}\n" + $"Формат: {format}\n" + $"Уведомления: {notificationStatus}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            textBoxAge.Clear();

            comboBoxEvent.SelectedIndex = -1;

            radioButtonInPerson.Checked = false;
            radioButtonOnline.Checked = false;
            checkBoxNotify.Checked = false;

            labelResult.Text = "";
        }
    }
}