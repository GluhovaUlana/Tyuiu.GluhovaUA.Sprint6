namespace Tyuiu.GluhovaUA.Sprint6.Task0.V19
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxCalculation_GUA = new GroupBox();
            pictureBoxFormula_GUA = new PictureBox();
            groupBoxCondition_GUA = new GroupBox();
            groupBoxInput_GUA = new GroupBox();
            labelVariable_GUA = new Label();
            textBoxPositionWinX_GUA = new TextBox();
            groupBoxConclusion_GUA = new GroupBox();
            groupBoxResult_GUA = new GroupBox();
            textBoxResult_GUA = new TextBox();
            buttonCalculate_GUA = new Button();
            buttonQuestion_GUA = new Button();
            groupBoxCalculation_GUA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_GUA).BeginInit();
            groupBoxCondition_GUA.SuspendLayout();
            groupBoxInput_GUA.SuspendLayout();
            groupBoxConclusion_GUA.SuspendLayout();
            groupBoxResult_GUA.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCalculation_GUA
            // 
            groupBoxCalculation_GUA.Controls.Add(pictureBoxFormula_GUA);
            groupBoxCalculation_GUA.Location = new Point(16, 19);
            groupBoxCalculation_GUA.Name = "groupBoxCalculation_GUA";
            groupBoxCalculation_GUA.Size = new Size(538, 190);
            groupBoxCalculation_GUA.TabIndex = 1;
            groupBoxCalculation_GUA.TabStop = false;
            groupBoxCalculation_GUA.Text = "Вычислить выражение по формуле";
            groupBoxCalculation_GUA.Enter += groupBoxCalculation_GUA_Enter;
            // 
            // pictureBoxFormula_GUA
            // 
            pictureBoxFormula_GUA.Image = (Image)resources.GetObject("pictureBoxFormula_GUA.Image");
            pictureBoxFormula_GUA.Location = new Point(305, 22);
            pictureBoxFormula_GUA.Name = "pictureBoxFormula_GUA";
            pictureBoxFormula_GUA.Size = new Size(219, 87);
            pictureBoxFormula_GUA.TabIndex = 1;
            pictureBoxFormula_GUA.TabStop = false;
            pictureBoxFormula_GUA.Click += pictureBoxFormula_GUA_Click;
            // 
            // groupBoxCondition_GUA
            // 
            groupBoxCondition_GUA.Controls.Add(groupBoxCalculation_GUA);
            groupBoxCondition_GUA.Location = new Point(36, 17);
            groupBoxCondition_GUA.Name = "groupBoxCondition_GUA";
            groupBoxCondition_GUA.Size = new Size(573, 227);
            groupBoxCondition_GUA.TabIndex = 1;
            groupBoxCondition_GUA.TabStop = false;
            groupBoxCondition_GUA.Text = "Условие ";
            groupBoxCondition_GUA.Enter += groupBox1_Enter;
            // 
            // groupBoxInput_GUA
            // 
            groupBoxInput_GUA.Controls.Add(labelVariable_GUA);
            groupBoxInput_GUA.Controls.Add(textBoxPositionWinX_GUA);
            groupBoxInput_GUA.Location = new Point(36, 260);
            groupBoxInput_GUA.Name = "groupBoxInput_GUA";
            groupBoxInput_GUA.Size = new Size(143, 100);
            groupBoxInput_GUA.TabIndex = 2;
            groupBoxInput_GUA.TabStop = false;
            groupBoxInput_GUA.Text = "Ввод данных";
            groupBoxInput_GUA.Enter += groupBoxInput_GUA_Enter;
            // 
            // labelVariable_GUA
            // 
            labelVariable_GUA.AutoSize = true;
            labelVariable_GUA.Location = new Point(6, 35);
            labelVariable_GUA.Name = "labelVariable_GUA";
            labelVariable_GUA.Size = new Size(89, 15);
            labelVariable_GUA.TabIndex = 6;
            labelVariable_GUA.Text = "Переменная Х:";
            labelVariable_GUA.Click += labelVariable_GUA_Click;
            // 
            // textBoxPositionWinX_GUA
            // 
            textBoxPositionWinX_GUA.Location = new Point(6, 62);
            textBoxPositionWinX_GUA.Name = "textBoxPositionWinX_GUA";
            textBoxPositionWinX_GUA.Size = new Size(100, 23);
            textBoxPositionWinX_GUA.TabIndex = 4;
            textBoxPositionWinX_GUA.TextChanged += textBoxPositionWinX_GUA_TextChanged;
            textBoxPositionWinX_GUA.KeyPress += textBoxVarA_KeyPress;
            // 
            // groupBoxConclusion_GUA
            // 
            groupBoxConclusion_GUA.Controls.Add(groupBoxResult_GUA);
            groupBoxConclusion_GUA.Location = new Point(185, 260);
            groupBoxConclusion_GUA.Name = "groupBoxConclusion_GUA";
            groupBoxConclusion_GUA.Size = new Size(424, 100);
            groupBoxConclusion_GUA.TabIndex = 3;
            groupBoxConclusion_GUA.TabStop = false;
            groupBoxConclusion_GUA.Text = "Вывод данных";
            groupBoxConclusion_GUA.Enter += groupBoxConclusion_GUA_Enter;
            // 
            // groupBoxResult_GUA
            // 
            groupBoxResult_GUA.Controls.Add(textBoxResult_GUA);
            groupBoxResult_GUA.Location = new Point(6, 22);
            groupBoxResult_GUA.Name = "groupBoxResult_GUA";
            groupBoxResult_GUA.Size = new Size(412, 78);
            groupBoxResult_GUA.TabIndex = 4;
            groupBoxResult_GUA.TabStop = false;
            groupBoxResult_GUA.Text = "Результат:";
            groupBoxResult_GUA.Enter += groupBoxResult_GUA_Enter;
            // 
            // textBoxResult_GUA
            // 
            textBoxResult_GUA.Location = new Point(17, 40);
            textBoxResult_GUA.Name = "textBoxResult_GUA";
            textBoxResult_GUA.Size = new Size(161, 23);
            textBoxResult_GUA.TabIndex = 4;
            textBoxResult_GUA.TextChanged += textBox4_TextChanged;
            // 
            // buttonCalculate_GUA
            // 
            buttonCalculate_GUA.Location = new Point(455, 374);
            buttonCalculate_GUA.Name = "buttonCalculate_GUA";
            buttonCalculate_GUA.Size = new Size(135, 35);
            buttonCalculate_GUA.TabIndex = 6;
            buttonCalculate_GUA.Text = "Выполнить";
            buttonCalculate_GUA.UseVisualStyleBackColor = true;
            buttonCalculate_GUA.Click += buttonCalculate_GUA_Click;
            // 
            // buttonQuestion_GUA
            // 
            buttonQuestion_GUA.Location = new Point(387, 374);
            buttonQuestion_GUA.Name = "buttonQuestion_GUA";
            buttonQuestion_GUA.Size = new Size(44, 35);
            buttonQuestion_GUA.TabIndex = 7;
            buttonQuestion_GUA.Text = "?";
            buttonQuestion_GUA.UseVisualStyleBackColor = true;
            buttonQuestion_GUA.Click += buttonQuestion_GUA_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(651, 442);
            Controls.Add(buttonQuestion_GUA);
            Controls.Add(buttonCalculate_GUA);
            Controls.Add(groupBoxConclusion_GUA);
            Controls.Add(groupBoxInput_GUA);
            Controls.Add(groupBoxCondition_GUA);
            Name = "FormMain";
            Text = "Спринт6|Таск0|Вариант19|Глухова У. А.";
            Load += FormMain_Load;
            groupBoxCalculation_GUA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_GUA).EndInit();
            groupBoxCondition_GUA.ResumeLayout(false);
            groupBoxInput_GUA.ResumeLayout(false);
            groupBoxInput_GUA.PerformLayout();
            groupBoxConclusion_GUA.ResumeLayout(false);
            groupBoxResult_GUA.ResumeLayout(false);
            groupBoxResult_GUA.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCalculation_GUA;
        private GroupBox groupBoxCondition_GUA;
        private GroupBox groupBoxInput_GUA;
        private GroupBox groupBoxConclusion_GUA;
        private PictureBox pictureBoxFormula_GUA;
        private TextBox textBoxPositionWinX_GUA;
        private GroupBox groupBoxResult_GUA;
        private Label labelVariable_GUA;
        private TextBox textBoxResult_GUA;
        private Button buttonCalculate_GUA;
        private Button buttonQuestion_GUA;
    }
}
