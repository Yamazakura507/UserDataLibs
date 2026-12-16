using IKP.Client.Api.Models;
using IKP.Client.Api.Models.Requests;
using IKP.Client.Api.Models.Responses;
using IKP.Client.UserData.Models.Requests;
using IKP.Client.Api.Services;

namespace IKP.Client.UserData.Services;

/// <summary>
/// The data of the user of the client.
/// </summary>
public sealed class UserDataApi(AuthApi auth, ApiClient client)
{
    /// <summary>
    /// Authenticates the supplied credentials without persisting the returned tokens.
    /// The caller decides when to validate product access and store the session.
    /// </summary>
    /// <param name="userNameOrEmail">The user's sign-in name or e-mail.</param>
    /// <param name="password">The password.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The issued tokens and the public user profile.</returns>
    public Task<AuthTokenResponse> AuthenticateAsync(
        string userNameOrEmail,
        string password,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userNameOrEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        return auth.AuthenticateAsync(new AuthLoginRequest
        {
            UserNameOrEmail = userNameOrEmail.Trim(),
            Password = password
        }, cancellationToken);
    }

    /// <summary>
    /// Reads the profile of the signed-in user.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The profile of the user.</returns>
    public Task<AuthUserSummary> GetProfileAsync(CancellationToken cancellationToken = default) => auth.GetCurrentUserAsync(cancellationToken);

    /// <summary>
    /// Changes the password of the signed-in user without requiring a request object.
    /// </summary>
    /// <param name="currentPassword">The current password.</param>
    /// <param name="newPassword">The new password.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task ChangePasswordAsync(string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currentPassword);
        ArgumentException.ThrowIfNullOrWhiteSpace(newPassword);

        return ChangePasswordAsync(new ChangePasswordRequest
        {
            CurrentPassword = currentPassword,
            NewPassword = newPassword
        }, cancellationToken);
    }

    /// <summary>
    /// Changes the password of the signed-in user using a structured request.
    /// </summary>
    /// <param name="request">The request of the change.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        await client.PostAsync<ChangePasswordRequest, object>("api/auth/password/change", request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Signs the user out.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task LogoutAsync(CancellationToken cancellationToken = default) => auth.LogoutAsync(cancellationToken);
}
