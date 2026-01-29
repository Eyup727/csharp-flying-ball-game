namespace uçan_top_oyunu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ball = new Button();
            kontrol = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Black;
            label1.Location = new Point(92, 22);
            label1.Name = "label1";
            label1.Size = new Size(31, 617);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.BackColor = Color.Black;
            label2.Location = new Point(120, 22);
            label2.Name = "label2";
            label2.Size = new Size(770, 33);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Location = new Point(1089, 97);
            label3.Name = "label3";
            label3.Size = new Size(13, 15);
            label3.TabIndex = 2;
            label3.Text = "3";
            // 
            // label4
            // 
            label4.BackColor = Color.Black;
            label4.Location = new Point(873, 22);
            label4.Name = "label4";
            label4.Size = new Size(31, 617);
            label4.TabIndex = 3;
            // 
            // ball
            // 
            ball.BackColor = Color.Red;
            ball.Location = new Point(384, 213);
            ball.Name = "ball";
            ball.Size = new Size(24, 23);
            ball.TabIndex = 4;
            ball.UseVisualStyleBackColor = false;
            // 
            // kontrol
            // 
            kontrol.BackColor = Color.Black;
            kontrol.Location = new Point(445, 493);
            kontrol.Name = "kontrol";
            kontrol.Size = new Size(75, 23);
            kontrol.TabIndex = 6;
            kontrol.UseVisualStyleBackColor = false;
            kontrol.MouseMove += kontrol_MouseMove;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.happy_154611_1280;
            pictureBox1.Location = new Point(969, 80);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(114, 195);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1285, 701);
            Controls.Add(pictureBox1);
            Controls.Add(kontrol);
            Controls.Add(ball);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button ball;
        private Button kontrol;
        private System.Windows.Forms.Timer timer1;
        private PictureBox pictureBox1;
    }
}
