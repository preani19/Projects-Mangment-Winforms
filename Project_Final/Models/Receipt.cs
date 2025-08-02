using Project_Final.Environment;
using System.Data;

namespace Project_Final.Models
{
    public class Receipt
    {
        public Guid RecId { get; set; }
        public Guid ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int RecType { get; set; }
        public decimal RecCost { get; set; }
        public DateTime RecDate { get; set; }
        public Guid? ImplId { get; set; }
        public string? ImplName { get; set; }
        public string? RecNotes { get; set; }

        public static DataTable GetReceipts()
            => Repository.GetAll("select_receipts");

        public static DataTable GetProjectsForReceipts()
            => Repository.GetAll("select_projects_to_receipts");

        public static DataTable GetImplementersForReceipts()
            => Repository.GetAll("select_agency_to_receipts");

        public static DataTable SearchReceipts(string name)
            => Repository.GetAll(
                "search_receipts",
                new Dictionary<string, object>
                {
                    ["@name"] = name
                });

        public void AddReceipt()
            => Repository.Execute(
                "add_reseipts",
                new Dictionary<string, object>
                {
                    ["@ProjectId"] = ProjectId,
                    ["@RecType"] = RecType,
                    ["@RecDate"] = RecDate,
                    ["@RecCost"] = RecCost,
                    ["@RecNotes"] = RecNotes ?? string.Empty,
                    ["@ImplId"] = ImplId.HasValue
                                    ? (object)ImplId.Value
                                    : DBNull.Value
                });

        public void EditReceipt()
            => Repository.Execute(
                "edit_receipts",
                new Dictionary<string, object>
                {
                    ["@RecId"] = RecId,
                    ["@ProjectId"] = ProjectId,
                    ["@RecType"] = RecType,
                    ["@RecDate"] = RecDate,
                    ["@RecCost"] = RecCost,
                    ["@RecNotes"] = RecNotes ?? string.Empty,
                    ["@ImplId"] = ImplId.HasValue
                                     ? (object)ImplId.Value
                                    : DBNull.Value
                });

        public void DeleteReceipt()
            => Repository.Execute(
                "delete_receipts",
                new Dictionary<string, object>
                {
                    ["@RecId"] = RecId
                });
    }

}
