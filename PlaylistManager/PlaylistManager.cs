using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WMPLib;

namespace MP3Player
{
    /// <summary>
    /// Manageriaza playlist-ul activ.
    /// </summary>
    public class PlaylistManager : SongListeners
    {
        private static IWMPPlaylist _currentPlaylist;
        private static List<string> _songs;

        private int _currentSong;

        /// <summary>
        /// Initializeaza instanta clasei.
        /// </summary>
        public PlaylistManager()
        {
            _songs = new List<string>();
            _currentSong = -1;
        }

        /// <summary>
        /// Atributele "Get" si "Set" ale playlist-ului curent.
        /// </summary>
        public IWMPPlaylist CurrentPlayList
        {
            get { return _currentPlaylist; }
            set { _currentPlaylist = value; }
        }

        /// <summary>
        /// Atributul "Get" al listei cu melodiile din playlist-ul curent.
        /// </summary>
        public List<string> Songs
        {
            get { return _songs; }
        }

        /// <summary>
        /// Atributele "Get" si "Set" al indexului melodiei curente.
        /// </summary>
        public int CurrentSong
        {
            get { return _currentSong; }
            set { _currentSong = value; }
        }

        /// <summary>
        /// Atributul "Get" pentru numarul de melodii din playlist-ul curent.
        /// </summary>
        public int SongsCount
        {
            get { return _songs.Count; }
        }

        /// <summary>
        /// Actualizarea playlist-ului curent prin metode de tipul "add" si "remove".
        /// </summary>
        /// <param name="type">Tipuri valide: "add" si "remove".</param>
        /// <param name="songPath">Calea melodiei pentru tipul "add" sau indexul melodiei pentru tipul "remove".</param>
        public void Update(string type, string songPath)
        {
            if (type == "add")
            {
                _songs.Add(songPath);

            }
            else if (type == "remove")
            {
                if (SongsCount < 0 || int.Parse(songPath) >= SongsCount) return;
                _songs.RemoveAt(int.Parse(songPath));
                _currentPlaylist.removeItem(_currentPlaylist.Item[int.Parse(songPath)]);
            }
        }

        /// <summary>
        /// Eliberarea playlist-ului curent.
        /// </summary>
        public void ClearPlaylist()
        {
            _songs = new List<string>();
            _currentSong = -1;
            _currentPlaylist.clear();
        }
    }
}
