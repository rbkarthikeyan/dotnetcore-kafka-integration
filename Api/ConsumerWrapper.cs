namespace Api
{
    using Azure.Messaging.ServiceBus;
    using System;
    using System.Threading;
    public class ConsumerWrapper
    {
        private string _topicName;
        private ServiceBusClient _consumerConfig;
        private ServiceBusProcessor _consumer;
        private static readonly Random rand = new Random();
        public ConsumerWrapper(ServiceBusClient config, string topicName)
        {
            this._topicName = topicName;
            this._consumerConfig = config;
            this._consumer = this._consumerConfig.CreateProcessor(this._topicName);
            this._consumer.StartProcessingAsync();
        }
        public string readMessage(){
            // Note: ServiceBusProcessor uses event-driven model
            // This synchronous approach needs to be refactored to use ProcessMessageAsync event
            throw new NotImplementedException("Use ProcessMessageAsync event handler instead");
        }
    }
}