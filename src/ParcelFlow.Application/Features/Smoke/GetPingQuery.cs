using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Smoke;

public sealed record GetPingQuery(string Name) : IQuery<string>;
