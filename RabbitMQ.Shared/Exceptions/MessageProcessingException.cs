using System;

namespace RabbitMQ.Shared.Exceptions;

class MessageProcessingException(string message) : Exception(message)
{
}
