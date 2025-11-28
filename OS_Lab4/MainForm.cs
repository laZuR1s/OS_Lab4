namespace OS_Lab4
{
    using System.Windows.Forms;

    public partial class MainForm : Form
    {
        private Scheduler scheduler = new Scheduler();
        private Timer timer = new Timer();

        public MainForm()
        {
            InitializeComponent();
            
            timer.Interval = 200; 
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            scheduler.Tick();
            UpdateUI();
        }

        private void UpdateUI()
        {
            listBoxReady.Items.Clear();
            listBoxBlocked.Items.Clear();

            foreach (var t in scheduler.ReadyQueue)
                listBoxReady.Items.Add($"ID: {t.ID}; Priority: {t.Priority}; Time to live: {t.TimeToLive}");

            foreach (var t in scheduler.BlockedQueue)
                listBoxBlocked.Items.Add($"ID: {t.ID}; Priority: {t.Priority}; Time to live: {t.TimeToLive}");

            labelRunning.Text = scheduler.RunningThread != null
                ? $"Running: ID: {scheduler.RunningThread.ID}; Priority: {scheduler.RunningThread.Priority}; Time To live: {scheduler.RunningThread.TimeToLive}"
                : "Running: None";
        }
    }
}
