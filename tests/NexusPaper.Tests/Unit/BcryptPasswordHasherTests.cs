using Microsoft.VisualStudio.TestTools.UnitTesting;
using NexusPaper.Infrastructure.Security;

namespace NexusPaper.Tests.Unit;

[TestClass]
public sealed class BcryptPasswordHasherTests
{
    [TestMethod]
    public void HashValidaSenhaERejeitaOutra()
    {
        var hasher = new BcryptPasswordHasher();
        const string senha = "Nexus@Teste2026!";
        string hash = hasher.GerarHash(senha);
        Assert.AreNotEqual(senha, hash);
        Assert.IsTrue(hasher.Verificar(senha, hash));
        Assert.IsFalse(hasher.Verificar("SenhaErrada2026!", hash));
    }

    [TestMethod]
    public void VerificaHashDaMassaDeDemonstracao()
    {
        var hasher = new BcryptPasswordHasher();
        // Hash publico de demonstracao, nao uma credencial real.
        Assert.IsTrue(hasher.Verificar("Nexus@Demo2026!", "$2b$12$PB.qxW2oLWW8xl.KmSw.1upFiP2Fdl7gcRFpxdATCSYVbsY7sZgtG"));
    }

    [TestMethod]
    public void RejeitaSenhaAcimaDe72Bytes()
    {
        var hasher = new BcryptPasswordHasher();
        Assert.ThrowsExactly<ArgumentException>(() => hasher.GerarHash(new string('a', 73)));
    }
}
