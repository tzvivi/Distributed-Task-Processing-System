using Shared;
using Xunit;

namespace Tests
{
    public class ProtocolTests
    {
        [Fact]
        public void SerializeDeserialize_ShouldReturnSameObject()
        {
            var obj = new { Name = "Test", Value = 123 };
            var json = Protocol.Serialize(obj);
            var result = Protocol.Deserialize<dynamic>(json);
            Assert.Equal("Test", result.Name.ToString());
            Assert.Equal(123, (int)result.Value);
        }
    }
}