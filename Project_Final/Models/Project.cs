using Project_Final.Environment;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Final.Models
{
    public class Project
    {
        public Guid ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int ProjectType { get; set; }
        public decimal ProjectCost { get; set; }
        public Guid BefId { get; set; }
        public string? BefName { get; set; }
        public DateTime ProjectDate { get; set; }

        public static DataTable GetProjects()
        {
            return Repository.GetAll("select_projects");
        }

        public static DataTable GetBenf()
        {
            return Repository.GetAll("select_benf");
        }

        public static DataTable SearchProjects(string name)
        {
            return Repository.GetAll(
                "search_projects",
                new Dictionary<string, object>
                {
                    ["@name"] = name
                });
        }

        public void AddProject()
        {
             Repository.Execute(
                "add_projects",
                new Dictionary<string, object>
                {
                    ["@ProjectName"] = ProjectName!,
                    ["@ProjectType"] = ProjectType,
                    ["@ProjectDate"] = ProjectDate,
                    ["@ProjectCost"] = ProjectCost,
                    ["@BefId"] = BefId
                });
        }

        public void EditProject()
        {
             Repository.Execute(
                "edit_projects",
                new Dictionary<string, object>
                {
                    ["@ProjectId"] = ProjectId,
                    ["@ProjectName"] = ProjectName!,
                    ["@ProjectType"] = ProjectType,
                    ["@ProjectDate"] = ProjectDate,
                    ["@ProjectCost"] = ProjectCost,
                    ["@BefId"] = BefId
                });
        }

        public void DeleteProject()
        {
             Repository.Execute(
                "delete_projects",
                new Dictionary<string, object>
                {
                    ["@ProjectId"] = ProjectId
                });
        }
    }


}
