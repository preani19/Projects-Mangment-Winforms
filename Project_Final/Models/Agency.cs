using Project_Final.Environment;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Final.Models
{
    public class Agency
    {
        public Guid AgencyId { get; set; }
        public string? AgencyName { get; set; }
        public int AgencyType { get; set; }

        public static DataTable GetAgencies()
        {
            return Repository.GetAll("select_agencies");
        }

        public static DataTable SearchAgencies(string name)
        {
            return Repository.GetAll(
                "search_agencies",
                new Dictionary<string, object>
                {
                    ["@name"] = name
                });
        }

        public void AddAgency()
        {
             Repository.Execute(
                "add_agencies",
                new Dictionary<string, object>
                {
                    ["@AgencyName"] = AgencyName!,
                    ["@AgencyType"] = AgencyType
                });
        }

        public void EditAgency()
        {
             Repository.Execute(
                "update_agencies",
                new Dictionary<string, object>
                {
                    ["@AgencyId"] = AgencyId,
                    ["@AgencyName"] = AgencyName!,
                    ["@AgencyType"] = AgencyType
                });
        }

        public void DeleteAgency()
        {
             Repository.Execute(
                "delete_agencies",
                new Dictionary<string, object>
                {
                    ["@AgencyId"] = AgencyId,
                    ["@AgencyType"] = AgencyType
                });
        }
    }
}
