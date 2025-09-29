using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;

namespace ToDoListProject
{
    public partial class Form1 : Form
    {
        public List<Data> LoadedData = new List<Data>();

        public Form1()
        {
            InitializeComponent();
        }

        private void AddTask_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(this);
            form2.Show();
        }

        private void RemoveTask_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(this);
            form3.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string JsonCom = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "save.json");

            if (!File.Exists(JsonCom))
            {
                File.WriteAllText(JsonCom, "[]");
            }

            string readText = File.ReadAllText(JsonCom);
            LoadedData = JsonConvert.DeserializeObject<List<Data>>(readText) ?? new List<Data>();

            if (LoadedData.Count == 0)
            {
                LoadedData.Add(new Data { Tasks = new List<string>() });
            }
            else if (LoadedData[0].Tasks == null)
            {
                LoadedData[0].Tasks = new List<string>();
            }

            UpdateTasks();
        }

        public void UpdateTasks()
        {
            listBox1.Items.Clear();

            if (LoadedData.Count == 0)
            {
                return;
            }

            foreach (var task in LoadedData[0].Tasks)
            {
                listBox1.Items.Add(task);
            }
        }

        private void ListBox_DoubleClick(object sender, EventArgs e)
        {
            string selectedItem = listBox1.SelectedItem as string;

            if (selectedItem != null)
            {
                MessageBox.Show($"Task: {selectedItem}");
            }
        }

        public class Data
        {
            public List<string> Tasks;
        }

        public void addTask(string task)
        {
            string JsonCom = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "save.json");

            if (LoadedData.Count == 0)
            {
                LoadedData.Add(new Data { Tasks = new List<string>() });
            }

            LoadedData[0].Tasks.Add(task);

            string json = JsonConvert.SerializeObject(LoadedData, Formatting.Indented);
            File.WriteAllText(JsonCom, json);
            UpdateTasks();
        }

        public void RemoveTask(string task)
        {
            string JsonCom = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "save.json");
            Data TaskFinder = LoadedData.Find(d => d.Tasks != null && d.Tasks.Contains(task));

            if (TaskFinder != null)
            {
                try
                {
                    TaskFinder.Tasks.Remove(task);
                    var jsonConv = JsonConvert.SerializeObject(LoadedData, Formatting.Indented);
                    File.WriteAllText(JsonCom, jsonConv);
                    UpdateTasks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Could not find task try again!");
            }
        }

        private void UpdateTask_Click(object sender, EventArgs e)
        {
            UpdateTasks();
        }
    }
}
