using Microsoft.Extensions.DependencyInjection;
using Pong.Application.Boundaries;
using Pong.Application.Interfaces.UseCases;
using Pong.Application.UseCases;
using Pong.Infrastructure.DomainEventHandlers;
using Pong.Infrastructure.Services;
using Pong.Persistence.Services;

namespace Pong.Godot.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddGameServices(
            this IServiceCollection services)
        {
            services.AddSingleton(new System.Random());

            // Application Use Cases
            services.AddTransient<IMovePlayerUseCase, MovePlayerUseCase>();
            services.AddTransient<ICreateGameUseCase, CreateGameUseCase>();
            services.AddTransient<IMoveBallUseCase, MoveBallUseCase>();
            services.AddTransient<IUpdateBallDirectionUseCase, UpdateBallDirectionUseCase>();
            services.AddTransient<IJoinGameUseCase, JoinGameUseCase>();
            services.AddTransient<ILeaveGameUseCase, LeaveGameUseCase>();

            // Application Queries
            services.AddTransient<IGetBallDirectionQuery, GetBallDirectionQuery>();

            // Application Boundaries
            services.AddSingleton<IDomainEventDispatcherService, DomainEventDispatcherService>();

            // Persistence
            services.AddSingleton<IGameService, GameService>();

            // Infrastructure
            services.AddSingleton<PlayerMovedDomainEventHandler>();
            services.AddSingleton<BallMovedDomainEventHandler>();
            services.AddSingleton<BallDirectionUpdatedDomainEventHandler>();
            services.AddSingleton<PlayerScoredDomainEventHandler>();
            services.AddSingleton<PlayerWonDomainEventHandler>();
            services.AddSingleton<PlayerJoinedDomainEventHandler>();
            services.AddSingleton<PlayerLeftDomainEventHandler>();

            // Register handlers through their implemented interfaces.
            services.AddHandlerInterfaces<PlayerMovedDomainEventHandler>();
            services.AddHandlerInterfaces<BallMovedDomainEventHandler>();
            services.AddHandlerInterfaces<BallDirectionUpdatedDomainEventHandler>();
            services.AddHandlerInterfaces<PlayerScoredDomainEventHandler>();
            services.AddHandlerInterfaces<PlayerWonDomainEventHandler>();
            services.AddHandlerInterfaces<PlayerJoinedDomainEventHandler>();
            services.AddHandlerInterfaces<PlayerLeftDomainEventHandler>();

            return services;
        }

        private static IServiceCollection AddHandlerInterfaces<THandler>(
            this IServiceCollection services)
            where THandler : class
        {
            foreach (var interfaceType in typeof(THandler).GetInterfaces())
            {
                services.AddSingleton(
                    interfaceType,
                    provider => provider.GetRequiredService<THandler>());
            }

            return services;
        }
    }
}
