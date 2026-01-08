using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingServiceApi.Models
{
    public class TrackingRoutes
    {
        public string TRACKING_CODE { get; set; }
        public string INTERNAL_CODE { get; set; }
        public string IPS_TRACKING_CODE { get; set; }
        public string ROUTE_TYPE_NAME { get; set; }
        public string PARCEL_STATUS_NAME { get; set; }
        public string ROUTING_DATE_TIME { get; set; }
        public string ROUTE_NAME_EN { get; set; }
        public string ROUTE_NAME_RU { get; set; }
        public string OFFICE_INDEX { get; set; }
        public string COUNTRY_CODE { get; set; }
        public decimal? ROUTE_TYPE_ID { get; set; }
        public DateTime? ORDERING_INDX { get; set; }
        public decimal? PARCEL_ID { get; set; }
        public string CITY_NAME_GE { get; set; }
        public string OFFICE_INDEX_EN { get; set; }
        public string OFFICE_INDEX_RU { get; set; }
        public string CITY_NAME_EN { get; set; }
        public string CITY_NAME_RU { get; set; }
        public string COMMENT { get; set; }
        public decimal? PARCEL_TYPE_ID { get; set; }
        public string? REASON { get; set; }
        public string? REASON_EN { get; set; }
        public string COUNTRY_GE { get; set; }
        public string COUNTRY_EN { get; set; }
        public string COUNTRY_RU { get; set; }
        public decimal? OFFICE_TYPE_ID { get; set; }
        public string EXCISE_STATUS_NAME_EN { get; set; }
        public string EXCISE_STATUS_NAME_GE { get; set; }
        public decimal? EXCISE_STATUS_ID { get; set; }
        public decimal? APPLICATION_ID { get; set; }
        public decimal? LETTER_TYPE_ID { get; set; }
        public decimal? PARCEL_ROUTE_TYPE_ID { get; set; }
        public int? HOME_DELIVERY { get; set; }
    }   
}
