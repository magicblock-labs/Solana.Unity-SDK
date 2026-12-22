using System;
using NUnit.Framework;
using Solana.Unity.SDK.Tests.EditMode.Mocks;

// ReSharper disable once CheckNamespace
namespace Solana.Unity.SDK.Tests.EditMode.Lifecycle
{
    [Category("Lifecycle")]
    public class SolanaMobileWalletAdapterOptionsTests
    {
        private static SolanaMobileWalletAdapterOptions Options(string iconUri) =>
            new SolanaMobileWalletAdapterOptions
            {
                identityUri = "https://mygame.example/",
                iconUri = iconUri
            };

        [Test]
        public void GetRelativeIconUri_KeepsRelativePath()
        {
            var icon = Options("/favicon.ico").GetRelativeIconUri();

            Assert.IsFalse(icon.IsAbsoluteUri);
            Assert.AreEqual("/favicon.ico", icon.OriginalString);
        }

        [Test]
        public void GetRelativeIconUri_KeepsPathWithoutLeadingSlash()
        {
            var icon = Options("images/icon.png").GetRelativeIconUri();

            Assert.IsFalse(icon.IsAbsoluteUri);
            Assert.AreEqual("images/icon.png", icon.OriginalString);
        }

        [Test]
        public void GetRelativeIconUri_TurnsSameHostUrlIntoPath()
        {
            var icon = Options("https://mygame.example/images/icon.png?v=2").GetRelativeIconUri();

            Assert.IsFalse(icon.IsAbsoluteUri);
            Assert.AreEqual("/images/icon.png?v=2", icon.OriginalString);
        }

        [Test]
        public void GetRelativeIconUri_IgnoresHostCase()
        {
            var icon = Options("https://MyGame.Example/icon.png").GetRelativeIconUri();

            Assert.AreEqual("/icon.png", icon.OriginalString);
        }

        [Test]
        public void GetRelativeIconUri_ThrowsForUrlOnAnotherHost()
        {
            var ex = Assert.Throws<ArgumentException>(() =>
                Options("https://cdn.example/icon.png").GetRelativeIconUri());

            Assert.AreEqual("iconUri", ex.ParamName);
            StringAssert.Contains("https://cdn.example/icon.png", ex.Message);
        }

        [Test]
        public void GetRelativeIconUri_ThrowsForSameHostOnAnotherScheme()
        {
            Assert.Throws<ArgumentException>(() =>
                Options("http://mygame.example/icon.png").GetRelativeIconUri());
        }

        [TestCase("https://mygame.example//cdn.example/icon.png")]
        [TestCase("//cdn.example/icon.png")]
        [TestCase("\\\\cdn.example/icon.png")]
        [TestCase("/\\cdn.example/icon.png")]
        public void GetRelativeIconUri_ThrowsForNetworkPathReference(string iconUri)
        {
            // Resolved against identityUri, "//host/path" points at another host.
            Assert.Throws<ArgumentException>(() => Options(iconUri).GetRelativeIconUri());
        }

        [Test]
        public void GetRelativeIconUri_ReturnsNullWhenEmpty()
        {
            Assert.IsNull(Options("").GetRelativeIconUri());
            Assert.IsNull(Options(null).GetRelativeIconUri());
        }

        [Test]
        public void GetRelativeIconUri_ResultPassesMwaClientValidation()
        {
            var client = new MobileWalletAdapterClient(new MockMessageSender());
            var options = Options("https://mygame.example/icon.png");

            Assert.DoesNotThrow(() => client.Authorize(
                new Uri(options.identityUri), options.GetRelativeIconUri(), "TestApp", "mainnet-beta"));
        }
    }
}
