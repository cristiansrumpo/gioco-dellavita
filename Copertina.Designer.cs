namespace gioco_dellavita
{
    partial class Copertina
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Copertina));
            this.btn_vaialtabellone = new System.Windows.Forms.Button();
            this.pct_copertinagioco = new System.Windows.Forms.PictureBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lbl_giocatori = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pct_copertinagioco)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_vaialtabellone
            // 
            this.btn_vaialtabellone.Location = new System.Drawing.Point(12, 542);
            this.btn_vaialtabellone.Name = "btn_vaialtabellone";
            this.btn_vaialtabellone.Size = new System.Drawing.Size(187, 94);
            this.btn_vaialtabellone.TabIndex = 0;
            this.btn_vaialtabellone.Text = "Premi per andare al tabellone ";
            this.btn_vaialtabellone.UseVisualStyleBackColor = true;
            this.btn_vaialtabellone.Click += new System.EventHandler(this.button1_Click);
            // 
            // pct_copertinagioco
            // 
            this.pct_copertinagioco.Image = ((System.Drawing.Image)(resources.GetObject("pct_copertinagioco.Image")));
            this.pct_copertinagioco.Location = new System.Drawing.Point(12, 12);
            this.pct_copertinagioco.Name = "pct_copertinagioco";
            this.pct_copertinagioco.Size = new System.Drawing.Size(755, 524);
            this.pct_copertinagioco.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_copertinagioco.TabIndex = 1;
            this.pct_copertinagioco.TabStop = false;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(773, 41);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(149, 20);
            this.textBox1.TabIndex = 2;
            // 
            // lbl_giocatori
            // 
            this.lbl_giocatori.AutoSize = true;
            this.lbl_giocatori.Location = new System.Drawing.Point(773, 12);
            this.lbl_giocatori.Name = "lbl_giocatori";
            this.lbl_giocatori.Size = new System.Drawing.Size(113, 26);
            this.lbl_giocatori.TabIndex = 3;
            this.lbl_giocatori.Text = "Dimmi quanti giocatori \r\nvogliono giocare";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(773, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "label1";
            // 
            // Copertina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 648);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_giocatori);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.pct_copertinagioco);
            this.Controls.Add(this.btn_vaialtabellone);
            this.Name = "Copertina";
            this.Text = "Copertina";
            ((System.ComponentModel.ISupportInitialize)(this.pct_copertinagioco)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_vaialtabellone;
        private System.Windows.Forms.PictureBox pct_copertinagioco;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lbl_giocatori;
        private System.Windows.Forms.Label label1;
    }
}