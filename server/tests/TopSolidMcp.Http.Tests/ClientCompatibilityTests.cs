using NUnit.Framework;
using TopSolidMcpServer.Protocol;

namespace TopSolidMcp.Http.Tests
{
    /// <summary>
    /// ChatGPT / Codex desktop: the MCP URL is often written http://127.0.0.1:8080/mcp, and the key
    /// can be sent as "Authorization: Bearer". Without admin rights the server could only bind
    /// http://localhost:PORT/, and HttpListener answers 400 to any request whose Host is 127.0.0.1.
    /// </summary>
    [TestFixture]
    public class ClientCompatibilityTests
    {
        [Test]
        public void ApiKeyHeader_IsUsedFirst()
        {
            Assert.AreEqual("tsmcp_a", McpHttpAuthLogic.PresentedKey("tsmcp_a", "Bearer tsmcp_b"));
        }

        [TestCase("Bearer tsmcp_b", "tsmcp_b")]
        [TestCase("bearer   tsmcp_b ", "tsmcp_b")]
        [TestCase("Basic abc", null)]
        [TestCase("Bearer ", null)]
        [TestCase(null, null)]
        public void BearerToken_IsAcceptedWhenNoApiKeyHeader(string authorization, string expected)
        {
            Assert.AreEqual(expected, McpHttpAuthLogic.PresentedKey(null, authorization));
            Assert.AreEqual(expected, McpHttpAuthLogic.PresentedKey("  ", authorization));
        }

        [Test]
        public void BearerKey_IsCheckedLikeTheHeader()
        {
            string key = McpHttpAuthLogic.GenerateKey();
            Assert.IsTrue(McpHttpAuthLogic.IsAuthorized(key, McpHttpAuthLogic.PresentedKey(null, "Bearer " + key)));
            Assert.IsFalse(McpHttpAuthLogic.IsAuthorized(key, McpHttpAuthLogic.PresentedKey(null, "Bearer tsmcp_wrong")));
            Assert.IsFalse(McpHttpAuthLogic.IsAuthorized(key, McpHttpAuthLogic.PresentedKey(null, null)));
        }

        [Test]
        public void ListenPrefixes_TryAllInterfacesThenBothLoopbackNamesThenLocalhost()
        {
            var sets = McpHttpAuthLogic.ListenPrefixSets(8080);
            Assert.AreEqual(3, sets.Length);
            CollectionAssert.AreEqual(new[] { "http://+:8080/" }, sets[0]);
            CollectionAssert.AreEqual(new[] { "http://localhost:8080/", "http://127.0.0.1:8080/" }, sets[1]);
            CollectionAssert.AreEqual(new[] { "http://localhost:8080/" }, sets[2]);
        }
    }
}
