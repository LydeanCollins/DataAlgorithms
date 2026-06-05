using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Task2
{
    public class ServiceTicket : IComparable<ServiceTicket>
    {
        public string TicketID { get; set; }
        public long CreatedEpoch { get; set; }
        private static Random random = new Random();
        
        public ServiceTicket(string id)
        {
            TicketID = id;
            //Random Epoch between 2020 and 2026
            long start = 1577836800;
            long end = 176722560;
            this.CreatedEpoch = (long)(random.NextDouble() * (end - start)) + start;
        }

        public int CompareTo(ServiceTicket other) 
        {
            if (other == null) throw new InvalidOperationException("Cannot Compare to null");
            if (this.CreatedEpoch == other.CreatedEpoch)
            {
                return 0;
            }
            else if (this.CreatedEpoch > other.CreatedEpoch)
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }

        public override string ToString()
        {
            return $"[ID: {TicketID} | Created Epoch: {CreatedEpoch}]";
        }
    }
}
