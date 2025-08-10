namespace StudyRooms.Application.Exceptions;

public class ValidationException(string reason) : Exception(reason);
