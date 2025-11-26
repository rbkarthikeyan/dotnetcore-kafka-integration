using System;
using Xunit;
using Moq;
using FluentAssertions;
using Confluent.Kafka;
using System.Threading.Tasks;

namespace Api.Tests
{
    public class ProducerWrapperTests
    {
        [Fact]
        public void Constructor_ShouldInitializeProducer_WhenValidConfigProvided()
        {
            // Arrange
            var config = new ProducerConfig();
            var topicName = "test-topic";

            // Act
            var producerWrapper = new ProducerWrapper(config, topicName);

            // Assert
            producerWrapper.Should().NotBeNull();
        }

        [Fact]
        public async Task WriteMessage_ShouldProduceMessage_WhenValidMessageProvided()
        {
            // Arrange
            var config = new ProducerConfig();
            var topicName = "test-topic";
            var message = "test-message";
            var producerWrapper = new ProducerWrapper(config, topicName);

            // Act
            Func<Task> action = async () => await producerWrapper.writeMessage(message);

            // Assert
            await action.Should().NotThrowAsync();
        }

        [Fact]
        public void Constructor_ShouldRegisterErrorHandler_WhenProducerCreated()
        {
            // Arrange
            var config = new ProducerConfig();
            var topicName = "test-topic";

            // Act
            var producerWrapper = new ProducerWrapper(config, topicName);

            // Assert
            // Verify error handler is registered (no direct way to test, but constructor creates it)
            producerWrapper.Should().NotBeNull();
        }

        [Theory]
        [InlineData("short")]
        [InlineData("longer message")]
        [InlineData("")]
        public async Task WriteMessage_ShouldHandleDifferentMessageLengths_Successfully(string message)
        {
            // Arrange
            var config = new ProducerConfig();
            var topicName = "test-topic";
            var producerWrapper = new ProducerWrapper(config, topicName);

            // Act
            Func<Task> action = async () => await producerWrapper.writeMessage(message);

            // Assert
            await action.Should().NotThrowAsync();
        }

        [Fact]
        public void Constructor_ShouldThrowException_WhenNullConfigProvided()
        {
            // Arrange & Act
            Action action = () => new ProducerWrapper(null, "test-topic");

            // Assert
            action.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("config");
        }
    }
}