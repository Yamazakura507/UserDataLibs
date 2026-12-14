using IKP.Client.Api.Models;
using IKP.Client.UserData.Models.Requests;
using IKP.Client.Api.Services;

namespace IKP.Client.UserData.Services;

/// <summary>
/// The data of the user of the client.
/// </summary>
public sealed class UserDataApi(AuthApi auth, ApiClient client)
{
    /// <summary>
    /// Reads the profile of the signed-in user.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The profile of the user.</returns>
    public Task<AuthUserSummary> GetProfileAsync(CancellationToken cancellationToken = default) => auth.GetCurrentUserAsync(cancellationToken);

    /// <summary>
    /// Changes the password of the signed-in user.
    /// </summary>
    /// <param name="request">The request of the change.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        await client.PostAsync<ChangePasswordRequest, object>("api/auth/password/change", request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Signs the user out.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task LogoutAsync(CancellationToken cancellationToken = default) => auth.LogoutAsync(cancellationToken);
}
