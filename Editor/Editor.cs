using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP3Player
{
    /// <summary>
    /// Ofera functionalitate pentru a adauga si scoate melodii din playlist.
    /// </summary>
    public class Editor
    {
        public SongsManager _songManager;

        private string _song;

        /// <summary>
        /// Lista cu extensiile fisierelor acceptate.
        /// </summary>
        readonly string[] SupportedFormats = { ".mp3", ".wav", ".m4a", ".aac", ".wma" };

        /// <summary>
        /// Initializarea instantei.
        /// </summary>
        public Editor()
        {
            _songManager = new SongsManager();
        }

        /// <summary>
        /// Salvarea locala a melodiei daca formatul este suportat.
        /// </summary>
        /// <param name="song">Calea catre melodie.</param>
        /// <returns>"True" daca deschiderea s-a efectuat cu succes sau "false" in caz contrar.</returns>
        public bool OpenSong(string song)
        {
            string extension = System.IO.Path.GetExtension(song).ToLower();

            foreach (string format in SupportedFormats)
            {
                if (extension == format)
                {
                    _song = song;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Adaugarea melodiei in playlist.
        /// </summary>
        public void AddSong()
        {
            _songManager.Notify("add", _song);
        }

        /// <summary>
        /// Scoaterea melodiei de la indexul precizat.
        /// </summary>
        /// <param name="index">Indexul melodiei.</param>
        public void RemoveSong(int index)
        {
            _songManager.Notify("remove", index.ToString());
        }
    }
}
