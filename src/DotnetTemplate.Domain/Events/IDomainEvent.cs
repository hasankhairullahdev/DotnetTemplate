using MediatR;

namespace DotnetTemplate.Domain.Common;

/// <summary>
/// Interface untuk domain events
/// Domain events digunakan untuk komunikasi antar aggregates dalam domain
/// </summary>
public interface IDomainEvent : INotification
{
    /// <summary>
    /// Tanggal dan waktu event terjadi
    /// </summary>
    DateTime OccurredOn { get; }
}

// Made with Bob
