namespace TestProject.Application.Authentication;

public sealed record ChangePasswordRequest(Guid UserId, string CurrentPassword, string NewPassword);
