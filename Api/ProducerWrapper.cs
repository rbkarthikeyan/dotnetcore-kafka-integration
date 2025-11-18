namespace Api
{
    using Azure.Messaging.ServiceBus;
using System;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public class ProducerWrapper
    {
        private string _topicName;
        private ServiceBusSender _producer;
        private ServiceBusClient _config;
        private static readonly Random rand = new Random();

        public ProducerWrapper(ServiceBusClient config,string topicName)
        {
            this._topicName = topicName;
            this._config = config;
            this._producer = this._config.CreateSender(this._topicName);
        }
        public async Task writeMessage(string message){
            await this._producer.SendMessageAsync(new ServiceBusMessage()
                        {
                            Body = BinaryData.FromString(message),
                            MessageId = rand.Next(5).ToString()
                        });
            Console.WriteLine($"ServiceBus => Message sent successfully");
            return;
        }
    }
}