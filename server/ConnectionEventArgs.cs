using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test.Event {
    public class ConnectionEventArgs:EventArgs {
        internal ConnectionEventArgs(string ipPort) {
            IpPort = ipPort;
        }

        /// <summary>
        /// The IP address and port number of the connected peer socket.
        /// </summary>
        public string IpPort {
            get;
        }

        /// <summary>
        /// The reason for the disconnection, if any.
        /// </summary>
    }
}
