namespace CarAggregator.Api.DTOs;

public record HealthResponse(string Status, string Service, DatabaseHealth Database);

public record DatabaseHealth(string Status, int? VehicleCount, string? Detail);
