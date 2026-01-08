using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingServiceApi.Models.OracleModels
{
    public class RouteTypes
    {
        public decimal? route_type_id {  get; set; }
        public decimal? reason_id { get; set; }
        public string route_name { get; set; }
        public string route_name_en { get; set; }
        public string route_name_ru { get; set; }
    }
}
