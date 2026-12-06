using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Ahasend.Core.Hooks;
using Ahasend.Core.Models;

namespace Ahasend.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }

    public TimeSpan? Timeout { get; init; }

    public int? MaxRetries { get; init; }
}
