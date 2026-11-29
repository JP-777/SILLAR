namespace Sillar.Modules.Sales.Dtos;

/// <summary>El mismo intento y contenido se conservan cuando se desconoce la respuesta.</summary>
public sealed record InformarPago(Guid RequestId, string? Reference);
public sealed record AvisoDePago(string? Reference, DateTimeOffset ReportedAt, bool WasLate, string ReportedBy);
public sealed record ResultadoDeAviso(bool Success, int StatusCode = 200, string? Error = null, bool Replayed = false);
