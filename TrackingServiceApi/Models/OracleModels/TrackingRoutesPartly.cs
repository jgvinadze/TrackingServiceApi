using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingServiceApi.Models.OracleModels
{
    public class TrackingRoutesPartly
    {
        public decimal? parcel_id { get; set; }
        public decimal? route_id { get; set; }
        public decimal? route_type_id { get; set; }
        public decimal? office_id { get; set; }
        public decimal? letter_type_id { get; set; }
        public decimal? application_id { get; set; }
        public decimal? transit_type_id { get; set; }
        public decimal? excise_status_id { get; set; }
        public decimal? parcel_route_type_id { get; set; }
        public decimal? parcel_type_id { get; set; }
        public decimal? parcel_status_id { get; set; }
        public decimal? reason_id { get; set; }
        public string internal_code { get; set; }
        public string ips_tracking_code { get; set; }
        public string tracking_code { get; set; }
        public DateTime? routing_date_time { get; set; }
        public string country_code { get; set; }
        public int? home_delivary { get; set; }
        public decimal? rec_office_id { get; set; }
    }
}
