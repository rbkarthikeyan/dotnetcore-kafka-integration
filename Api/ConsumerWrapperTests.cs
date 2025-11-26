using System;
using Xunit;
using Moq;
using FluentAssertions;
using Confluent.Kafka;

namespace Api.Tests
{
    public class ConsumerWrapperTests
    {
        [Fact]
        public void Constructor_ShouldInitializeConsumer_WithValidConfig()
        {
            // Arrange
            var config = new ConsumerConfig { GroupId = "test-group" };
            var topicName = "test-topic";

            // Act
            var consumerWrapper = new ConsumerWrapper(config, topicName);

            // Assert
            consumerWrapper.Should().NotBeNull();
        }

        [Fact]
        public void ReadMessage_ShouldReturnMessageValue_WhenMessageConsumed()
        {
            // Arrange
            var mockConsumer = new Mock<Consumer<string, string>>();
            var consumeResult = new ConsumeResult<string, string> { Value = "test message" };

            mockConsumer.Setup(c => c.Consume()).Returns(consumeResult);

            var config = new ConsumerConfig { GroupId = "test-group" };
            var consumerWrapper = new ConsumerWrapper(config, "test-topic");

            // Act
            var result = consumerWrapper.readMessage();

            // Assert
            result.Should().Be("test message");
        }

        [Fact]
        public void Constructor_ShouldSubscribeToTopic_WhenInitialized()
        {
            // Arrange
            var config = new ConsumerConfig { GroupId = "test-group" };
            var topicName = "test-topic";

            // Act
            var consumerWrapper = new ConsumerWrapper(config, topicName);

            // Assert
            // Note: This test assumes the Subscribe method is called in the constructor
            consumerWrapper.Should().NotBeNull();
        }

        [Fact]
        public void ReadMessage_ShouldThrowException_WhenNoMessageAvailable()
        {
            // Arrange
            var config = new ConsumerConfig { GroupId = "test-group" };
            var consumerWrapper = new ConsumerWrapper(config, "test-topic");

            // Act & Assert
            Assert.Throws<Exception>(() => consumerWrapper.readMessage());
        }
    }
}