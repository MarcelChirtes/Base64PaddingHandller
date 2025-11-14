using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Base64Tools;

namespace Benchmark
{
    public class Base64BenchmarkSuite
    {
        private const string Base64Full =
            "TWFuIGlzIGRpc3Rpbmd1aXNoZWQsIG5vdCBvbmx5IGJ5IGhpcyByZWFzb24u==";

        private const string Base64Trimmed =
            "TWFuIGlzIGRpc3Rpbmd1aXNoZWQsIG5vdCBvbmx5IGJ5IGhpcyByZWFzb24u";

        [Benchmark]
        public string Trim_Original() => Base64Handler.TrimPadding(Base64Full);

        [Benchmark]
        public string Trim_Span() => Base64HandlerSpan.TrimPadding(Base64Full);

        [Benchmark]
        public bool Validate_Regex() => Base64RegexValidator.IsStrictBase64(Base64Trimmed);

        [Benchmark]
        public bool Validate_Span() => Base64HandlerSpan.IsValidBase64Alphabet(Base64Trimmed.AsSpan());
    }
}
