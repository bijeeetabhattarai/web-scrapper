namespace GP2_Group3
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.webScrapperLbl = new System.Windows.Forms.Label();
            this.visitSiteLbl = new System.Windows.Forms.Label();
            this.visitSiteTextBox = new System.Windows.Forms.TextBox();
            this.wordCountLabel = new System.Windows.Forms.Label();
            this.searchSiteButtoon = new System.Windows.Forms.Button();
            this.searchKeywordButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.outputListBox = new System.Windows.Forms.ListBox();
            this.keywordLabel = new System.Windows.Forms.Label();
            this.userKeywordTextBox = new System.Windows.Forms.TextBox();
            this.findSitesButton = new System.Windows.Forms.Button();
            this.searchKeywordTextBox = new System.Windows.Forms.TextBox();
            this.clearButton = new System.Windows.Forms.Button();
            this.wordCountlbl = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // webScrapperLbl
            // 
            this.webScrapperLbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.webScrapperLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.webScrapperLbl.Location = new System.Drawing.Point(345, 19);
            this.webScrapperLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.webScrapperLbl.Name = "webScrapperLbl";
            this.webScrapperLbl.Size = new System.Drawing.Size(336, 46);
            this.webScrapperLbl.TabIndex = 0;
            this.webScrapperLbl.Text = "Web Scrapper";
            this.webScrapperLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // visitSiteLbl
            // 
            this.visitSiteLbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visitSiteLbl.Font = new System.Drawing.Font("Cascadia Mono SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.visitSiteLbl.Location = new System.Drawing.Point(91, 104);
            this.visitSiteLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.visitSiteLbl.Name = "visitSiteLbl";
            this.visitSiteLbl.Size = new System.Drawing.Size(150, 40);
            this.visitSiteLbl.TabIndex = 1;
            this.visitSiteLbl.Text = "Website URL:";
            this.visitSiteLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // visitSiteTextBox
            // 
            this.visitSiteTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visitSiteTextBox.Location = new System.Drawing.Point(264, 104);
            this.visitSiteTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.visitSiteTextBox.MinimumSize = new System.Drawing.Size(2, 40);
            this.visitSiteTextBox.Name = "visitSiteTextBox";
            this.visitSiteTextBox.Size = new System.Drawing.Size(498, 25);
            this.visitSiteTextBox.TabIndex = 2;
            // 
            // wordCountLabel
            // 
            this.wordCountLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.wordCountLabel.Font = new System.Drawing.Font("Cascadia Mono SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wordCountLabel.Location = new System.Drawing.Point(91, 632);
            this.wordCountLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.wordCountLabel.Name = "wordCountLabel";
            this.wordCountLabel.Size = new System.Drawing.Size(228, 40);
            this.wordCountLabel.TabIndex = 3;
            this.wordCountLabel.Text = "Word Count";
            this.wordCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // searchSiteButtoon
            // 
            this.searchSiteButtoon.Location = new System.Drawing.Point(788, 104);
            this.searchSiteButtoon.Name = "searchSiteButtoon";
            this.searchSiteButtoon.Size = new System.Drawing.Size(228, 40);
            this.searchSiteButtoon.TabIndex = 4;
            this.searchSiteButtoon.Text = "Search URL";
            this.searchSiteButtoon.UseVisualStyleBackColor = true;
            this.searchSiteButtoon.Click += new System.EventHandler(this.searchSiteButtoon_Click);
            // 
            // searchKeywordButton
            // 
            this.searchKeywordButton.Location = new System.Drawing.Point(91, 560);
            this.searchKeywordButton.Name = "searchKeywordButton";
            this.searchKeywordButton.Size = new System.Drawing.Size(228, 40);
            this.searchKeywordButton.TabIndex = 7;
            this.searchKeywordButton.Text = "Search Keyword";
            this.searchKeywordButton.UseVisualStyleBackColor = true;
            this.searchKeywordButton.Click += new System.EventHandler(this.searchKeywordButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(771, 627);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(228, 50);
            this.closeButton.TabIndex = 9;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // outputListBox
            // 
            this.outputListBox.FormattingEnabled = true;
            this.outputListBox.ItemHeight = 20;
            this.outputListBox.Location = new System.Drawing.Point(91, 207);
            this.outputListBox.Name = "outputListBox";
            this.outputListBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.outputListBox.Size = new System.Drawing.Size(925, 324);
            this.outputListBox.TabIndex = 13;
            this.outputListBox.Visible = false;
            // 
            // keywordLabel
            // 
            this.keywordLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.keywordLabel.Font = new System.Drawing.Font("Cascadia Mono SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.keywordLabel.Location = new System.Drawing.Point(91, 161);
            this.keywordLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.keywordLabel.Name = "keywordLabel";
            this.keywordLabel.Size = new System.Drawing.Size(150, 40);
            this.keywordLabel.TabIndex = 17;
            this.keywordLabel.Text = "Keyword :";
            this.keywordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // userKeywordTextBox
            // 
            this.userKeywordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.userKeywordTextBox.Location = new System.Drawing.Point(264, 161);
            this.userKeywordTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.userKeywordTextBox.MinimumSize = new System.Drawing.Size(2, 40);
            this.userKeywordTextBox.Name = "userKeywordTextBox";
            this.userKeywordTextBox.Size = new System.Drawing.Size(498, 25);
            this.userKeywordTextBox.TabIndex = 18;
            // 
            // findSitesButton
            // 
            this.findSitesButton.Location = new System.Drawing.Point(788, 161);
            this.findSitesButton.Name = "findSitesButton";
            this.findSitesButton.Size = new System.Drawing.Size(228, 40);
            this.findSitesButton.TabIndex = 19;
            this.findSitesButton.Text = "Find Sites";
            this.findSitesButton.UseVisualStyleBackColor = true;
            this.findSitesButton.Click += new System.EventHandler(this.findSitesButton_Click);
            // 
            // searchKeywordTextBox
            // 
            this.searchKeywordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchKeywordTextBox.Location = new System.Drawing.Point(345, 568);
            this.searchKeywordTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.searchKeywordTextBox.MinimumSize = new System.Drawing.Size(2, 40);
            this.searchKeywordTextBox.Name = "searchKeywordTextBox";
            this.searchKeywordTextBox.Size = new System.Drawing.Size(304, 25);
            this.searchKeywordTextBox.TabIndex = 21;
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(771, 558);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(228, 50);
            this.clearButton.TabIndex = 22;
            this.clearButton.Text = "Clear ListBox";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // wordCountlbl
            // 
            this.wordCountlbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.wordCountlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wordCountlbl.Location = new System.Drawing.Point(345, 632);
            this.wordCountlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.wordCountlbl.Name = "wordCountlbl";
            this.wordCountlbl.Size = new System.Drawing.Size(304, 40);
            this.wordCountlbl.TabIndex = 23;
            this.wordCountlbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1062, 738);
            this.Controls.Add(this.wordCountlbl);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.searchKeywordTextBox);
            this.Controls.Add(this.findSitesButton);
            this.Controls.Add(this.userKeywordTextBox);
            this.Controls.Add(this.keywordLabel);
            this.Controls.Add(this.outputListBox);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.searchKeywordButton);
            this.Controls.Add(this.searchSiteButtoon);
            this.Controls.Add(this.wordCountLabel);
            this.Controls.Add(this.visitSiteTextBox);
            this.Controls.Add(this.visitSiteLbl);
            this.Controls.Add(this.webScrapperLbl);
            this.Font = new System.Drawing.Font("Cascadia Mono", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WebScraperApplication";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label webScrapperLbl;
        private System.Windows.Forms.Label visitSiteLbl;
        private System.Windows.Forms.TextBox visitSiteTextBox;
        private System.Windows.Forms.Label wordCountLabel;
        private System.Windows.Forms.Button searchSiteButtoon;
        private System.Windows.Forms.Button searchKeywordButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.ListBox outputListBox;
        private System.Windows.Forms.Label keywordLabel;
        private System.Windows.Forms.TextBox userKeywordTextBox;
        private System.Windows.Forms.Button findSitesButton;
        private System.Windows.Forms.TextBox searchKeywordTextBox;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Label wordCountlbl;
    }
}

