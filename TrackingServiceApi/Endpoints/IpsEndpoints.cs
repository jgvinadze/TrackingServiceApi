using System.Text.Json.Serialization;
using TrackingServiceApi.DAL;
using TrackingServiceApi.Models;
using TrackingServiceApi.Models.IpsModels;

namespace TrackingServiceApi.Endpoints
{
    [JsonSerializable(typeof(List<TrackingRoutes>))]
    public class IpsEndpoints:BaseDbConnection
    {
        public IpsEndpoints(DapperDbConnectionFactory connection) : base(connection, "IpsDbConnection")
        {

        }

        private async Task<IEnumerable<IPS_ROUTES_PARTLY>> GetRoutesFromIps(string trackingCode)
        {
            return await ExecStoredProcAsync<IPS_ROUTES_PARTLY>("GET_EVENTS_BY_ITEM_CODE", new { @ITEM_CODE = trackingCode });
        }

        public async Task<List<TrackingRoutes>> GetIpsRoutes(List<TrackingRoutes> lstTrackingRoutes, string trackingCode)
        {
            var data = lstTrackingRoutes.FirstOrDefault();

            if (data.PARCEL_TYPE_ID == 55 && data.PARCEL_ROUTE_TYPE_ID == 3)
            {
                List<IPS_ROUTES_PARTLY> result_temp = new();
                List<TrackingRoutes> result = null;

                IEnumerable<IPS_ROUTES_PARTLY> resultIpsRoutes = await GetRoutesFromIps(trackingCode);

                result_temp.AddRange(resultIpsRoutes);

                result = result_temp.Select(t => new TrackingRoutes
                {
                    APPLICATION_ID = 1,
                    COUNTRY_CODE = "",
                    COUNTRY_EN = t.COUNTRY_EN,
                    COUNTRY_GE = t.COUNTRY_EN,
                    COUNTRY_RU = t.COUNTRY_EN,
                    EXCISE_STATUS_ID = data.EXCISE_STATUS_ID,
                    EXCISE_STATUS_NAME_EN = data.EXCISE_STATUS_NAME_EN,
                    EXCISE_STATUS_NAME_GE = data.EXCISE_STATUS_NAME_GE,
                    INTERNAL_CODE = trackingCode,
                    IPS_TRACKING_CODE = trackingCode,
                    ORDERING_INDX = t.EVENT_LCL_DT,
                    PARCEL_ID = data.PARCEL_ID,
                    PARCEL_STATUS_NAME = data.PARCEL_STATUS_NAME,
                    ROUTE_TYPE_ID = t.CARRIER_EVENT_CD,
                    ROUTING_DATE_TIME = t.EVENT_LCL_DT.Value.ToString("yyyy.MM.dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
                    ROUTE_TYPE_NAME = t.EVENT_TYPE_NM + " " + t.EDI_NAME,
                    ROUTE_NAME_EN = t.EVENT_TYPE_NM + " " + t.EDI_NAME,
                    ROUTE_NAME_RU = t.EVENT_TYPE_NM + " " + t.EDI_NAME
                }).ToList();

                lstTrackingRoutes.AddRange(result);
            }

            lstTrackingRoutes.OrderByDescending(x => x.ORDERING_INDX);

            return lstTrackingRoutes;
        }
    }
}
