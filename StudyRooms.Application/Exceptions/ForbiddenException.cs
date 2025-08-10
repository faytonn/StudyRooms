namespace StudyRooms.Application.Exceptions;

public class ForbiddenException(string reason) : Exception(reason);
