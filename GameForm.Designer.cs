namespace GameFrameWork
{
    partial class GameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            Timer2 = new System.Windows.Forms.Timer(components);
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick_1;
            // 
            // Timer2
            // 
            Timer2.Tick += timer1_Tick_1;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(0, 0);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(100, 20);
            progressBar1.TabIndex = 1;
            progressBar1.Value = 50;
            progressBar1.Click += progressBar1_Click;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1364, 758);
            Controls.Add(progressBar1);
            KeyPreview = true;
            Margin = new Padding(4);
            Name = "GameForm";
            Text = "Game";
            Load += GameForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer gameTimer;

        public GameForm(System.Windows.Forms.Timer gameTimer) => this.gameTimer = gameTimer;

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer Timer2;
        private ProgressBar progressBar1;
    }
}