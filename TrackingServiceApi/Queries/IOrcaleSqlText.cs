using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingServiceApi.Queries
{
    public interface IOracleSqlText
    {
         string TemuItemCodeMainSql { get; }
         string TemuItemCodesListSql { get; }
         string ItemCodeMainSql { get; }
         string GePostOfficesSql { get; }
         string CitiesSql { get; }
         string CountriesSql {  get; }
         string ReasonsSql {  get; }
         string ExciseStatusesSql {  get; }
         string RouteTypesSql { get; }
         string ParcelStatusesSql { get; }
    }
}
