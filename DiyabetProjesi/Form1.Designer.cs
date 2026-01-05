namespace DiyabetProjesi
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBoxGraph = new System.Windows.Forms.PictureBox();
            this.btnGlucoseBMI = new System.Windows.Forms.Button();
            this.dataGridViewResults = new System.Windows.Forms.DataGridView();
            this.btnResults = new System.Windows.Forms.Button();
            this.btnAgeDPF = new System.Windows.Forms.Button();
            this.btnInsulinGlucose = new System.Windows.Forms.Button();
            this.btnPregnancy = new System.Windows.Forms.Button();
            this.btnAgeGroup = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPregnancies = new System.Windows.Forms.TextBox();
            this.txtGlucose = new System.Windows.Forms.TextBox();
            this.txtBloodPressure = new System.Windows.Forms.TextBox();
            this.txtSkinThickness = new System.Windows.Forms.TextBox();
            this.txtInsulin = new System.Windows.Forms.TextBox();
            this.txtBMI = new System.Windows.Forms.TextBox();
            this.txtDPF = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnPredict = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelPredict = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGraph)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResults)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelPredict.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxGraph
            // 
            this.pictureBoxGraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxGraph.Location = new System.Drawing.Point(520, 50);
            this.pictureBoxGraph.Name = "pictureBoxGraph";
            this.pictureBoxGraph.Size = new System.Drawing.Size(830, 499);
            this.pictureBoxGraph.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxGraph.TabIndex = 0;
            this.pictureBoxGraph.TabStop = false;
            this.pictureBoxGraph.Click += new System.EventHandler(this.pictureBoxGraph_Click);
            // 
            // btnGlucoseBMI
            // 
            this.btnGlucoseBMI.BackColor = System.Drawing.Color.Turquoise;
            this.btnGlucoseBMI.FlatAppearance.BorderSize = 0;
            this.btnGlucoseBMI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGlucoseBMI.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGlucoseBMI.Location = new System.Drawing.Point(20, 70);
            this.btnGlucoseBMI.Name = "btnGlucoseBMI";
            this.btnGlucoseBMI.Size = new System.Drawing.Size(180, 40);
            this.btnGlucoseBMI.TabIndex = 1;
            this.btnGlucoseBMI.Text = "Glucose - BMI Grafiği";
            this.btnGlucoseBMI.UseVisualStyleBackColor = false;
            this.btnGlucoseBMI.Click += new System.EventHandler(this.btnGlucoseBMI_Click);
            // 
            // dataGridViewResults
            // 
            this.dataGridViewResults.AllowUserToAddRows = false;
            this.dataGridViewResults.AllowUserToDeleteRows = false;
            this.dataGridViewResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewResults.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResults.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridViewResults.Location = new System.Drawing.Point(0, 427);
            this.dataGridViewResults.Name = "dataGridViewResults";
            this.dataGridViewResults.ReadOnly = true;
            this.dataGridViewResults.RowHeadersVisible = false;
            this.dataGridViewResults.RowHeadersWidth = 51;
            this.dataGridViewResults.RowTemplate.Height = 24;
            this.dataGridViewResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewResults.Size = new System.Drawing.Size(1077, 240);
            this.dataGridViewResults.TabIndex = 2;
            this.dataGridViewResults.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewResults_CellContentClick);
            // 
            // btnResults
            // 
            this.btnResults.BackColor = System.Drawing.Color.Turquoise;
            this.btnResults.FlatAppearance.BorderSize = 0;
            this.btnResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResults.Location = new System.Drawing.Point(20, 320);
            this.btnResults.Name = "btnResults";
            this.btnResults.Size = new System.Drawing.Size(180, 40);
            this.btnResults.TabIndex = 3;
            this.btnResults.Text = "Sonuçları Göster";
            this.btnResults.UseVisualStyleBackColor = false;
            this.btnResults.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnAgeDPF
            // 
            this.btnAgeDPF.BackColor = System.Drawing.Color.Turquoise;
            this.btnAgeDPF.FlatAppearance.BorderSize = 0;
            this.btnAgeDPF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgeDPF.Location = new System.Drawing.Point(20, 120);
            this.btnAgeDPF.Name = "btnAgeDPF";
            this.btnAgeDPF.Size = new System.Drawing.Size(180, 40);
            this.btnAgeDPF.TabIndex = 4;
            this.btnAgeDPF.Text = "Yaş - Genetik (DPF)";
            this.btnAgeDPF.UseVisualStyleBackColor = false;
            this.btnAgeDPF.Click += new System.EventHandler(this.btnAgeDPF_Click);
            // 
            // btnInsulinGlucose
            // 
            this.btnInsulinGlucose.BackColor = System.Drawing.Color.Turquoise;
            this.btnInsulinGlucose.FlatAppearance.BorderSize = 0;
            this.btnInsulinGlucose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsulinGlucose.Location = new System.Drawing.Point(20, 170);
            this.btnInsulinGlucose.Name = "btnInsulinGlucose";
            this.btnInsulinGlucose.Size = new System.Drawing.Size(180, 40);
            this.btnInsulinGlucose.TabIndex = 5;
            this.btnInsulinGlucose.Text = "Insulin - Glucose";
            this.btnInsulinGlucose.UseVisualStyleBackColor = false;
            this.btnInsulinGlucose.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnPregnancy
            // 
            this.btnPregnancy.BackColor = System.Drawing.Color.Turquoise;
            this.btnPregnancy.FlatAppearance.BorderSize = 0;
            this.btnPregnancy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPregnancy.Location = new System.Drawing.Point(20, 220);
            this.btnPregnancy.Name = "btnPregnancy";
            this.btnPregnancy.Size = new System.Drawing.Size(180, 40);
            this.btnPregnancy.TabIndex = 6;
            this.btnPregnancy.Text = "Gebelik - Diyabet";
            this.btnPregnancy.UseVisualStyleBackColor = false;
            this.btnPregnancy.Click += new System.EventHandler(this.btnPregnancy_Click);
            // 
            // btnAgeGroup
            // 
            this.btnAgeGroup.BackColor = System.Drawing.Color.Turquoise;
            this.btnAgeGroup.FlatAppearance.BorderSize = 0;
            this.btnAgeGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgeGroup.Location = new System.Drawing.Point(20, 270);
            this.btnAgeGroup.Name = "btnAgeGroup";
            this.btnAgeGroup.Size = new System.Drawing.Size(180, 40);
            this.btnAgeGroup.TabIndex = 7;
            this.btnAgeGroup.Text = "Yaş Grupları";
            this.btnAgeGroup.UseVisualStyleBackColor = false;
            this.btnAgeGroup.Click += new System.EventHandler(this.btnAgeGroup_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Gebelik Sayısı";
            // 
            // txtPregnancies
            // 
            this.txtPregnancies.Location = new System.Drawing.Point(200, 54);
            this.txtPregnancies.Name = "txtPregnancies";
            this.txtPregnancies.Size = new System.Drawing.Size(220, 22);
            this.txtPregnancies.TabIndex = 9;
            this.toolTip1.SetToolTip(this.txtPregnancies, "Gebelik sayısını giriniz");
            // 
            // txtGlucose
            // 
            this.txtGlucose.Location = new System.Drawing.Point(200, 89);
            this.txtGlucose.Name = "txtGlucose";
            this.txtGlucose.Size = new System.Drawing.Size(220, 22);
            this.txtGlucose.TabIndex = 10;
            this.toolTip1.SetToolTip(this.txtGlucose, "70 – 300 arası değer giriniz");
            this.txtGlucose.TextChanged += new System.EventHandler(this.txtGlucose_TextChanged);
            this.txtGlucose.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGlucose_KeyPress);
            // 
            // txtBloodPressure
            // 
            this.txtBloodPressure.Location = new System.Drawing.Point(200, 305);
            this.txtBloodPressure.Name = "txtBloodPressure";
            this.txtBloodPressure.Size = new System.Drawing.Size(220, 22);
            this.txtBloodPressure.TabIndex = 11;
            this.toolTip1.SetToolTip(this.txtBloodPressure, "40 – 200 arası");
            // 
            // txtSkinThickness
            // 
            this.txtSkinThickness.Location = new System.Drawing.Point(200, 270);
            this.txtSkinThickness.Name = "txtSkinThickness";
            this.txtSkinThickness.Size = new System.Drawing.Size(220, 22);
            this.txtSkinThickness.TabIndex = 12;
            this.toolTip1.SetToolTip(this.txtSkinThickness, "0 – 100 arası");
            // 
            // txtInsulin
            // 
            this.txtInsulin.Location = new System.Drawing.Point(200, 235);
            this.txtInsulin.Name = "txtInsulin";
            this.txtInsulin.Size = new System.Drawing.Size(220, 22);
            this.txtInsulin.TabIndex = 13;
            this.toolTip1.SetToolTip(this.txtInsulin, "0 – 900 arası");
            this.txtInsulin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInsulin_KeyPress);
            // 
            // txtBMI
            // 
            this.txtBMI.Location = new System.Drawing.Point(200, 127);
            this.txtBMI.Name = "txtBMI";
            this.txtBMI.Size = new System.Drawing.Size(220, 22);
            this.txtBMI.TabIndex = 14;
            this.toolTip1.SetToolTip(this.txtBMI, "Örn: 27.5");
            this.txtBMI.TextChanged += new System.EventHandler(this.txtBMI_TextChanged);
            this.txtBMI.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBMI_KeyPress);
            // 
            // txtDPF
            // 
            this.txtDPF.Location = new System.Drawing.Point(200, 200);
            this.txtDPF.Name = "txtDPF";
            this.txtDPF.Size = new System.Drawing.Size(220, 22);
            this.txtDPF.TabIndex = 15;
            this.toolTip1.SetToolTip(this.txtDPF, "0.0 – 2.5 arası");
            this.txtDPF.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDPF_KeyPress);
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(200, 159);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(220, 22);
            this.txtAge.TabIndex = 16;
            this.toolTip1.SetToolTip(this.txtAge, "1 – 120 arası");
            this.txtAge.TextChanged += new System.EventHandler(this.txtAge_TextChanged);
            this.txtAge.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAge_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 16);
            this.label2.TabIndex = 17;
            this.label2.Text = "Kan Şekeri (Glukoz)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 305);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "Kan Basıncı";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 270);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 16);
            this.label4.TabIndex = 19;
            this.label4.Text = "Cilt Kalınlığı";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 235);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 16);
            this.label5.TabIndex = 20;
            this.label5.Text = "İnsülin Seviyesi";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(20, 130);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 16);
            this.label6.TabIndex = 21;
            this.label6.Text = "Vücut Kitle İndeksi (BMI)";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 200);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(174, 16);
            this.label7.TabIndex = 22;
            this.label7.Text = "Diabetes Pedigree Function";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 165);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(31, 16);
            this.label8.TabIndex = 23;
            this.label8.Text = "Yaş";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // btnPredict
            // 
            this.btnPredict.BackColor = System.Drawing.Color.Turquoise;
            this.btnPredict.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPredict.ForeColor = System.Drawing.Color.White;
            this.btnPredict.Location = new System.Drawing.Point(200, 358);
            this.btnPredict.Name = "btnPredict";
            this.btnPredict.Size = new System.Drawing.Size(220, 45);
            this.btnPredict.TabIndex = 24;
            this.btnPredict.Text = "TAHMİN ET";
            this.btnPredict.UseVisualStyleBackColor = false;
            this.btnPredict.Click += new System.EventHandler(this.btnPredict_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(5, 474);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(415, 38);
            this.lblResult.TabIndex = 25;
            this.lblResult.Text = "SONUÇ BURADA GÖSTERİLECEK";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblResult.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(529, 17);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(385, 28);
            this.label9.TabIndex = 26;
            this.label9.Text = "En İyi Model: Random Forest (F1-Score)";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.MidnightBlue;
            this.panelMenu.Controls.Add(this.label11);
            this.panelMenu.Controls.Add(this.btnGlucoseBMI);
            this.panelMenu.Controls.Add(this.btnResults);
            this.panelMenu.Controls.Add(this.btnAgeDPF);
            this.panelMenu.Controls.Add(this.btnInsulinGlucose);
            this.panelMenu.Controls.Add(this.btnPregnancy);
            this.panelMenu.Controls.Add(this.btnAgeGroup);
            this.panelMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.panelMenu.ForeColor = System.Drawing.Color.White;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(220, 737);
            this.panelMenu.TabIndex = 27;
            this.panelMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(61, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(83, 31);
            this.label11.TabIndex = 8;
            this.label11.Text = "MENÜ";
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.Thistle;
            this.panelTop.Controls.Add(this.label10);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(220, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1077, 70);
            this.panelTop.TabIndex = 28;
            this.panelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTop_Paint);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Thistle;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(20, 20);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(517, 38);
            this.label10.TabIndex = 0;
            this.label10.Text = "Diyabet Risk Tahmin ve Analiz Sistemi";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.panelPredict);
            this.panelContent.Controls.Add(this.label9);
            this.panelContent.Controls.Add(this.pictureBoxGraph);
            this.panelContent.Controls.Add(this.dataGridViewResults);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(220, 70);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1077, 667);
            this.panelContent.TabIndex = 29;
            // 
            // panelPredict
            // 
            this.panelPredict.BackColor = System.Drawing.Color.Gainsboro;
            this.panelPredict.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPredict.Controls.Add(this.label12);
            this.panelPredict.Controls.Add(this.btnPredict);
            this.panelPredict.Controls.Add(this.lblResult);
            this.panelPredict.Controls.Add(this.txtPregnancies);
            this.panelPredict.Controls.Add(this.label8);
            this.panelPredict.Controls.Add(this.label1);
            this.panelPredict.Controls.Add(this.txtAge);
            this.panelPredict.Controls.Add(this.label2);
            this.panelPredict.Controls.Add(this.txtGlucose);
            this.panelPredict.Controls.Add(this.label3);
            this.panelPredict.Controls.Add(this.txtBloodPressure);
            this.panelPredict.Controls.Add(this.label4);
            this.panelPredict.Controls.Add(this.txtDPF);
            this.panelPredict.Controls.Add(this.label7);
            this.panelPredict.Controls.Add(this.txtSkinThickness);
            this.panelPredict.Controls.Add(this.label5);
            this.panelPredict.Controls.Add(this.txtBMI);
            this.panelPredict.Controls.Add(this.label6);
            this.panelPredict.Controls.Add(this.txtInsulin);
            this.panelPredict.Location = new System.Drawing.Point(27, 17);
            this.panelPredict.Name = "panelPredict";
            this.panelPredict.Size = new System.Drawing.Size(487, 611);
            this.panelPredict.TabIndex = 27;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label12.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label12.Location = new System.Drawing.Point(20, 15);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(218, 28);
            this.label12.TabIndex = 0;
            this.label12.Text = "Diyabet Riski Tahmini";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1297, 737);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelMenu);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Diyabet Risk Tahmin ve Analiz Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGraph)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResults)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelPredict.ResumeLayout(false);
            this.panelPredict.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxGraph;
        private System.Windows.Forms.Button btnGlucoseBMI;
        private System.Windows.Forms.DataGridView dataGridViewResults;
        private System.Windows.Forms.Button btnResults;
        private System.Windows.Forms.Button btnAgeDPF;
        private System.Windows.Forms.Button btnInsulinGlucose;
        private System.Windows.Forms.Button btnPregnancy;
        private System.Windows.Forms.Button btnAgeGroup;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPregnancies;
        private System.Windows.Forms.TextBox txtGlucose;
        private System.Windows.Forms.TextBox txtBloodPressure;
        private System.Windows.Forms.TextBox txtSkinThickness;
        private System.Windows.Forms.TextBox txtInsulin;
        private System.Windows.Forms.TextBox txtBMI;
        private System.Windows.Forms.TextBox txtDPF;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnPredict;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelPredict;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

