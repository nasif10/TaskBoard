namespace TaskBoard.Models
{
    public class Tasks
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string OrgId { get; set; }
        public string OrgName { get; set; }
        public string Type { get; set; }
        public string Priority { get; set; }
        public string UserCreated { get; set; }
        public string UserCreatedName { get; set; }
        public string UserAssigned { get; set; }
        public string UserAssignedName { get; set; }
        public string Createdat { get; set; }
        public string DueDate { get; set; }
        public string DueDate1 { get; set; }
        public string Startedat { get; set; }
        public string Completedat { get; set; }
        public string Completedat1 { get; set; }
        public string Status { get; set; }
    }
}
