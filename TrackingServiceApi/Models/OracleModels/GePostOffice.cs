using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingServiceApi.Models.OracleModels
{
    public class GePostOffice
    {
        public decimal? geo_post_office_id { get; set; }
        public decimal? city_id { get; set; }
        public decimal? geo_post_office_type_id { get; set; }
        public string geo_post_office_name { get; set; }
        public string geo_post_office_name_en { get; set; }
    }
}
