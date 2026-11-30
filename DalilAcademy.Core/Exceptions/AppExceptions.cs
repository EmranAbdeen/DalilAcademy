namespace DalilAcademy.Core.Exceptions
{
    public class AppExceptions
    {
        public class NotFoundException(string message) : Exception(message);
        public class ConflictException(string message) : Exception(message);
        public class InvalidFileException(string message) : Exception(message);
        public class PaymentFailedException(string message) : Exception(message);
        public class ForbiddenException(string message) : Exception(message);
    }
}
