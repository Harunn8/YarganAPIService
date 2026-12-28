using EventBusBrokers.Services.Base;
using EventBusBrokers.Settings;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Protocol;

namespace EventBusBrokers.Services
{
    public class MqttConnection : IMqttConnection
    {
        private readonly MqttSettings _settings;
        private readonly IMqttClient _client;
        private readonly MqttClientOptions _options;
        private readonly SemaphoreSlim _connectLock = new SemaphoreSlim(1, 1);

        public MqttConnection(IOptions<MqttSettings> settings, IMqttClient client)
        {
            _settings = settings.Value;

            _client = client;

            _options = new MqttClientOptionsBuilder()
                .WithTcpServer(_settings.Host, _settings.Port)
                .WithCleanSession()
                .Build();

            ConnectAsync();
        }

        public async void ConnectAsync()
        {
            // async void olduğu için burada yakalanmayan hata bütün servisi kapatır.
            try
            {
                await EnsureConnectedAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MQTT connection could not establish. Details : {ex.Message}");
            }
        }

        private async Task EnsureConnectedAsync()
        {
            await _connectLock.WaitAsync();

            try
            {
                if (!_client.IsConnected) await _client.ConnectAsync(_options);
            }
            finally
            {
                _connectLock.Release();
            }
        }

        public void DisconnectAsync()
        {
            if (_client.IsConnected) return;

            _client.DisconnectAsync();

            Dispose();
        }

        public void Dispose()
        {
            _client.DisconnectAsync();

            _client.Dispose();
        }

        public async void PublishMessageAsync(string topic, string payload, MqttQualityOfServiceLevel qosLevel = MqttQualityOfServiceLevel.ExactlyOnce)
        {
            var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .WithQualityOfServiceLevel(qosLevel)
            .Build();

            // Broker yeniden başladıysa göndermeden önce tekrar bağlanır.
            try
            {
                await EnsureConnectedAsync();

                await _client.PublishAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MQTT message could not send. Topic : {topic}. Details : {ex.Message}");
            }
        }
    }
}