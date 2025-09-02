using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Imaging;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using WMPLib;
using System.Reflection;
using System.Runtime.InteropServices;
using AxWMPLib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Net.WebRequestMethods;
using File = System.IO.File;

namespace MP3Player
{
    public partial class MP3Player : Form
    {
        private Editor _editor;
        private PlaylistManager _playlistManager;

        bool ManuallyChangeIndex = false;
        bool unsaved = false;
        int RightClickElementIndex = -1;

        //handlerele
        void ClearPlaylist()
        {
            _playlistManager.ClearPlaylist();
            _playlistManager.CurrentPlayList = PlayerWindowsMediaPlayer.newPlaylist("[Unnamed playlist]", "");
            PlaylistNameTextBox.Text = "[Unnamed playlist]";
            PlayerWindowsMediaPlayer.currentPlaylist = _playlistManager.CurrentPlayList;
            PlaylistItemsListBox.Items.Clear();
            unsaved = false;
        }

        void PlayCallback(int index, bool setSelectedIndex)
        {
            _playlistManager.CurrentSong = index;
            if (setSelectedIndex) PlaylistItemsListBox.SelectedIndex = _playlistManager.CurrentSong;
            PlayerWindowsMediaPlayer.Ctlcontrols.playItem(_playlistManager.CurrentPlayList.Item[_playlistManager.CurrentSong]);
        }
        void UpdatePlaylistIndex()
        {
            LabelPlaylistIndexCount.Text = (_playlistManager.CurrentSong + 1) + "/" + _playlistManager.SongsCount;
        }
        void SetPlaylistIndex()
        {
            int index = -1;
            for (int i = 0; i < _playlistManager.SongsCount; i++)
            {
                if (PlayerWindowsMediaPlayer.currentMedia.sourceURL == _playlistManager.Songs[i])
                {
                    index = i;
                    break;
                }
            }
            if (index >= 0 && index != _playlistManager.CurrentSong)
            {
                PlaylistItemsListBox.SelectedIndex = index;
                _playlistManager.CurrentSong = index;
                PlayCallback(_playlistManager.CurrentSong, false);
            }
        }
        void AddSongList(List<String> newFiles, bool isUnsaved)
        {
            foreach (string file in newFiles)
            {
                if (_editor.OpenSong(file))
                {
                    _editor.AddSong();
                    _playlistManager.CurrentPlayList.appendItem(PlayerWindowsMediaPlayer.newMedia(file));
                    string fancyName = _playlistManager.CurrentPlayList.Item[_playlistManager.SongsCount - 1].name;
                    PlaylistItemsListBox.Items.Add(fancyName);
                    UpdatePlaylistIndex();
                    unsaved = isUnsaved;
                } else
                {
                    MessageBox.Show("Fisierul nu a putut fi gasit.");
                }
            }
            if (_playlistManager.SongsCount > 0)
            {
                if (_playlistManager.CurrentSong == -1)
                {
                    PlaceholderLabel.Hide();
                    PlayCallback(0, true);
                }
            }
        }
        void RemoveFromPlaylist(int index)
        {
            _editor.RemoveSong(index);
            PlaylistItemsListBox.Items.RemoveAt(index);
        }
        void SavePlaylistFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine(PlaylistNameTextBox.Text);

                foreach (string file in _playlistManager.Songs)
                {
                    writer.WriteLine(file);
                }
            }
            unsaved = false;
        }
        void LoadPlaylistFile(string filePath)
        {
            ClearPlaylist();
            List<string> lines = File.ReadAllLines(filePath).ToList();
            string title = lines[0];
            lines.RemoveAt(0);
            _playlistManager.CurrentPlayList = PlayerWindowsMediaPlayer.newPlaylist(title, "");
            PlaylistNameTextBox.Text = title;
            PlayerWindowsMediaPlayer.currentPlaylist = _playlistManager.CurrentPlayList;
            AddSongList(lines, false);
        }
        
        
        //winforms
        public MP3Player()
        {
            InitializeComponent();

            MaximizeBox = false;
            PlaceholderLabel.Show();

            _editor = new Editor();
            _playlistManager = new PlaylistManager();
            _editor._songManager.Subscribe(_playlistManager);

            _playlistManager.CurrentPlayList = PlayerWindowsMediaPlayer.newPlaylist("[Unnamed playlist]", "");
            PlayerWindowsMediaPlayer.currentPlaylist = _playlistManager.CurrentPlayList;
        }

        private void helpDocToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("MP3Player - Help.chm");
            System.Diagnostics.Process.Start("MP3Player - Help.hnd");
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "Audio Files|*.mp3;*.wav;*.m4a;*.aac;*.wma";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                AddSongList(openFileDialog.FileNames.ToList(), true);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (unsaved)
            { 
                DialogResult result = MessageBox.Show(
                    "There is a playlist that was unsaved. Do you want to save?",
                    "Save Current Playlist",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    saveToolStripMenuItem_Click(sender, e);
                }
                if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Custom Playlist|*.plist";
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    LoadPlaylistFile(openDialog.FileNames[0]);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading playlist: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Playlist|*.plist";
            saveDialog.Title = "Save Playlist";
            saveDialog.FileName = _playlistManager.CurrentPlayList.name + ".plist";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    SavePlaylistFile(saveDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving playlist: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearPlaylist();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Proiect realizat de:\nPopa Alexandru Serban\nCiobanu Maria Denisa\nCunievici Petru Sebastian\nAvramescu Andrei");
        }

        private void PlaylistNameTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {                   
                _playlistManager.CurrentPlayList.name = PlaylistNameTextBox.Text;
                unsaved = true;
            } catch(Exception ex)
            {
                _playlistManager.CurrentPlayList.name = "playlist";
            }
        }

        private void PlaylistNameTextBox_MouseLeave(object sender, EventArgs e)
        {
            ((System.Windows.Forms.TextBox)sender).BackColor = SystemColors.ButtonFace;
        }

        private void PlaylistNameTextBox_MouseEnter(object sender, EventArgs e)
        {
            ((System.Windows.Forms.TextBox)sender).BackColor = Color.White;
        }
        private void PlayerWindowsMediaPlayer_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            //MessageBox.Show(e.newState.ToString());
            LabelMediaPlayerState.Text = "Stopped";
            switch (e.newState)
            {
                case 1://END
                    LabelMediaPlayerState.Text = "Stopped";
                break;
                case 2://PAUSE
                    LabelMediaPlayerState.Text = "Paused";
                break;
                case 3://START
                    LabelMediaPlayerState.Text = "Playing";
                    SetPlaylistIndex();
                break;
                case 9:
                    LabelMediaPlayerState.Text = "Next";
                    SetPlaylistIndex();
                break;
            }
            //LabelMediaPlayerState.Text += " (state: " + e.newState.ToString() + ")";
            UpdatePlaylistIndex();
        }

        private void PlaylistItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ManuallyChangeIndex && PlaylistItemsListBox.SelectedIndex != _playlistManager.CurrentSong) PlayCallback(PlaylistItemsListBox.SelectedIndex, false);
            ManuallyChangeIndex = false;
        }

        private void PlaylistItemsListBox_MouseCaptureChanged(object sender, EventArgs e)
        {
            ManuallyChangeIndex = true;
        }

        private void PlaylistItemsListBox_DragDrop(object sender, DragEventArgs e)
        {
            string[] droppedFiles = (string[])e.Data.GetData(DataFormats.FileDrop);
            AddSongList(droppedFiles.ToList(), true);
        }

        private void PlaylistItemsListBox_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.All;
        }

        private void PlaylistItemsListBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            int index = PlaylistItemsListBox.IndexFromPoint(e.Location);
            RightClickElementIndex = -1;
            if (index != ListBox.NoMatches && index != _playlistManager.CurrentSong)
            {
                RightClickElementIndex = index;
                PlaylistItemMenu.Show(PlaylistItemsListBox, e.Location);
            }
        }

        private void removeFromPlaylistToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RemoveFromPlaylist(RightClickElementIndex);
            RightClickElementIndex = -1;
        }
    }
}
