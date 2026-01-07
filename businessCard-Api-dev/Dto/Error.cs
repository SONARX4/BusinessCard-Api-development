namespace BusinessCardAPI.Dto
{
    public class Error
    {
        public static readonly IEnumerable<Error> None = Array.Empty<Error>();
        private string description;

        public Error(string description)
        {
            this.description = description;
        }

        public Error(string code, string message)
        {
            Code = code;
            Message = message;
        }

        public string Message { get; }
        public string Code { get; }
    }
}
