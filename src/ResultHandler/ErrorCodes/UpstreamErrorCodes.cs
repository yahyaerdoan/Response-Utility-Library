using ResultHandler.Core.Enums;

namespace ResultHandler.ErrorCodes;

/// <summary>Codes for a failed call to a service the API depends on, such as a payment, domain or email provider.</summary>
/// <example>
/// <code>
/// return Result.BadGateway(PaymentMessages.CouldNotStart).WithCode(UpstreamErrorCodes.Failed);
/// </code>
/// </example>
public static class UpstreamErrorCodes
{
    /// <summary>A service this one depends on failed (502).</summary>
    [ErrorCode(ResultStatus.BadGateway, "A service the API depends on failed; try again later.", General = true)]
    public const string Failed = "Upstream.Failed";

    /// <summary>A service this one depends on did not answer in time (504).</summary>
    [ErrorCode(ResultStatus.GatewayTimeout, "A service the API depends on didn't answer in time; try again later.", General = true)]
    public const string Timeout = "Upstream.Timeout";
}
