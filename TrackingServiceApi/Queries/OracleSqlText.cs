using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingServiceApi.Queries
{
    public class OracleSqlText:IOracleSqlText
    {
        public string GePostOfficesSql => "select geo_post_office_id,city_id, case when geo_post_office_type_id=7 or geo_post_office_type_id=9 then substr(geo_post_office_name,0, 5) "+ 
                                          "when geo_post_office_type_id<>1 and geo_post_office_type_id<>4 then substr(geo_post_office_name,0, 4) "+
                                          "else geo_post_office_name end as geo_post_office_name,geo_post_office_type_id,case when geo_post_office_type_id=7 or geo_post_office_type_id=9 then substr(geo_post_office_name_en,0, 5) " +
                                          "when geo_post_office_type_id<>1 and geo_post_office_type_id<>4 then substr(geo_post_office_name_en,0, 4) " +
                                          "else geo_post_office_name_en end as geo_post_office_name_en  from geopost.ge_post_office";
        public string CitiesSql => "select city_id,city_name_ge,city_name_en from geopost.cities";
        public string CountriesSql => "select country_ab, country_ge,country_en from geopost.countries";
        public string ReasonsSql => "select reason_id,reason,reason_ssa from geopost.reasons";
        public string ExciseStatusesSql => "select excise_status_id,excise_status_name_en,excise_status from geopost.excise_status";
        public string RouteTypesSql => "select route_type_id,route_name,route_name_en, route_name_ru from geopost.route_types_global";
        public string ParcelStatusesSql => "select parcel_status_id, parcel_status_name from geopost.parcel_statuses";
        public string TemuItemCodeMainSql => @"select * from geopost.v_tracking_routes where internal_code=:trackingCode";
        public string TemuItemCodesListSql => @"select * from geopost.v_tracking_routes where internal_code IN :codeList";
        public string ItemCodeMainSql => @"SELECT p.parcel_id,p.tracking_code,p.internal_code,p.ips_tracking_code,
                                                      p.transit_type_id,p.is_active as parcel_is_active,p.parcel_status_id,p.home_delivery,p.excise_status_id,r.reason_id,
                                                      p.parcel_route_type_id, p.parcel_type_id,p.home_delivery as home_delivery,
                                                      p.create_date ,pss.application_id, r.routing_date_time, r.office_id,r.route_type_id,r.country_code,r.rec_office_id FROM geopost.parcels p 
                                                      INNER JOIN geopost.routes r ON p.parcel_id = r.parcel_id LEFT JOIN geopost.parcel_settings pss ON pss.parcel_id=p.parcel_id
                                                      where r.is_active = 1 and r.letter_type_id is null and (p.internal_code=:trackingCode or p.tracking_code=:trackingCode or p.ips_tracking_code=:trackingCode)";
    }
}
