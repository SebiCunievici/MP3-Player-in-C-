using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP3Player
{
    /// <summary>
    /// Interfata pentru clasele abonate.
    /// </summary>a
    public interface SongListeners
    {
        /// <summary>
        /// Apelata pentru actualizare.
        /// </summary>
        /// <param name="type">Tipul actualizarii: "add" sau "remove".</param>
        /// <param name="songPath">Calea melodiei pentru tipul "add" sau indexul melodiei (ca "string") pentru tipul "remove".</param>
        void Update(string type, string songPath);
    }
}
