namespace BusinessInterfaces.Data.Exception;

public class NotFoundException(string message) : BusinessException(message);
