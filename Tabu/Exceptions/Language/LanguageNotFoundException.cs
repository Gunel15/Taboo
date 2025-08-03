namespace Tabu.Exceptions.Language
{
    public class LanguageNotFoundException : Exception, IBaseException
    {
        public LanguageNotFoundException()
        {
            ErrorMessage = "Language is not found!";
        }

        public LanguageNotFoundException(string? message, Exception? innerException) : base(message, innerException)
        {
            ErrorMessage=message;
        }

        public int StatusCode => StatusCodes.Status404NotFound;

        public string ErrorMessage {  get; }
    }
}
