using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP3Player
{
    /// <summary>
    /// Gestionarea abonatiilor cu privire la actualizarea playlist-ului.
    /// </summary>
    public class SongsManager
    {
        private List<SongListeners> _listeners;

        /// <summary>
        /// Initializarea unei noi instante.
        /// </summary>
        public SongsManager()
        {
            _listeners = new List<SongListeners>();
        }

        /// <summary>
        /// Adaugarea unui nou abonat.
        /// </summary>
        /// <param name="listener">Abonatul de adaugat.</param>
        public void Subscribe(SongListeners listener)
        {
            _listeners.Add(listener);
        }

        /// <summary>
        /// Eliminarea unui abonat.
        /// </summary>
        /// <param name="listener">Abonatul pentru eliminare.</param>
        public void Unsubscribe(SongListeners listener)
        {
            _listeners.Remove(listener);
        }

        /// <summary>
        /// Notifica toti abonatii cu privire la actualizari.
        /// </summary>
        /// <param name="type">Tipul actualizarii: "add" sau "remove".</param>
        /// <param name="songPath">Calea melodiei pentru tipul "add" sau indexul melodiei pentru tipul "remove".</param>
        public void Notify(string type, string songPath)
        {
            foreach (var listener in _listeners)
                listener.Update(type, songPath);
        }
    }
}
