namespace Baithuchanh4.Application.DTOs;

public record StudentCreateDto(string FullName, string Email, DateOnly DateOfBirth, int ClassId);
public record StudentUpdateDto(string FullName, string Email, DateOnly DateOfBirth, int ClassId);
public record StudentDto(int Id, string FullName, string Email, DateOnly DateOfBirth, int ClassId);
