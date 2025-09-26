## Bibliothèque Médiateur (style MediatR)

Cette bibliothèque fournit un médiateur léger pour gérer commandes, requêtes (queries) et notifications (événements), ainsi que leurs handlers, à la manière de MediatR.

### Installation

1) Référencez le projet `Mediator` dans votre solution.
2) Ajoutez l’enregistrement DI :

```csharp
using Mediator.DependencyInjection;

builder.Services.AddSimpleMediator(typeof(Program).Assembly);
```

### Concepts

- `IRequest` / `IRequest<TResponse>`: marqueurs pour commandes/queries
- `INotification`: marqueur pour événements
- `IRequestHandler<TRequest>` / `IRequestHandler<TRequest,TResponse>`: handlers de commandes/queries
- `INotificationHandler<TNotification>`: handlers d’événements
- `IMediator`: envoi et publication

### Exemple

```csharp
// Commande sans retour
public sealed record CreateUser(string Email) : Mediator.Abstractions.IRequest;

public sealed class CreateUserHandler : Mediator.Abstractions.IRequestHandler<CreateUser>
{
    public Task Handle(CreateUser request, CancellationToken ct)
    {
        // créer l’utilisateur...
        return Task.CompletedTask;
    }
}

// Query avec retour
public sealed record GetUser(string Email) : Mediator.Abstractions.IRequest<UserDto>;

public sealed class GetUserHandler : Mediator.Abstractions.IRequestHandler<GetUser, UserDto>
{
    public Task<UserDto> Handle(GetUser request, CancellationToken ct)
    {
        return Task.FromResult(new UserDto(request.Email));
    }
}

// Notification (événement)
public sealed record UserCreated(string Email) : Mediator.Abstractions.INotification;

public sealed class SendWelcomeEmail : Mediator.Abstractions.INotificationHandler<UserCreated>
{
    public Task Handle(UserCreated notification, CancellationToken ct)
    {
        // envoyer l’email de bienvenue...
        return Task.CompletedTask;
    }
}

// Utilisation
public class UsersController(IMediator mediator)
{
    public async Task<IActionResult> Post(CreateUser dto, CancellationToken ct)
    {
        await mediator.Send(dto, ct);
        await mediator.Publish(new UserCreated(dto.Email), ct);
        return Results.Ok();
    }
}
```

### DI et découverte des handlers

`AddSimpleMediator(params Assembly[])` scanne les assemblies fournis et enregistre toutes les implémentations de `IRequestHandler<...>` et `INotificationHandler<...>`.

### Notes

- Implémentation basée sur la réflexion pour minimiser le code générique.
- Compatible .NET 8.

