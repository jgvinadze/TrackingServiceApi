using System.Diagnostics;
using TrackingServiceApi.Models;

namespace TrackingServiceApi
{
    public static class Utilities
    {
        public static List<TrackingRoutes> GetEmsRoutesNew(List<TrackingRoutes> query_final)
        {
            List<TrackingRoutes> result = new List<TrackingRoutes>();

            var data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 83 && x.COUNTRY_CODE == "GE").AsQueryable(); //customs clearance
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 1 && x.COUNTRY_CODE == "GE").AsQueryable(); //customs clearance
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 105 && x.COUNTRY_CODE == "GE").AsQueryable(); //customs clearance
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 29 && x.COUNTRY_CODE == "GE").AsQueryable(); //customs clearance
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 75 && x.COUNTRY_CODE == "GE").AsQueryable(); //held by customs
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 30 && x.COUNTRY_CODE == "GE").AsQueryable(); //return from customs
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 77 && x.COUNTRY_CODE == "GE").AsQueryable(); //sent from office of exchange
            result.AddRange(data_ems_lst);

            if (query_final.FirstOrDefault().EXCISE_STATUS_ID == 1)
            {
                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 27 && x.COUNTRY_CODE == "GE").AsQueryable(); //arrived at post office
                result.AddRange(data_ems_lst);

                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 67 && x.COUNTRY_CODE == "GE").AsQueryable(); //available to pick up /adressee informed
                result.AddRange(data_ems_lst);
            }
            else
            {
                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 27 && x.COUNTRY_CODE == "GE").AsQueryable(); //arrived at post office
                foreach (var d in data_ems_lst)
                    if (d.CITY_NAME_GE != null && d.CITY_NAME_GE.Contains("თბილისი") == false)
                        result.Add(d);

                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 51 && x.COUNTRY_CODE == "GE").AsQueryable(); //out for delivery
                result.AddRange(data_ems_lst);

                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 11 && x.COUNTRY_CODE == "GE").AsQueryable(); //unsuccessful delivery attempt
                result.AddRange(data_ems_lst);

                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 109 && x.COUNTRY_CODE == "GE").AsQueryable(); //unsuccessful delivery attempt
                result.AddRange(data_ems_lst);

                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 110 && x.COUNTRY_CODE == "GE").AsQueryable(); //unsuccessful delivery attempt
                result.AddRange(data_ems_lst);
            }

            var data_ems_from_currier = query_final.Where(x => x.ROUTE_TYPE_ID == 11 && x.COUNTRY_CODE == "GE").AsQueryable();
            foreach (var d in data_ems_from_currier)
                data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 27 && x.ORDERING_INDX > d.ORDERING_INDX && x.COUNTRY_CODE == "GE").AsQueryable(); //after unsuccessful delivery try to show arrived at post office
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 3 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 21 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 55 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery to sender
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 102 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery to sender
            result.AddRange(data_ems_lst);

            //tu dabrunebulia gamomgzavnTan
            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 49 && x.COUNTRY_CODE == "GE").AsQueryable(); //at sorting center
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 64 && x.COUNTRY_CODE == "GE").AsQueryable(); //sent to abroad
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => (x.ROUTE_TYPE_ID == 1 || x.ROUTE_TYPE_ID == 50 || x.ROUTE_TYPE_ID == 105) && x.COUNTRY_CODE == "GE").AsQueryable(); //recieved from customer
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 123 && x.COUNTRY_CODE == "GE").AsQueryable(); //at customs               axali ruti sabaJosi eqsportisTvis
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 75 && x.COUNTRY_CODE == "GE").AsQueryable(); //held at customs
            result.AddRange(data_ems_lst);

            data_ems_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 30 && x.COUNTRY_CODE == "GE").AsQueryable(); //returned from customs
            result.AddRange(data_ems_lst);

            //foreighn routes
            data_ems_lst = query_final.Where(x => x.COUNTRY_CODE != "GE" && x.COUNTRY_CODE != null).AsQueryable(); //all abroads routes
            if (data_ems_lst != null)
                result.AddRange(data_ems_lst);

            return result.ToList();
        }

        public static List<TrackingRoutes> GetRoutesOutbound(List<TrackingRoutes> query_final)
        {
            List<TrackingRoutes> result = new List<TrackingRoutes>();

            var data_ems = query_final.Where(x => (x.ROUTE_TYPE_ID == 1 || x.ROUTE_TYPE_ID == 50 || x.ROUTE_TYPE_ID == 105) && x.COUNTRY_CODE == "GE").FirstOrDefault(); //recieved from customer
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 49 && x.COUNTRY_CODE == "GE").FirstOrDefault(); //at sorting center
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 123 && x.COUNTRY_CODE == "GE").FirstOrDefault(); //at customs               axali ruti sabaJosi eqsportisTvis
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 75 && x.COUNTRY_CODE == "GE").FirstOrDefault(); //held at customs
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 30 && x.COUNTRY_CODE == "GE").FirstOrDefault(); //returned from customs
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 64 && x.COUNTRY_CODE == "GE").FirstOrDefault(); //sent to abroad
            if (data_ems != null)
                result.Add(data_ems);

            var data_ems_list = query_final.Where(x => x.COUNTRY_CODE != "GE" && x.COUNTRY_CODE != null); //all abroads routes
            result.AddRange(data_ems_list);//all foreign routes

            return result;
        }

        public static List<TrackingRoutes> GetRoutesInternalNew(List<TrackingRoutes> query_final)
        {
            List<TrackingRoutes> result = new List<TrackingRoutes>();

            var data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 1 || x.ROUTE_TYPE_ID == 50 || x.ROUTE_TYPE_ID == 105).FirstOrDefault(); //recieved from customer
            if (data_ems != null)
                result.Add(data_ems);

            var data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 49).OrderByDescending(x => x.ORDERING_INDX).AsQueryable();     //received at sorting center
            result.AddRange(data_lst);

            data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 127).OrderByDescending(x => x.ORDERING_INDX).AsQueryable();     //received at sorting center
            result.AddRange(data_lst);

            data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 27).OrderByDescending(x => x.ORDERING_INDX).AsQueryable();    //arrived at post office
            result.AddRange(data_lst);

            if (query_final.FirstOrDefault().HOME_DELIVERY == 0)
            {
                data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 67).AsQueryable(); //available to pick up /adressee informed
                result.AddRange(data_lst);
            }
            else
            {
                data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 51).AsQueryable(); //out for delivery
                result.AddRange(data_lst);

                data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 112).AsQueryable(); //out for delivery
                result.AddRange(data_lst);

                data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 11).AsQueryable(); //unsuccessful delivery attempt
                result.AddRange(data_lst);

                data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 109).AsQueryable(); //unsuccessful delivery attempt
                result.AddRange(data_lst);

                data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 110).AsQueryable(); //unsuccessful delivery attempt
                result.AddRange(data_lst);
            }

            var data_from_currier = query_final.Where(x => x.ROUTE_TYPE_ID == 11).AsQueryable();
            if (data_from_currier != null && data_from_currier.Count() > 0)
            {
                foreach (var a in data_from_currier)
                {
                    data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 27 && x.ORDERING_INDX > a.ORDERING_INDX).OrderByDescending(x => x.ORDERING_INDX).AsQueryable(); //after unsuccessful delivery try to show arrived at post office
                    result.AddRange(data_lst);
                }
            }

            data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 3).AsQueryable(); //delivery
            result.AddRange(data_lst);

            data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 21).AsQueryable(); //delivery
            result.AddRange(data_lst);

            data_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 55).AsQueryable(); //delivery to sender
            result.AddRange(data_lst);

            return result;
        }

        public static List<TrackingRoutes> GetGPRoutesOut(IQueryable<TrackingRoutes> query_final)
        {
            List<TrackingRoutes> result = new List<TrackingRoutes>();

            var data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 1 || x.ROUTE_TYPE_ID == 105).FirstOrDefault(); //arrived at office of exchange
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 21).FirstOrDefault(); //delivery
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 13).FirstOrDefault();
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 14).FirstOrDefault();
            if (data_ems != null)
                result.Add(data_ems);

            return result;
        }

        public static List<TrackingRoutes> GetGPRoutesInb(IQueryable<TrackingRoutes> query_final)
        {
            List<TrackingRoutes> result = new List<TrackingRoutes>();

            var data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 1).FirstOrDefault(); //arrived at office of exchange
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 29).FirstOrDefault();     //customs clearance
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 75).FirstOrDefault();     //held by customs
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 30).FirstOrDefault();    //return from customs
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 77 || x.ROUTE_TYPE_ID == 97).FirstOrDefault();    //sent from office of exchange
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 27).OrderByDescending(x => x.ORDERING_INDX).FirstOrDefault();    //arrived at post office
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 67).FirstOrDefault(); //available to pick up /adressee informed
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 3).FirstOrDefault(); //delivery
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 21).FirstOrDefault(); //delivery
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 55).FirstOrDefault(); //delivery to sender
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 13).FirstOrDefault();
            if (data_ems != null)
                result.Add(data_ems);

            data_ems = query_final.Where(x => x.ROUTE_TYPE_ID == 14).FirstOrDefault();
            if (data_ems != null)
                result.Add(data_ems);

            return result;
        }

        public static List<TrackingRoutes> GetParcelRoutesNew(List<TrackingRoutes> query_final)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            List<TrackingRoutes> result = new List<TrackingRoutes>();

            var data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 777 && x.COUNTRY_CODE == "GE").AsQueryable();     //customs clearance
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 1 && x.COUNTRY_CODE == "GE").AsQueryable();     //customs clearance
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 105 && x.COUNTRY_CODE == "GE").AsQueryable();     //customs clearance
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 29 && x.COUNTRY_CODE == "GE").AsQueryable();     //customs clearance
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 75 && x.COUNTRY_CODE == "GE").AsQueryable();     //held by customs
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 30 && x.COUNTRY_CODE == "GE").AsQueryable();    //return from customs
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => (x.ROUTE_TYPE_ID == 77 || x.ROUTE_TYPE_ID == 97) && x.COUNTRY_CODE == "GE").AsQueryable();    //sent from office of exchange
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 27 && x.COUNTRY_CODE == "GE").OrderByDescending(x => x.ORDERING_INDX).AsQueryable();    //arrived at post office
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 67 && x.COUNTRY_CODE == "GE").AsQueryable(); //available to pick up /adressee informed
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 107 && x.COUNTRY_CODE == "GE" && x.APPLICATION_ID == 78).AsQueryable(); //generate courrier manifest
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 51 && x.COUNTRY_CODE == "GE" && x.APPLICATION_ID == 78).AsQueryable(); //picked up by currier
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 54 && x.COUNTRY_CODE == "GE" && x.APPLICATION_ID == 78).AsQueryable(); //picked up by currier
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 108 && x.COUNTRY_CODE == "GE" && x.APPLICATION_ID == 78).AsQueryable(); //return to service center
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 112 && x.COUNTRY_CODE == "GE" && x.APPLICATION_ID == 78).AsQueryable(); //return to service center
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 11 && x.COUNTRY_CODE == "GE" && x.APPLICATION_ID == 78).AsQueryable(); //Returned to sender
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 141 && x.COUNTRY_CODE == "GE").AsQueryable(); //Returned to sender
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 3 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 21 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 55 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery to sender
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 118 && x.COUNTRY_CODE == "GE" && x.APPLICATION_ID == 78).AsQueryable(); //passed to government
            result.AddRange(data_parcel_lst);

            //tu dabrunebulia gamomgzavnTan
            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 49 && x.COUNTRY_CODE == "GE").AsQueryable(); //at sorting center
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 64 && x.COUNTRY_CODE == "GE").AsQueryable(); //sent to abroad
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 101 && x.COUNTRY_CODE == "GE").AsQueryable(); //sent to abroad
            result.AddRange(data_parcel_lst);

            data_parcel_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 137 && x.COUNTRY_CODE == "GE").AsQueryable(); //sent to abroad
            result.AddRange(data_parcel_lst);

            //foreighn routes
            data_parcel_lst = query_final.Where(x => x.COUNTRY_CODE != "GE" && x.COUNTRY_CODE != null).AsQueryable(); //all abroads routes
            result.AddRange(data_parcel_lst);

            sw.Stop();
            TimeSpan ts = sw.Elapsed;
            string elapsedTimeFormatted = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            return result;
        }

        public static List<TrackingRoutes> GetLetterRoutesNew(List<TrackingRoutes> query_final)
        {
            //   LogFile("7");

            List<TrackingRoutes> result = new List<TrackingRoutes>();

            var data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 83 && x.COUNTRY_CODE == "GE").AsQueryable(); //arrived at office of exchange
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 1 && x.COUNTRY_CODE == "GE").AsQueryable(); //arrived at office of exchange
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 105 && x.COUNTRY_CODE == "GE").AsQueryable(); //arrived at office of exchange
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 29 && x.COUNTRY_CODE == "GE").AsQueryable();     //customs clearance
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 75 && x.COUNTRY_CODE == "GE").AsQueryable();     //held by customs
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 30 && x.COUNTRY_CODE == "GE").AsQueryable();    //return from customs
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 129 && x.COUNTRY_CODE == "GE").AsQueryable();    //ready for transit
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => (x.ROUTE_TYPE_ID == 77 || x.ROUTE_TYPE_ID == 97) && x.COUNTRY_CODE == "GE").AsQueryable();    //sent from office of exchange
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => (x.ROUTE_TYPE_ID == 49 || x.ROUTE_TYPE_ID == 95) && x.OFFICE_INDEX == "0100").OrderByDescending(x => x.ORDERING_INDX).AsQueryable();//arrived at sorting center
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => (x.ROUTE_TYPE_ID == 78 || x.ROUTE_TYPE_ID == 98) && x.OFFICE_INDEX == "0100").OrderByDescending(x => x.ORDERING_INDX).AsQueryable();
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 27 && x.COUNTRY_CODE == "GE").OrderByDescending(x => x.ORDERING_INDX).AsQueryable();    //arrived at post office
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 67 && x.COUNTRY_CODE == "GE").OrderByDescending(x => x.ORDERING_INDX).AsQueryable(); //available to pick up /adressee informed
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 11 && x.COUNTRY_CODE == "GE").AsQueryable(); //unsuccessful delivery attempt
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 109 && x.COUNTRY_CODE == "GE").AsQueryable(); //unsuccessful delivery attempt
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 110 && x.COUNTRY_CODE == "GE").AsQueryable(); //unsuccessful delivery attempt
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 51 && x.COUNTRY_CODE == "GE").AsQueryable(); //out for delivery
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 112 && x.COUNTRY_CODE == "GE").AsQueryable(); //out for delivery
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 3 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 21 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 55 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery to sender
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 102 && x.COUNTRY_CODE == "GE").AsQueryable(); //delivery to sender
            result.AddRange(data_letter_lst);

            data_letter_lst = query_final.Where(x => x.ROUTE_TYPE_ID == 64 && x.COUNTRY_CODE == "GE").AsQueryable(); //send to abroad
            result.AddRange(data_letter_lst);

            //foreighn routes
            data_letter_lst = query_final.Where(x => x.COUNTRY_CODE != "GE" && x.COUNTRY_CODE != null).AsQueryable(); //all abroads routes
            result.AddRange(data_letter_lst);

            //  LogFile("8");

            return result;
        }

        public static List<TrackingRoutes> ChangeRouteStatus(List<TrackingRoutes> result)
        {
            foreach (var tmp in result)
            {
                tmp.ROUTE_TYPE_NAME = ((tmp.ROUTE_TYPE_ID == 21) ? "გზავნილი ჩაბარებულია (" + tmp.COUNTRY_GE + ")" :
                                                                tmp.ROUTE_TYPE_NAME + " " + ((string.IsNullOrEmpty(tmp.REASON)) ? "" : "/") + tmp.REASON + " (" + tmp.COUNTRY_GE + ")");
                tmp.ROUTE_NAME_EN = ((tmp.ROUTE_TYPE_ID == 21) ? "Picked up by the addressee (" + tmp.COUNTRY_EN + ")" : ((tmp.ROUTE_TYPE_ID == 3) ? "Delivered to the addressee (" + tmp.COUNTRY_EN + ")" :
                                                                tmp.ROUTE_NAME_EN + " " + ((string.IsNullOrEmpty(tmp.REASON_EN)) ? "" : "/") + tmp.REASON_EN + " (" + tmp.COUNTRY_EN + ")"));
                tmp.COUNTRY_CODE = tmp.COUNTRY_CODE ?? "GE";

                tmp.ROUTE_NAME_RU = tmp.ROUTE_NAME_RU + " (" + tmp.COUNTRY_RU + ")";
            }

            return result.OrderByDescending(x => x.ORDERING_INDX).Distinct().ToList();
        }
    }
}
