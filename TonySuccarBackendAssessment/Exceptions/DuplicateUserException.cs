namespace TonySuccarBackendAssessment.Exceptions
{
    public class DuplicateUserException : Exception
    {
        public DuplicateUserException(string field)
            : base($"Account already exists. There is an account registered with this {field}. Please log in to continue.")
        {
            Field = field;
        }

        public string Field { get; set; }
    }
}
