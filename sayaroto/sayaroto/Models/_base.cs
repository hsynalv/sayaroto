using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace sayaroto.Models
{
    public class _base
    {
        public int ID { get; set; }
        public DateTime addDateTime { get; set; }
        public DateTime? updateDateTime { get; set; }
        public DateTime? deleteDateTime { get; set; }
        public bool isDelete { get; set; }
        public bool isActive { get; set; }
        public string url { get; set; }

    }
}