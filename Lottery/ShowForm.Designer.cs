namespace Lottery
{
    partial class ShowForm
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
            rtbDetails = new RichTextBox();
            SuspendLayout();
            // 
            // rtbDetails
            // 
            rtbDetails.Location = new Point(44, 31);
            rtbDetails.Name = "rtbDetails";
            rtbDetails.ReadOnly = true;
            rtbDetails.Size = new Size(762, 457);
            rtbDetails.TabIndex = 0;
            rtbDetails.Text = "";
            // 
            // ShowForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(864, 539);
            Controls.Add(rtbDetails);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "ShowForm";
            Text = "Детали";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtbDetails;
    }
}