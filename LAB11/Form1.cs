using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
            Panel panelTop = new Panel();
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 50;
            panelTop.BackColor = Color.LightSteelBlue;
            panelTop.Padding = new Padding(10);

            Label labelTitle = new Label();
            labelTitle.Text = "МОИ ЗАМЕТКИ";
            labelTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            labelTitle.Dock = DockStyle.Fill; 
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            panelTop.Controls.Add(labelTitle);

            
            Panel panelBottom = new Panel();
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 30;
            panelBottom.BackColor = Color.LightGray;

            Label labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Dock = DockStyle.Fill;
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            labelStatus.Padding = new Padding(10, 0, 0, 0);
            panelBottom.Controls.Add(labelStatus);

            
            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;

            
            Label labelList = new Label();
            labelList.Text = "Список заметок";
            labelList.Dock = DockStyle.Top;
            labelList.Height = 30;
            labelList.TextAlign = ContentAlignment.MiddleCenter;
            labelList.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            ListBox listBoxNotes = new ListBox();
            listBoxNotes.Dock = DockStyle.Fill;
            listBoxNotes.Items.Add("Покупки");
            listBoxNotes.Items.Add("Учёба");
            listBoxNotes.Items.Add("Идеи");

            split.Panel1.Controls.Add(listBoxNotes);
            split.Panel1.Controls.Add(labelList);

            
            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage pageNotes = new TabPage("Заметки");
            TabPage pageAbout = new TabPage("О программе");

           
            GroupBox groupBox = new GroupBox();
            groupBox.Text = "Текст заметки";
            groupBox.Dock = DockStyle.Fill;
            groupBox.Padding = new Padding(10);

            TextBox textBoxContent = new TextBox();
            textBoxContent.Multiline = true; 
            textBoxContent.Dock = DockStyle.Fill; 
            textBoxContent.ScrollBars = ScrollBars.Vertical;

            
            FlowLayoutPanel flowPanel = new FlowLayoutPanel();
            flowPanel.Dock = DockStyle.Bottom;
            flowPanel.Height = 60;
            flowPanel.Padding = new Padding(10, 5, 10, 5);

            Button buttonSave = new Button();
            buttonSave.Text = "Сохранить";
            buttonSave.Width = 100;
            buttonSave.Height = 30;


            Button buttonClear = new Button();
            buttonClear.Text = "Очистить";
            buttonClear.Width = 100;
            buttonClear.Height = 30;
            

            flowPanel.Controls.Add(buttonSave);
            flowPanel.Controls.Add(buttonClear);

            groupBox.Controls.Add(flowPanel);
            groupBox.Controls.Add(textBoxContent);
           

            
            Label labelAbout = new Label();
            labelAbout.Text = "Приложение «Мои заметки»\nРазработчик: Ты\nВерсия 1.0";
            labelAbout.Dock = DockStyle.Fill;
            labelAbout.TextAlign = ContentAlignment.MiddleCenter;

            pageNotes.Controls.Add(groupBox);
            pageAbout.Controls.Add(labelAbout);

            tabControl.TabPages.Add(pageNotes);
            tabControl.TabPages.Add(pageAbout);

            split.Panel2.Controls.Add(tabControl);

            
            this.Controls.Add(split);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);

            
            buttonSave.Click += (sender, e) => { labelStatus.Text = "Заметка сохранена"; };
            buttonClear.Click += (sender, e) => { textBoxContent.Clear(); labelStatus.Text = "Готово"; };

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
