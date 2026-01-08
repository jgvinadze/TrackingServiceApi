using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace TrackingServiceApi.Models.OracleModels
{
    public class ParcelStatuses
    {
        public decimal? parcel_status_id {  get; set; }
        public string parcel_status_name { get; set; }
    }
}
