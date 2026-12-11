namespace balistica
{
    partial class Form1
    {
        /// <summary>
        /// Variavel de designer necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estao sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessario descartar os recursos gerenciados; caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codigo gerado pelo Windows Form Designer

        /// <summary>
        /// Metodo necessario para suporte ao Designer - nao modifique 
        /// o conteudo deste metodo com o editor de codigo.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelControls = new System.Windows.Forms.Panel();
            this.panelAccentTop = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.panelInputsCard = new System.Windows.Forms.Panel();
            this.labelX = new System.Windows.Forms.Label();
            this.textBoxX = new System.Windows.Forms.TextBox();
            this.labelY = new System.Windows.Forms.Label();
            this.textBoxY = new System.Windows.Forms.TextBox();
            this.buttonFire = new System.Windows.Forms.Button();
            this.buttonReset = new System.Windows.Forms.Button();
            this.labelHint = new System.Windows.Forms.Label();
            this.panelTelemetry = new System.Windows.Forms.Panel();
            this.panelTelemetryAccent = new System.Windows.Forms.Panel();
            this.labelStats = new System.Windows.Forms.Label();
            this.pictureBoxCatapult = new System.Windows.Forms.PictureBox();
            this.pictureBoxBullet = new System.Windows.Forms.PictureBox();
            this.timerSimulation = new System.Windows.Forms.Timer(this.components);
            this.panelControls.SuspendLayout();
            this.panelInputsCard.SuspendLayout();
            this.panelTelemetry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCatapult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBullet)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControls (Barra lateral direita)
            // 
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(28)))), ((int)(((byte)(42)))));
            this.panelControls.Controls.Add(this.labelHint);
            this.panelControls.Controls.Add(this.buttonReset);
            this.panelControls.Controls.Add(this.buttonFire);
            this.panelControls.Controls.Add(this.panelInputsCard);
            this.panelControls.Controls.Add(this.labelSubtitle);
            this.panelControls.Controls.Add(this.labelTitle);
            this.panelControls.Controls.Add(this.panelAccentTop);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelControls.Location = new System.Drawing.Point(850, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(270, 620);
            this.panelControls.TabIndex = 0;
            // 
            // panelAccentTop
            // 
            this.panelAccentTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.panelAccentTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccentTop.Location = new System.Drawing.Point(0, 0);
            this.panelAccentTop.Name = "panelAccentTop";
            this.panelAccentTop.Size = new System.Drawing.Size(270, 5);
            this.panelAccentTop.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(22, 24);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(185, 25);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "PAINEL BALÍSTICO";
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.AutoSize = true;
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular);
            this.labelSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.labelSubtitle.Location = new System.Drawing.Point(24, 52);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(148, 15);
            this.labelSubtitle.TabIndex = 2;
            this.labelSubtitle.Text = "Parâmetros de Lançamento";
            // 
            // panelInputsCard
            // 
            this.panelInputsCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.panelInputsCard.Controls.Add(this.textBoxY);
            this.panelInputsCard.Controls.Add(this.labelY);
            this.panelInputsCard.Controls.Add(this.textBoxX);
            this.panelInputsCard.Controls.Add(this.labelX);
            this.panelInputsCard.Location = new System.Drawing.Point(22, 86);
            this.panelInputsCard.Name = "panelInputsCard";
            this.panelInputsCard.Size = new System.Drawing.Size(226, 190);
            this.panelInputsCard.TabIndex = 3;
            // 
            // labelX
            // 
            this.labelX.AutoSize = true;
            this.labelX.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.labelX.Location = new System.Drawing.Point(16, 18);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(113, 15);
            this.labelX.TabIndex = 0;
            this.labelX.Text = "Velocidade X (m/s)";
            // 
            // textBoxX
            // 
            this.textBoxX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.textBoxX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxX.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.textBoxX.ForeColor = System.Drawing.Color.White;
            this.textBoxX.Location = new System.Drawing.Point(16, 40);
            this.textBoxX.Name = "textBoxX";
            this.textBoxX.Size = new System.Drawing.Size(194, 26);
            this.textBoxX.TabIndex = 1;
            this.textBoxX.Text = "20.0";
            // 
            // labelY
            // 
            this.labelY.AutoSize = true;
            this.labelY.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.labelY.Location = new System.Drawing.Point(16, 98);
            this.labelY.Name = "labelY";
            this.labelY.Size = new System.Drawing.Size(113, 15);
            this.labelY.TabIndex = 2;
            this.labelY.Text = "Velocidade Y (m/s)";
            // 
            // textBoxY
            // 
            this.textBoxY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.textBoxY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxY.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.textBoxY.ForeColor = System.Drawing.Color.White;
            this.textBoxY.Location = new System.Drawing.Point(16, 120);
            this.textBoxY.Name = "textBoxY";
            this.textBoxY.Size = new System.Drawing.Size(194, 26);
            this.textBoxY.TabIndex = 3;
            this.textBoxY.Text = "25.0";
            // 
            // buttonFire
            // 
            this.buttonFire.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.buttonFire.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonFire.FlatAppearance.BorderSize = 0;
            this.buttonFire.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFire.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.buttonFire.ForeColor = System.Drawing.Color.White;
            this.buttonFire.Location = new System.Drawing.Point(22, 298);
            this.buttonFire.Name = "buttonFire";
            this.buttonFire.Size = new System.Drawing.Size(226, 46);
            this.buttonFire.TabIndex = 4;
            this.buttonFire.Text = "DISPARAR PROJÉTIL";
            this.buttonFire.UseVisualStyleBackColor = false;
            this.buttonFire.Click += new System.EventHandler(this.buttonFire_Click);
            // 
            // buttonReset
            // 
            this.buttonReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.buttonReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.buttonReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonReset.Location = new System.Drawing.Point(22, 356);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(226, 40);
            this.buttonReset.TabIndex = 5;
            this.buttonReset.Text = "REINICIAR";
            this.buttonReset.UseVisualStyleBackColor = false;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // labelHint
            // 
            this.labelHint.AutoSize = true;
            this.labelHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.labelHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.labelHint.Location = new System.Drawing.Point(22, 555);
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(173, 30);
            this.labelHint.TabIndex = 6;
            this.labelHint.Text = "Gravidade: 9,81 m/s²\r\nGrade da arena: 10m por divisão";
            // 
            // panelTelemetry (HUD superior de telemetria)
            // 
            this.panelTelemetry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(28)))), ((int)(((byte)(42)))));
            this.panelTelemetry.Controls.Add(this.labelStats);
            this.panelTelemetry.Controls.Add(this.panelTelemetryAccent);
            this.panelTelemetry.Location = new System.Drawing.Point(24, 18);
            this.panelTelemetry.Name = "panelTelemetry";
            this.panelTelemetry.Size = new System.Drawing.Size(802, 46);
            this.panelTelemetry.TabIndex = 1;
            // 
            // panelTelemetryAccent
            // 
            this.panelTelemetryAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.panelTelemetryAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTelemetryAccent.Location = new System.Drawing.Point(0, 0);
            this.panelTelemetryAccent.Name = "panelTelemetryAccent";
            this.panelTelemetryAccent.Size = new System.Drawing.Size(6, 46);
            this.panelTelemetryAccent.TabIndex = 0;
            // 
            // labelStats
            // 
            this.labelStats.AutoSize = true;
            this.labelStats.BackColor = System.Drawing.Color.Transparent;
            this.labelStats.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.labelStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.labelStats.Location = new System.Drawing.Point(18, 15);
            this.labelStats.Name = "labelStats";
            this.labelStats.Size = new System.Drawing.Size(343, 17);
            this.labelStats.TabIndex = 1;
            this.labelStats.Text = "Gravidade: 9.81 m/s² | Pronto para disparar";
            // 
            // pictureBoxCatapult
            // 
            this.pictureBoxCatapult.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxCatapult.Location = new System.Drawing.Point(40, 465);
            this.pictureBoxCatapult.Name = "pictureBoxCatapult";
            this.pictureBoxCatapult.Size = new System.Drawing.Size(110, 125);
            this.pictureBoxCatapult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxCatapult.TabIndex = 3;
            this.pictureBoxCatapult.TabStop = false;
            // 
            // pictureBoxBullet
            // 
            this.pictureBoxBullet.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxBullet.Location = new System.Drawing.Point(115, 485);
            this.pictureBoxBullet.Name = "pictureBoxBullet";
            this.pictureBoxBullet.Size = new System.Drawing.Size(42, 38);
            this.pictureBoxBullet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxBullet.TabIndex = 4;
            this.pictureBoxBullet.TabStop = false;
            // 
            // timerSimulation
            // 
            this.timerSimulation.Interval = 16;
            this.timerSimulation.Tick += new System.EventHandler(this.timerSimulation_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1120, 620);
            this.Controls.Add(this.pictureBoxBullet);
            this.Controls.Add(this.pictureBoxCatapult);
            this.Controls.Add(this.panelTelemetry);
            this.Controls.Add(this.panelControls);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Laboratório de Balística - Melanpulta";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.panelInputsCard.ResumeLayout(false);
            this.panelInputsCard.PerformLayout();
            this.panelTelemetry.ResumeLayout(false);
            this.panelTelemetry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCatapult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBullet)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Panel panelAccentTop;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Panel panelInputsCard;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.TextBox textBoxX;
        private System.Windows.Forms.Label labelY;
        private System.Windows.Forms.TextBox textBoxY;
        private System.Windows.Forms.Button buttonFire;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Label labelHint;
        private System.Windows.Forms.Panel panelTelemetry;
        private System.Windows.Forms.Panel panelTelemetryAccent;
        private System.Windows.Forms.Label labelStats;
        private System.Windows.Forms.PictureBox pictureBoxCatapult;
        private System.Windows.Forms.PictureBox pictureBoxBullet;
        private System.Windows.Forms.Timer timerSimulation;
    }
}