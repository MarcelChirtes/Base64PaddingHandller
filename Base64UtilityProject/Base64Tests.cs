using Xunit;
using Base64Tools;

namespace Base64Tests
{
    public class Base64HandlerTests
    {
        public static TheoryData<string, string, string> Base64Cases => new()
        {
            { "TQ==", "TQ", "TQ==" },
            { "TWE=", "TWE", "TWE=" },
            { "TQ", "TQ", "TQ==" },
            { "TWE", "TWE", "TWE=" },
            { "TQ=", "TQ", "TQ==" },
            { "TWE==", "TWE", "TWE=" }
        };

        [Theory]
        [MemberData(nameof(Base64Cases))]
        public void TrimAndRefill(string input, string expectedTrim, string expectedRefill)
        {
            var trimmed = Base64Handler.TrimPadding(input);
            var refilled = Base64Handler.TryRefill(trimmed);

            Assert.Equal(expectedTrim, trimmed);
            Assert.Equal(expectedRefill, refilled);
        }

        [Fact]
        public void NonBase64_DoesNotModify()
        {
            string input = "hello==";

            Assert.Equal(input, Base64Handler.TrimPadding(input));
            Assert.Equal(input, Base64Handler.TryRefill(input));
        }

        [Fact]
        public void NonBase64_Input_Is_Not_Modified_And_Fails_Validation()
        {
            // Arrange
            string input = "ThisIsNotBase64==";

            // Act
            string trimmed = Base64Handler.TrimPadding(input);
            string refilled = Base64Handler.TryRefill(trimmed);

            bool spanValid = Base64HandlerSpan.IsValidBase64Alphabet(input.AsSpan());
            bool strictValid = Base64RegexValidator.IsStrictBase64(input);

            // Assert
            Assert.Equal(input, trimmed);   // No trimming allowed
            Assert.Equal(input, refilled);  // No refill allowed

            Assert.False(spanValid);        // Span validator rejects bad characters
            Assert.False(strictValid);      // Regex strict validator rejects bad format
        }
    }

    public class RegexValidatorTests
    {
        [Theory]
        [InlineData("TQ==", true)]
        [InlineData("TWE=", true)]
        [InlineData("TWE", false)]
        [InlineData("TQ=", false)]
        [InlineData("hello", false)]
        public void StrictRegexValidation(string input, bool expected)
        {
            Assert.Equal(expected, Base64RegexValidator.IsStrictBase64(input));
        }
    }

    public class SpanHandlerTests
    {
        [Theory]
        [InlineData("TQ==", true)]
        [InlineData("TWE=", true)]
        [InlineData("TWE", true)]
        [InlineData("TQ=", true)]
        [InlineData("hi==", false)]
        public void SpanValidation(string input, bool expected)
        {
            Assert.Equal(expected, Base64HandlerSpan.IsValidBase64Alphabet(input.AsSpan()));
        }

        [Theory]
        [InlineData("TQ==", "TQ", "TQ==")]
        [InlineData("TWE=", "TWE", "TWE=")]
        [InlineData("TQ", "TQ", "TQ==")]
        [InlineData("TWE", "TWE", "TWE=")]
        [InlineData("TQ=", "TQ", "TQ==")]
        public void SpanTrimRefill(string input, string expectedTrim, string expectedRefill)
        {
            var trimmed = Base64HandlerSpan.TrimPadding(input);
            var refilled = Base64HandlerSpan.TryRefill(trimmed);

            Assert.Equal(expectedTrim, trimmed);
            Assert.Equal(expectedRefill, refilled);
        }
    }
}
