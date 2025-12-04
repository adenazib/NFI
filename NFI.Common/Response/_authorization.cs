namespace RG2025_BPA.Common.Library.Response
{
    public class _authorization
    {
        public string token { get; set; }
        public string username { get; set; }
        public string fullname { get; set; }
        public string position { get; set; }
        public string email { get; set; }
        public int eventId { get; set; }
        public DateTime expires { get; set; }
        public string userId { get; set; }
        public string roleId { get; set; }
        public string appsId { get; set; }
        public int brandId { get; set; }
        public bool superuser { get; set; }
    }
}
