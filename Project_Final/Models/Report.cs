using Project_Final.Environment;
using System.Data;

namespace Project_Final.Models
{
    public class Report
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public static DataTable SelectAll()
        {
            return Repository.GetAll("select_report");
        }

        public static DataTable GetByDateRange(DateTime start, DateTime end)
        {
            return Repository.GetAll(
                "report",
                new Dictionary<string, object>
                {
                    ["@StartDate"] = start,
                    ["@EndDate"] = end
                });
        }


        public static DataTable SearchByName(string name)
        {
            return Repository.GetAll(
                "search_report",
                new Dictionary<string, object>
                {
                    ["@name"] = name
                });
        }
    }

}
