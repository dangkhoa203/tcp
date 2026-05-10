using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test.Event {
    public class DataReceivedEventArgs : EventArgs {
        internal DataReceivedEventArgs(string ipPort, byte[] data,int bytesReads) {
            IpPort = ipPort;
            Data = data;
            byteRead = bytesReads;
        }

        /// <summary>
        /// The IP address and port number of the connected endpoint.
        /// </summary>
        public string IpPort {
            get;
        }

        /// <summary>
        /// The data received from the endpoint.
        /// </summary>
        public byte[] Data {
            get;
        }
        public int byteRead {
            get;
        }
    }
}