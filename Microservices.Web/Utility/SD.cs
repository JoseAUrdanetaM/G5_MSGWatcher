namespace Microservices.Web.Utility
{
    public class SD
    {
        public static string GameAPIBase { get; set; }
        public static string MovieAPIBase { get; set; }
        public static string SeriesAPIBase { get; set; }
        public static string AuthAPIBase { get; set; }

        public const string RoleAdmin = "ADMIN";

        public const string RoleCustomer = "CUSTOMER";

        public const string TokenCookie = "JwtToken";
        public enum ApiType
        {
            GET,
            POST,
            PUT,
            DELETE
        }

        public enum ContentType
        {
            Json,
            MultiPartFormData
        }
    }
}
