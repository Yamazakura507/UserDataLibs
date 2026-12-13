namespace IKP.Client.UserData.Models.Requests;

/// <summary>
/// A request of the change of the password of the user.
/// </summary>
public sealed class ChangePasswordRequest
{
    /// <summary>
    /// Gets or sets the current password.
    /// </summary>
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the new password.
    /// </summary>
    public string NewPassword { get; set; } = string.Empty;
}
