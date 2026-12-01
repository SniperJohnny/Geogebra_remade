namespace Function_Shower_inside_of_diagramm
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new Function_Shower_inside_of_diagramm.GraphPictureBox();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtFunction = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.lblExamples = new System.Windows.Forms.Label();
            this.cmbExamples = new System.Windows.Forms.ComboBox();
            this.groupKeyboard = new System.Windows.Forms.GroupBox();
            this.flowKeyboard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSyntax = new System.Windows.Forms.Label();
            this.btnCheatSheet = new System.Windows.Forms.Button();
            this.btnTutorial = new System.Windows.Forms.Button();
            this.btnAbout = new System.Windows.Forms.Button();
            this.btnZoomIn = new System.Windows.Forms.Button();
            this.btnZoomOut = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblZoom = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupKeyboard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1032, 820);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
            this.pictureBox1.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseWheel);
            // 
            // panelRight
            // 
            this.panelRight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelRight.BackColor = System.Drawing.SystemColors.Control;
            this.panelRight.Controls.Add(this.lblTitle);
            this.panelRight.Controls.Add(this.txtFunction);
            this.panelRight.Controls.Add(this.lblError);
            this.panelRight.Controls.Add(this.lblExamples);
            this.panelRight.Controls.Add(this.cmbExamples);
            this.panelRight.Controls.Add(this.groupKeyboard);
            this.panelRight.Controls.Add(this.lblSyntax);
            this.panelRight.Controls.Add(this.btnCheatSheet);
            this.panelRight.Controls.Add(this.btnTutorial);
            this.panelRight.Controls.Add(this.btnAbout);
            this.panelRight.Controls.Add(this.btnZoomIn);
            this.panelRight.Controls.Add(this.btnZoomOut);
            this.panelRight.Controls.Add(this.btnReset);
            this.panelRight.Controls.Add(this.lblZoom);
            this.panelRight.Location = new System.Drawing.Point(1032, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(332, 820);
            this.panelRight.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(12, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(109, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Funktion f(x) =";
            // 
            // txtFunction
            // 
            this.txtFunction.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtFunction.Location = new System.Drawing.Point(12, 37);
            this.txtFunction.MaxLength = 200;
            this.txtFunction.Name = "txtFunction";
            this.txtFunction.PlaceholderText = "z. B. √(x) oder x²";
            this.txtFunction.Size = new System.Drawing.Size(306, 36);
            this.txtFunction.TabIndex = 1;
            this.txtFunction.Text = "√(x)";
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblError.ForeColor = System.Drawing.Color.Firebrick;
            this.lblError.Location = new System.Drawing.Point(12, 78);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(306, 44);
            this.lblError.TabIndex = 2;
            // 
            // lblExamples
            // 
            this.lblExamples.AutoSize = true;
            this.lblExamples.ForeColor = System.Drawing.Color.DimGray;
            this.lblExamples.Location = new System.Drawing.Point(12, 128);
            this.lblExamples.Name = "lblExamples";
            this.lblExamples.Size = new System.Drawing.Size(165, 15);
            this.lblExamples.TabIndex = 3;
            this.lblExamples.Text = "Beispiele zum Ausprobieren:";
            // 
            // cmbExamples
            // 
            this.cmbExamples.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExamples.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbExamples.Location = new System.Drawing.Point(12, 148);
            this.cmbExamples.Name = "cmbExamples";
            this.cmbExamples.Size = new System.Drawing.Size(306, 25);
            this.cmbExamples.TabIndex = 4;
            // 
            // groupKeyboard
            // 
            this.groupKeyboard.Controls.Add(this.flowKeyboard);
            this.groupKeyboard.Location = new System.Drawing.Point(12, 192);
            this.groupKeyboard.Name = "groupKeyboard";
            this.groupKeyboard.Size = new System.Drawing.Size(306, 252);
            this.groupKeyboard.TabIndex = 5;
            this.groupKeyboard.TabStop = false;
            this.groupKeyboard.Text = "Sonderzeichen";
            // 
            // flowKeyboard
            // 
            this.flowKeyboard.Location = new System.Drawing.Point(9, 22);
            this.flowKeyboard.Name = "flowKeyboard";
            this.flowKeyboard.Size = new System.Drawing.Size(288, 222);
            this.flowKeyboard.TabIndex = 0;
            this.flowKeyboard.WrapContents = true;
            // 
            // lblSyntax
            // 
            this.lblSyntax.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSyntax.ForeColor = System.Drawing.Color.DimGray;
            this.lblSyntax.Location = new System.Drawing.Point(12, 456);
            this.lblSyntax.Name = "lblSyntax";
            this.lblSyntax.Size = new System.Drawing.Size(306, 96);
            this.lblSyntax.TabIndex = 6;
            this.lblSyntax.Text = "Tippen zeichnet sofort.\r\n\r\nAlles erlaubt:  + − × ÷ ^ ( )\r\nZahlen, x, π, e   ·   |x| Betrag\r\n√  ∛  ∜  ·  x²  x³\r\nsin, cos, tan, ln, log, exp";
            // 
            // btnCheatSheet
            // 
            this.btnCheatSheet.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCheatSheet.Location = new System.Drawing.Point(12, 558);
            this.btnCheatSheet.Name = "btnCheatSheet";
            this.btnCheatSheet.Size = new System.Drawing.Size(306, 36);
            this.btnCheatSheet.TabIndex = 7;
            this.btnCheatSheet.Text = "Spickzettel – wie schreibe ich was?";
            this.btnCheatSheet.UseVisualStyleBackColor = true;
            this.btnCheatSheet.Click += new System.EventHandler(this.btnCheatSheet_Click);
            // 
            // btnTutorial
            // 
            this.btnTutorial.Location = new System.Drawing.Point(12, 598);
            this.btnTutorial.Name = "btnTutorial";
            this.btnTutorial.Size = new System.Drawing.Size(306, 30);
            this.btnTutorial.TabIndex = 8;
            this.btnTutorial.Text = "Erste Schritte (Tutorial)";
            this.btnTutorial.UseVisualStyleBackColor = true;
            this.btnTutorial.Click += new System.EventHandler(this.btnTutorial_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Location = new System.Drawing.Point(12, 634);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(306, 30);
            this.btnAbout.TabIndex = 9;
            this.btnAbout.Text = "Info & Updates";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // btnZoomIn
            // 
            this.btnZoomIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnZoomIn.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnZoomIn.Location = new System.Drawing.Point(12, 742);
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Size = new System.Drawing.Size(56, 30);
            this.btnZoomIn.TabIndex = 8;
            this.btnZoomIn.Text = "+";
            this.btnZoomIn.UseVisualStyleBackColor = true;
            this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);
            // 
            // btnZoomOut
            // 
            this.btnZoomOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnZoomOut.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnZoomOut.Location = new System.Drawing.Point(72, 742);
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Size = new System.Drawing.Size(56, 30);
            this.btnZoomOut.TabIndex = 9;
            this.btnZoomOut.Text = "−";
            this.btnZoomOut.UseVisualStyleBackColor = true;
            this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReset.Location = new System.Drawing.Point(134, 742);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(108, 30);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "Zurücksetzen";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblZoom
            // 
            this.lblZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblZoom.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblZoom.ForeColor = System.Drawing.Color.DimGray;
            this.lblZoom.Location = new System.Drawing.Point(12, 778);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(306, 20);
            this.lblZoom.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1364, 820);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.pictureBox1);
            this.MinimumSize = new System.Drawing.Size(900, 620);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Funktionen zeichnen – √, x² und mehr";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.groupKeyboard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Function_Shower_inside_of_diagramm.GraphPictureBox pictureBox1;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtFunction;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblExamples;
        private System.Windows.Forms.ComboBox cmbExamples;
        private System.Windows.Forms.GroupBox groupKeyboard;
        private System.Windows.Forms.FlowLayoutPanel flowKeyboard;
        private System.Windows.Forms.Label lblSyntax;
        private System.Windows.Forms.Button btnCheatSheet;
        private System.Windows.Forms.Button btnTutorial;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnZoomIn;
        private System.Windows.Forms.Button btnZoomOut;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblZoom;
    }
}
