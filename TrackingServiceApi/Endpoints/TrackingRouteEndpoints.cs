using Dapper;
using System.Text.Json.Serialization;
using TrackingServiceApi.DAL;
using TrackingServiceApi.Models;
using TrackingServiceApi.Models.OracleModels;
using TrackingServiceApi.Queries;

namespace TrackingServiceApi.Endpoints
{
    [JsonSerializable(typeof(List<TrackingRoutes>))]
    public class TrackingRouteEndpoints:BaseDbConnection
    {
        private readonly IOracleSqlText CommandText;      

        public TrackingRouteEndpoints(DapperDbConnectionFactory connection, IOracleSqlText commandText) : base(connection, "OracleConnection")
        {
            CommandText = commandText;
        }
        public async Task<Dictionary<string, List<TrackingRoutes>>> GetTrackingsByItemListAsync(List<string> codelist)
        {
            Dictionary<string, List<TrackingRoutes>> final_result = null;

            try
            {
                List<string> searchData = codelist.Where(x => x.StartsWith("TMM") || x.StartsWith("TMR") || x.StartsWith("TMG")).ToList();

                if (!searchData.Any())
                    return null;

                var result_data = await QueryAsync<TrackingRoutes>(CommandText.TemuItemCodesListSql, new { codeList = codelist.ToList() });
                var result = result_data.ToList();

                if (result == null)
                    return null;

                result = Utilities.GetParcelRoutesNew(result);
                final_result = MakeGoupingByItemCode(result);
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return final_result;
        }

        public async Task<IEnumerable<TrackingRoutes>> GetAllRoutesByTrackingCodeAsync(string trackingCode, IpsEndpoints repository)
        {
            List<TrackingRoutes> result = null;
            bool isTemu = false;
            string sqlScript = "";

            if (trackingCode.StartsWith("TMM") || trackingCode.StartsWith("TMG") || trackingCode.StartsWith("TMR"))
            {
                sqlScript = CommandText.TemuItemCodeMainSql;
                isTemu = true;
            }
            else
            {
                sqlScript = CommandText.ItemCodeMainSql;
                isTemu = false;
            }

            var result_data = await QueryAsync<TrackingRoutes>(sqlScript, new { trackingcode = new DbString { Value = trackingCode, IsAnsi = true, Length = 50 } });
            result = result_data.ToList();

            if (result == null)
                return null;

            if (isTemu)
            {
                result = Utilities.GetParcelRoutesNew(result);

                return result;
            }

            result = SelectWhereCloseForParcelType(result);

            if (result == null || result.Count() == 0)
                return null;

            result = await repository.GetIpsRoutes(result, trackingCode);

            return result;
        }

        #region Get Permanent data
        internal async Task<IEnumerable<RouteTypes>> GetAllRouteTypes()
        {
            return await QueryAsync<RouteTypes>(CommandText.RouteTypesSql);
        }

        internal async Task<IEnumerable<GePostOffice>> GetAllGePostOffices()
        {
            return await QueryAsync<GePostOffice>(CommandText.GePostOfficesSql);
        }

        internal async Task<IEnumerable<Cities>> GetAllCities()
        {
            return await QueryAsync<Cities>(CommandText.CitiesSql);
        }

        internal async Task<IEnumerable<Countries>> GetAllCountries()
        {
            return await QueryAsync<Countries>(CommandText.CountriesSql);
        }

        internal async Task<IEnumerable<Reasons>> GetAllReasons()
        {
            return await QueryAsync<Reasons>(CommandText.ReasonsSql);
        }

        internal async Task<IEnumerable<ParcelStatuses>> GetAllParcelStatuses()
        {
            return await QueryAsync<ParcelStatuses>(CommandText.ParcelStatusesSql);
        }

        internal async Task<IEnumerable<Excise_Status>> GetAllExciseStatuses()
        {
            return await QueryAsync<Excise_Status>(CommandText.ExciseStatusesSql);
        }
        #endregion

        #region vars with permanent data
        //######
        private IEnumerable<RouteTypes> RouteTypes;
        internal IEnumerable<RouteTypes> RouteTypesList
        {
            get
            {
                if (RouteTypes == null)
                    RouteTypes = GetAllRouteTypes().Result;

                return RouteTypes;
            }
            set { RouteTypes = value; }
        }

        //######
        private IEnumerable<GePostOffice> postOffices;
        internal IEnumerable<GePostOffice> PostOfficesList
        {
            get
            {
                if (postOffices == null)
                    postOffices = GetAllGePostOffices().Result;

                return postOffices;
            }
            set { postOffices = value; }
        }

        //######
        private IEnumerable<Cities> cities;
        internal IEnumerable<Cities> CitiesList
        {
            get
            {
                if (cities == null)
                    cities = GetAllCities().Result;

                return cities;
            }
            set { cities = value; }
        }

        //######
        private IEnumerable<Countries> countries;
        internal IEnumerable<Countries> CountriesList
        {
            get
            {
                if (countries == null)
                    countries = GetAllCountries().Result;

                return countries;
            }
            set { countries = value; }
        }

        //######
        private IEnumerable<Reasons> reasons;
        internal IEnumerable<Reasons> ReasonsList
        {
            get
            {
                if (reasons == null)
                    reasons = GetAllReasons().Result;

                return reasons;
            }
            set { reasons = value; }
        }
        //#####
        private IEnumerable<ParcelStatuses> parcelStatuses;
        internal IEnumerable<ParcelStatuses> ParcelStatusesList
        {
            get
            {
                if (parcelStatuses == null)
                    parcelStatuses = GetAllParcelStatuses().Result;

                return parcelStatuses;
            }
            set { parcelStatuses = value; }
        }

        //#####
        private IEnumerable<Excise_Status> exciseStatus;
        internal IEnumerable<Excise_Status> ExceseStatusList
        {
            get
            {
                if (exciseStatus == null)
                    exciseStatus = GetAllExciseStatuses().Result;

                return exciseStatus;
            }
            set { exciseStatus = value; }
        }

        #endregion

        #region private functions

        private Dictionary<string, List<TrackingRoutes>> MakeGoupingByItemCode(List<TrackingRoutes> lstRoutes)
        {
            Dictionary<string, List<TrackingRoutes>> result_final = null;

            var itemCodeList = lstRoutes.Select(x => x.INTERNAL_CODE).Distinct().ToList();

            result_final = new Dictionary<string, List<TrackingRoutes>>();

            for (int i = 0; i < itemCodeList.Count; i++)
            {
                result_final.Add(itemCodeList[i], lstRoutes.Where(x => x.INTERNAL_CODE == itemCodeList[i]).ToList());
            }

            return result_final;
        }

        private List<TrackingRoutes> SelectWhereCloseForParcelType(List<TrackingRoutes> query_t)
        {
            List<TrackingRoutes> result;

            //  Stopwatch sw = new Stopwatch();
            //  sw.Start();

            var query = query_t.FirstOrDefault();

            if (query?.PARCEL_ROUTE_TYPE_ID == 3 || query?.PARCEL_ROUTE_TYPE_ID == 4) //inbound/outbound
            {
                if (query?.PARCEL_TYPE_ID == 55) //ems
                {
                    result = Utilities.GetEmsRoutesNew(query_t);
                }
                else
                if (query?.HOME_DELIVERY == 0 &&
                   (query?.PARCEL_TYPE_ID == 40 || query?.PARCEL_TYPE_ID == 8 ||
                   query?.PARCEL_TYPE_ID == 1 || query?.PARCEL_TYPE_ID == 3)) //letter
                {
                    result = Utilities.GetLetterRoutesNew(query_t);
                }
                else
                if (query?.HOME_DELIVERY == 1) //misatanai
                {
                    if (query?.PARCEL_TYPE_ID == 40 || query?.PARCEL_TYPE_ID == 8 ||
                        query?.PARCEL_TYPE_ID == 1 || query?.PARCEL_TYPE_ID == 3) //letter
                    {
                        result = Utilities.GetLetterRoutesNew(query_t);
                    }
                    else
                    {
                        result = Utilities.GetParcelRoutesNew(query_t);
                    }
                }
                else
                if (string.IsNullOrEmpty(query?.IPS_TRACKING_CODE) == false &&
                    query.IPS_TRACKING_CODE.EndsWith("GE") &&
                    (
                     query.IPS_TRACKING_CODE.StartsWith("RB") ||
                     query.IPS_TRACKING_CODE.StartsWith("RA") ||
                     query.IPS_TRACKING_CODE.StartsWith("CA") ||
                     query.IPS_TRACKING_CODE.StartsWith("CB") ||
                     query.IPS_TRACKING_CODE.StartsWith("RC"))
                    )
                {
                    result = Utilities.GetRoutesOutbound(query_t);
                }
                else
                {
                    result = Utilities.GetParcelRoutesNew(query_t);
                }
            }
            else//internal
            {
                result = Utilities.GetRoutesInternalNew(query_t);
            }

            result = Utilities.ChangeRouteStatus(result);

            //   sw.Stop();
            //   TimeSpan ts = sw.Elapsed;
            //   string elapsedTimeFormatted = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            return result;
        }
        private List<TrackingRoutes> CreateMainQueryData(IEnumerable<TrackingRoutesPartly> mainData)
        {
            List<TrackingRoutes> result = (from m in mainData.ToList()
                                           join rr in RouteTypesList.ToList()
                                           on m.route_type_id equals rr.route_type_id

                                           join gpo in PostOfficesList.ToList()
                                           on m?.office_id equals gpo.geo_post_office_id into gpot
                                           from gp1 in gpot.DefaultIfEmpty()

                                           join c1 in CitiesList.ToList()
                                           on gp1?.city_id equals c1.city_id into citt
                                           from ct in citt.DefaultIfEmpty()

                                           join cnt in CountriesList.ToList()
                                           on m.country_code equals cnt.country_ab into cntt
                                           from country in cntt.DefaultIfEmpty()

                                           join rsn1 in ReasonsList.ToList()
                                           on m.reason_id equals rsn1.reason_id into rsnt
                                           from rsn in rsnt.DefaultIfEmpty()

                                           join pst1 in ParcelStatusesList.ToList()
                                           on m.parcel_status_id equals pst1.parcel_status_id into pstt
                                           from pst in pstt.DefaultIfEmpty()

                                           join ec1 in ExceseStatusList.ToList()
                                           on m.excise_status_id equals ec1.excise_status_id into ect
                                           from ec in ect.DefaultIfEmpty()

                                           select new TrackingRoutes
                                           {
                                               TRACKING_CODE = m.internal_code,
                                               IPS_TRACKING_CODE = m.ips_tracking_code,
                                               INTERNAL_CODE = m.internal_code,
                                               ROUTE_TYPE_NAME = rr.route_name,
                                               ROUTE_NAME_EN = rr.route_name_en,
                                               ROUTE_NAME_RU = rr.route_name_ru,
                                               PARCEL_STATUS_NAME = pst?.parcel_status_name,
                                               ROUTING_DATE_TIME = m.routing_date_time.Value.ToString("yyyy.MM.dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
                                               OFFICE_INDEX = gp1?.geo_post_office_name,
                                               COUNTRY_CODE = m.country_code,
                                               ROUTE_TYPE_ID = m.route_type_id,
                                               ORDERING_INDX = m.routing_date_time,
                                               PARCEL_ID = m.parcel_id,
                                               CITY_NAME_EN = ct?.city_name_en,
                                               CITY_NAME_GE = ct?.city_name_ge,
                                               CITY_NAME_RU = ct?.city_name_en,
                                               OFFICE_INDEX_EN = gp1?.geo_post_office_name_en, //(gp1 == null || gp1.geo_post_office_type_id == null) ? String.Empty : (gp1.geo_post_office_type_id == 7 || gp1.geo_post_office_type_id == 9) ? gp1.geo_post_office_name_en.Substring(0, 5) : (gp1.geo_post_office_type_id != 1 && gp1.geo_post_office_type_id != 4) ? gp1.geo_post_office_name_en.Substring(0, 4) : gp1.geo_post_office_name_en,
                                               COUNTRY_GE = country?.country_ge,
                                               COUNTRY_EN = country?.country_en,
                                               COUNTRY_RU = country?.country_en,
                                               OFFICE_TYPE_ID = gp1?.geo_post_office_type_id,
                                               EXCISE_STATUS_NAME_EN = ec?.excise_status_name_en,
                                               EXCISE_STATUS_NAME_GE = ec?.excise_status,
                                               EXCISE_STATUS_ID = ec?.excise_status_id,
                                               APPLICATION_ID = m.application_id,
                                               REASON = rsn?.reason,
                                               REASON_EN = rsn?.reason_ssa,
                                               LETTER_TYPE_ID = m.letter_type_id,
                                               PARCEL_TYPE_ID = m.parcel_type_id,
                                               PARCEL_ROUTE_TYPE_ID = m.parcel_route_type_id,
                                               HOME_DELIVERY = m.home_delivary
                                           }).ToList();

            return result;
        }
        #endregion
    }
}
