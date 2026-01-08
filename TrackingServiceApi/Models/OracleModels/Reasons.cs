using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingServiceApi.Models.OracleModels
{
    public class Reasons
    {
        public decimal? reason_id { get; set; }
        public string reason { get; set; }
        public string reason_ssa { get; set; }
    }
}
