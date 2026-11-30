using GameDetect.State;

namespace GameDetect.Mqtt;

public interface IMqttPublisher : IAsyncDisposable
{
    Task ConnectAsync();
    Task PublishGameModeAsync(bool isGaming);
    Task PublishGameFocusAsync(bool isFocused);
    Task PublishActiveGameAsync(GameState state);
    Task PublishAvailabilityAsync(string status);
}

