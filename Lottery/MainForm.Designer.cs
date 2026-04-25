namespace Lottery
{
    partial class Main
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
            TreeNode treeNode1 = new TreeNode("Лотереи");
            TreeNode treeNode2 = new TreeNode("Билеты");
            TreeNode treeNode3 = new TreeNode("Призы");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            splitContainer1 = new SplitContainer();
            ElementTree = new TreeView();
            pictureBox1 = new PictureBox();
            toolStrip = new ToolStrip();
            toolStripButtonLoad = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButtonShow = new ToolStripButton();
            toolStripButton3 = new ToolStripSeparator();
            toolStripButtonClose = new ToolStripButton();
            dataGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(ElementTree);
            splitContainer1.Panel1.Controls.Add(pictureBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(toolStrip);
            splitContainer1.Panel2.Controls.Add(dataGrid);
            splitContainer1.Size = new Size(1609, 993);
            splitContainer1.SplitterDistance = 536;
            splitContainer1.TabIndex = 0;
            // 
            // ElementTree
            // 
            ElementTree.Dock = DockStyle.Fill;
            ElementTree.Font = new Font("Segoe UI", 20F);
            ElementTree.Location = new Point(0, 258);
            ElementTree.Name = "ElementTree";
            treeNode1.Name = "Lottery";
            treeNode1.Text = "Лотереи";
            treeNode2.Name = "Tickets";
            treeNode2.Text = "Билеты";
            treeNode3.Name = "Prizes";
            treeNode3.Text = "Призы";
            ElementTree.Nodes.AddRange(new TreeNode[] { treeNode1, treeNode2, treeNode3 });
            ElementTree.Size = new Size(536, 735);
            ElementTree.TabIndex = 0;
            ElementTree.AfterSelect += ElementTree_AfterSelect;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlLightLight;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(536, 258);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // toolStrip
            // 
            toolStrip.ImageScalingSize = new Size(64, 64);
            toolStrip.Items.AddRange(new ToolStripItem[] { toolStripButtonLoad, toolStripSeparator1, toolStripButtonShow, toolStripButton3, toolStripButtonClose });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(1069, 74);
            toolStrip.TabIndex = 1;
            toolStrip.Text = "toolStrip1";
            // 
            // toolStripButtonLoad
            // 
            toolStripButtonLoad.Font = new Font("Segoe UI", 12F);
            toolStripButtonLoad.Image = (Image)resources.GetObject("toolStripButtonLoad.Image");
            toolStripButtonLoad.ImageTransparentColor = Color.Magenta;
            toolStripButtonLoad.Name = "toolStripButtonLoad";
            toolStripButtonLoad.Size = new Size(229, 68);
            toolStripButtonLoad.Text = "Загрузить";
            toolStripButtonLoad.Click += toolStripButtonLoad_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 74);
            // 
            // toolStripButtonShow
            // 
            toolStripButtonShow.Font = new Font("Segoe UI", 12F);
            toolStripButtonShow.Image = (Image)resources.GetObject("toolStripButtonShow.Image");
            toolStripButtonShow.ImageTransparentColor = Color.Magenta;
            toolStripButtonShow.Name = "toolStripButtonShow";
            toolStripButtonShow.Size = new Size(221, 68);
            toolStripButtonShow.Text = "Показать";
            toolStripButtonShow.Click += toolStripButtonShow_Click;
            // 
            // toolStripButton3
            // 
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(6, 74);
            // 
            // toolStripButtonClose
            // 
            toolStripButtonClose.Font = new Font("Segoe UI", 12F);
            toolStripButtonClose.Image = (Image)resources.GetObject("toolStripButtonClose.Image");
            toolStripButtonClose.ImageTransparentColor = Color.Magenta;
            toolStripButtonClose.Name = "toolStripButtonClose";
            toolStripButtonClose.Size = new Size(208, 68);
            toolStripButtonClose.Text = "Закрыть";
            toolStripButtonClose.Click += toolStripButtonClose_Click;
            // 
            // dataGrid
            // 
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid.Dock = DockStyle.Fill;
            dataGrid.Location = new Point(0, 0);
            dataGrid.Name = "dataGrid";
            dataGrid.ReadOnly = true;
            dataGrid.RowHeadersVisible = false;
            dataGrid.RowHeadersWidth = 82;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.Size = new Size(1069, 993);
            dataGrid.TabIndex = 0;
            dataGrid.CellFormatting += dataGrid_CellFormatting;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1609, 993);
            Controls.Add(splitContainer1);
            Name = "Main";
            Text = "Главное окно";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TreeView ElementTree;
        private DataGridView dataGrid;
        private ToolStrip toolStrip;
        private ToolStripButton toolStripButtonLoad;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButtonShow;
        private ToolStripSeparator toolStripButton3;
        private ToolStripButton toolStripButtonClose;
        private PictureBox pictureBox1;
    }
}
