﻿using Microsoft.AspNetCore.Http;

namespace StudyRooms.Application.Abstractions.External;

public interface ICloudinaryService
{
    Task<bool> FileDeleteAsync(string filePath);
    Task<string> FileCreateAsync(IFormFile file);
}
