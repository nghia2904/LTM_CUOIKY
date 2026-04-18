using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Protocol
{
    internal class Message
    {
        public string Type { get; set; }
        public string Payload { get; set; }

        public Message() { }
        public Message(MessageType type, string payload = "")
        {
            Type = type.ToString();
            Payload = payload ?? "";
        }
    }
}
