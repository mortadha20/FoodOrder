namespace FoodOrder.Api.Services;

public sealed class NotFoundException(string message) : Exception(message);

public sealed class ConflictException(string message) : Exception(message);

public sealed class ForbiddenException(string message = "Accès refusé.") : Exception(message);

public sealed class UnauthorizedException(string message = "Authentification requise.") : Exception(message);
