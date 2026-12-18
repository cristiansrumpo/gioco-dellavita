namespace gioco_dellavita
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btn_dado = new System.Windows.Forms.Button();
            this.pct_dado2 = new System.Windows.Forms.PictureBox();
            this.pct_dado1 = new System.Windows.Forms.PictureBox();
            this.pct_tabellone = new System.Windows.Forms.PictureBox();
            this.lbl_sommadadi = new System.Windows.Forms.Label();
            this.pct_macchinarossa = new System.Windows.Forms.PictureBox();
            this.pct_macchinaverde = new System.Windows.Forms.PictureBox();
            this.pct_macchinablu = new System.Windows.Forms.PictureBox();
            this.pct_macchinagialla = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_tabellone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinarossa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinaverde)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinablu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinagialla)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_dado
            // 
            this.btn_dado.Location = new System.Drawing.Point(837, 606);
            this.btn_dado.Name = "btn_dado";
            this.btn_dado.Size = new System.Drawing.Size(140, 50);
            this.btn_dado.TabIndex = 1;
            this.btn_dado.Text = "PREMI PER GIRARE IL DADO";
            this.btn_dado.UseVisualStyleBackColor = true;
            this.btn_dado.Click += new System.EventHandler(this.btn_dado_Click);
            // 
            // pct_dado2
            // 
            this.pct_dado2.Image = global::gioco_dellavita.Properties.Resources.dice6;
            this.pct_dado2.Location = new System.Drawing.Point(850, 524);
            this.pct_dado2.Name = "pct_dado2";
            this.pct_dado2.Size = new System.Drawing.Size(95, 76);
            this.pct_dado2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_dado2.TabIndex = 3;
            this.pct_dado2.TabStop = false;
            // 
            // pct_dado1
            // 
            this.pct_dado1.Image = global::gioco_dellavita.Properties.Resources.dice5;
            this.pct_dado1.Location = new System.Drawing.Point(850, 424);
            this.pct_dado1.Name = "pct_dado1";
            this.pct_dado1.Size = new System.Drawing.Size(95, 94);
            this.pct_dado1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_dado1.TabIndex = 2;
            this.pct_dado1.TabStop = false;
            // 
            // pct_tabellone
            // 
            this.pct_tabellone.Image = ((System.Drawing.Image)(resources.GetObject("pct_tabellone.Image")));
            this.pct_tabellone.Location = new System.Drawing.Point(-5, 1);
            this.pct_tabellone.Name = "pct_tabellone";
            this.pct_tabellone.Size = new System.Drawing.Size(836, 655);
            this.pct_tabellone.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_tabellone.TabIndex = 0;
            this.pct_tabellone.TabStop = false;
            // 
            // lbl_sommadadi
            // 
            this.lbl_sommadadi.AutoSize = true;
            this.lbl_sommadadi.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sommadadi.Location = new System.Drawing.Point(834, 399);
            this.lbl_sommadadi.Name = "lbl_sommadadi";
            this.lbl_sommadadi.Size = new System.Drawing.Size(118, 16);
            this.lbl_sommadadi.TabIndex = 4;
            this.lbl_sommadadi.Text = "la somma dei dadi è:";
            // 
            // pct_macchinarossa
            // 
            this.pct_macchinarossa.Image = ((System.Drawing.Image)(resources.GetObject("pct_macchinarossa.Image")));
            this.pct_macchinarossa.Location = new System.Drawing.Point(605, 46);
            this.pct_macchinarossa.Name = "pct_macchinarossa";
            this.pct_macchinarossa.Size = new System.Drawing.Size(67, 52);
            this.pct_macchinarossa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_macchinarossa.TabIndex = 5;
            this.pct_macchinarossa.TabStop = false;
            // 
            // pct_macchinaverde
            // 
            this.pct_macchinaverde.Image = ((System.Drawing.Image)(resources.GetObject("pct_macchinaverde.Image")));
            this.pct_macchinaverde.Location = new System.Drawing.Point(669, 46);
            this.pct_macchinaverde.Name = "pct_macchinaverde";
            this.pct_macchinaverde.Size = new System.Drawing.Size(64, 52);
            this.pct_macchinaverde.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_macchinaverde.TabIndex = 6;
            this.pct_macchinaverde.TabStop = false;
            // 
            // pct_macchinablu
            // 
            this.pct_macchinablu.Image = ((System.Drawing.Image)(resources.GetObject("pct_macchinablu.Image")));
            this.pct_macchinablu.Location = new System.Drawing.Point(547, 46);
            this.pct_macchinablu.Name = "pct_macchinablu";
            this.pct_macchinablu.Size = new System.Drawing.Size(61, 52);
            this.pct_macchinablu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_macchinablu.TabIndex = 7;
            this.pct_macchinablu.TabStop = false;
            // 
            // pct_macchinagialla
            // 
            this.pct_macchinagialla.Image = ((System.Drawing.Image)(resources.GetObject("pct_macchinagialla.Image")));
            this.pct_macchinagialla.Location = new System.Drawing.Point(490, 46);
            this.pct_macchinagialla.Name = "pct_macchinagialla";
            this.pct_macchinagialla.Size = new System.Drawing.Size(57, 52);
            this.pct_macchinagialla.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_macchinagialla.TabIndex = 8;
            this.pct_macchinagialla.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 668);
            this.Controls.Add(this.pct_macchinagialla);
            this.Controls.Add(this.pct_macchinablu);
            this.Controls.Add(this.pct_macchinaverde);
            this.Controls.Add(this.pct_macchinarossa);
            this.Controls.Add(this.lbl_sommadadi);
            this.Controls.Add(this.pct_dado2);
            this.Controls.Add(this.pct_dado1);
            this.Controls.Add(this.btn_dado);
            this.Controls.Add(this.pct_tabellone);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_tabellone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinarossa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinaverde)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinablu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_macchinagialla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pct_tabellone;
        private System.Windows.Forms.Button btn_dado;
        private System.Windows.Forms.PictureBox pct_dado1;
        private System.Windows.Forms.PictureBox pct_dado2;
        private System.Windows.Forms.Label lbl_sommadadi;
        private System.Windows.Forms.PictureBox pct_macchinarossa;
        private System.Windows.Forms.PictureBox pct_macchinaverde;
        private System.Windows.Forms.PictureBox pct_macchinablu;
        private System.Windows.Forms.PictureBox pct_macchinagialla;
    }
}

