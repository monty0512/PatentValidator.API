namespace PatentValidator.API.Models
{
    public class PatentsViewResponse
    {
        public int Count { get; set; }
        public List<Patent> Patents { get; set; } = new();
    }

    public class Patent
    {
        public string Patent_id { get; set; } = string.Empty;
        public string Patent_number { get; set; } = string.Empty;
        public string Patent_title { get; set; } = string.Empty;
        public string Patent_abstract { get; set; } = string.Empty;
        public string Patent_date { get; set; } = string.Empty;
        public List<Inventor>? Inventors { get; set; }
        public List<Assignee>? Assignees { get; set; }
    }

    public class Inventor
    {
        public string Inventor_first_name { get; set; } = string.Empty;
        public string Inventor_last_name { get; set; } = string.Empty;
    }

    public class Assignee
    {
        public string Assignee_organization { get; set; } = string.Empty;
    }
}
