using System;
using System.Windows.Forms;
using RPG.Core.Engine;

namespace RPG.UI
{
    public partial class Form1 : Form
    {
        private CombatManager manager = new CombatManager();

        public Form1()
        {
            InitializeComponent();

            manager.OnBattleMessage += UpdateBattleLog;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            manager.SetupBattle("Божидар", "Mage", "Warrior");
            richTextBox1.AppendText("Битката започва!\nТи си Mage, врагът е Warrior.\n\n");
            UpdateStatusLabels();
        }

        private void UpdateBattleLog(string message)
        {
            richTextBox1.AppendText(message + Environment.NewLine);
            richTextBox1.ScrollToCaret();
        }

        private void UpdateStatusLabels()
        {
            if (manager.Player != null && manager.Enemy != null)
            {
                labelStatus.Text = $"ТИ: {manager.Player.Health} HP / {manager.Player.Energy} Енергия  ||  ВРАГ: {manager.Enemy.Health} HP / {manager.Enemy.Energy} Енергия";
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (!manager.IsBattleOver)
            {
                manager.PlayTurn(false);
                UpdateStatusLabels();
                richTextBox1.AppendText(Environment.NewLine);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (!manager.IsBattleOver)
            {
                manager.PlayTurn(true);
                UpdateStatusLabels();
                richTextBox1.AppendText(Environment.NewLine);
            }
        }
    }
}