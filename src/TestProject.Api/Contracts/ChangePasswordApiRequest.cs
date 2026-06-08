namespace TestProject.Api.Contracts;

public sealed record ChangePasswordApiRequest(string CurrentPassword, string NewPassword);
