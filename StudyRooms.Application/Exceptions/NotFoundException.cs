namespace StudyRooms.Application.Exceptions;

public class NotFoundException(string what) : Exception($"{what} not found");
