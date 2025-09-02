namespace MP3Player
{
    partial class MP3Player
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MP3Player));
            this.PlaylistItemsListBox = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.playlistToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpDocToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PlaceholderLabel = new System.Windows.Forms.Label();
            this.PlaylistNameTextBox = new System.Windows.Forms.TextBox();
            this.PlayerWindowsMediaPlayer = new AxWMPLib.AxWindowsMediaPlayer();
            this.LabelPlaylistIndexCount = new System.Windows.Forms.Label();
            this.LabelMediaPlayerState = new System.Windows.Forms.Label();
            this.PlaylistItemMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.removeFromPlaylistToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PlayerWindowsMediaPlayer)).BeginInit();
            this.PlaylistItemMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // PlaylistItemsListBox
            // 
            this.PlaylistItemsListBox.AllowDrop = true;
            this.PlaylistItemsListBox.FormattingEnabled = true;
            this.PlaylistItemsListBox.Location = new System.Drawing.Point(558, 53);
            this.PlaylistItemsListBox.Name = "PlaylistItemsListBox";
            this.PlaylistItemsListBox.Size = new System.Drawing.Size(175, 329);
            this.PlaylistItemsListBox.TabIndex = 1;
            this.PlaylistItemsListBox.SelectedIndexChanged += new System.EventHandler(this.PlaylistItemsListBox_SelectedIndexChanged);
            this.PlaylistItemsListBox.DragDrop += new System.Windows.Forms.DragEventHandler(this.PlaylistItemsListBox_DragDrop);
            this.PlaylistItemsListBox.DragEnter += new System.Windows.Forms.DragEventHandler(this.PlaylistItemsListBox_DragEnter);
            this.PlaylistItemsListBox.MouseCaptureChanged += new System.EventHandler(this.PlaylistItemsListBox_MouseCaptureChanged);
            this.PlaylistItemsListBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PlaylistItemsListBox_MouseDown);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.playlistToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(745, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.openToolStripMenuItem.Text = "Add Songs";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(128, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // playlistToolStripMenuItem
            // 
            this.playlistToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.clearToolStripMenuItem});
            this.playlistToolStripMenuItem.Name = "playlistToolStripMenuItem";
            this.playlistToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.playlistToolStripMenuItem.Text = "Playlist";
            // 
            // loadToolStripMenuItem
            // 
            this.loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            this.loadToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.loadToolStripMenuItem.Text = "Load";
            this.loadToolStripMenuItem.Click += new System.EventHandler(this.loadToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpDocToolStripMenuItem,
            this.toolStripSeparator2,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // helpDocToolStripMenuItem
            // 
            this.helpDocToolStripMenuItem.Name = "helpDocToolStripMenuItem";
            this.helpDocToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.helpDocToolStripMenuItem.Text = "View Help";
            this.helpDocToolStripMenuItem.Click += new System.EventHandler(this.helpDocToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(124, 6);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // PlaceholderLabel
            // 
            this.PlaceholderLabel.AutoSize = true;
            this.PlaceholderLabel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.PlaceholderLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlaceholderLabel.ForeColor = System.Drawing.Color.LightGray;
            this.PlaceholderLabel.Location = new System.Drawing.Point(80, 162);
            this.PlaceholderLabel.Name = "PlaceholderLabel";
            this.PlaceholderLabel.Size = new System.Drawing.Size(409, 33);
            this.PlaceholderLabel.TabIndex = 4;
            this.PlaceholderLabel.Text = "Open a song or load a playlist.";
            this.PlaceholderLabel.Visible = false;
            // 
            // PlaylistNameTextBox
            // 
            this.PlaylistNameTextBox.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.PlaylistNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.PlaylistNameTextBox.Location = new System.Drawing.Point(558, 27);
            this.PlaylistNameTextBox.Name = "PlaylistNameTextBox";
            this.PlaylistNameTextBox.Size = new System.Drawing.Size(175, 24);
            this.PlaylistNameTextBox.TabIndex = 5;
            this.PlaylistNameTextBox.Text = "[Unnamed playlist]";
            this.PlaylistNameTextBox.TextChanged += new System.EventHandler(this.PlaylistNameTextBox_TextChanged);
            this.PlaylistNameTextBox.MouseEnter += new System.EventHandler(this.PlaylistNameTextBox_MouseEnter);
            this.PlaylistNameTextBox.MouseLeave += new System.EventHandler(this.PlaylistNameTextBox_MouseLeave);
            // 
            // PlayerWindowsMediaPlayer
            // 
            this.PlayerWindowsMediaPlayer.Enabled = true;
            this.PlayerWindowsMediaPlayer.Location = new System.Drawing.Point(12, 27);
            this.PlayerWindowsMediaPlayer.Name = "PlayerWindowsMediaPlayer";
            this.PlayerWindowsMediaPlayer.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("PlayerWindowsMediaPlayer.OcxState")));
            this.PlayerWindowsMediaPlayer.Size = new System.Drawing.Size(540, 355);
            this.PlayerWindowsMediaPlayer.TabIndex = 0;
            this.PlayerWindowsMediaPlayer.PlayStateChange += new AxWMPLib._WMPOCXEvents_PlayStateChangeEventHandler(this.PlayerWindowsMediaPlayer_PlayStateChange);
            // 
            // LabelPlaylistIndexCount
            // 
            this.LabelPlaylistIndexCount.AutoSize = true;
            this.LabelPlaylistIndexCount.Location = new System.Drawing.Point(555, 385);
            this.LabelPlaylistIndexCount.Name = "LabelPlaylistIndexCount";
            this.LabelPlaylistIndexCount.Size = new System.Drawing.Size(24, 13);
            this.LabelPlaylistIndexCount.TabIndex = 6;
            this.LabelPlaylistIndexCount.Text = "0/0";
            // 
            // LabelMediaPlayerState
            // 
            this.LabelMediaPlayerState.AutoSize = true;
            this.LabelMediaPlayerState.Location = new System.Drawing.Point(12, 385);
            this.LabelMediaPlayerState.Name = "LabelMediaPlayerState";
            this.LabelMediaPlayerState.Size = new System.Drawing.Size(43, 13);
            this.LabelMediaPlayerState.TabIndex = 7;
            this.LabelMediaPlayerState.Text = "Waiting";
            // 
            // PlaylistItemMenu
            // 
            this.PlaylistItemMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.removeFromPlaylistToolStripMenuItem});
            this.PlaylistItemMenu.Name = "PlaylistItemMenu";
            this.PlaylistItemMenu.Size = new System.Drawing.Size(187, 48);
            // 
            // removeFromPlaylistToolStripMenuItem
            // 
            this.removeFromPlaylistToolStripMenuItem.Name = "removeFromPlaylistToolStripMenuItem";
            this.removeFromPlaylistToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.removeFromPlaylistToolStripMenuItem.Text = "Remove from playlist";
            this.removeFromPlaylistToolStripMenuItem.Click += new System.EventHandler(this.removeFromPlaylistToolStripMenuItem_Click);
            // 
            // MP3Player
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(745, 406);
            this.Controls.Add(this.LabelMediaPlayerState);
            this.Controls.Add(this.LabelPlaylistIndexCount);
            this.Controls.Add(this.PlaylistNameTextBox);
            this.Controls.Add(this.PlaceholderLabel);
            this.Controls.Add(this.PlaylistItemsListBox);
            this.Controls.Add(this.PlayerWindowsMediaPlayer);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MP3Player";
            this.Text = "MP3 Player";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PlayerWindowsMediaPlayer)).EndInit();
            this.PlaylistItemMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AxWMPLib.AxWindowsMediaPlayer PlayerWindowsMediaPlayer;
        private System.Windows.Forms.ListBox PlaylistItemsListBox;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem playlistToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpDocToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.Label PlaceholderLabel;
        private System.Windows.Forms.TextBox PlaylistNameTextBox;
        private System.Windows.Forms.Label LabelPlaylistIndexCount;
        private System.Windows.Forms.Label LabelMediaPlayerState;
        private System.Windows.Forms.ContextMenuStrip PlaylistItemMenu;
        private System.Windows.Forms.ToolStripMenuItem removeFromPlaylistToolStripMenuItem;
    }
}

