using FinalProject.Services;

namespace FinalProject.Tests;

public class PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void SamePassword_GivesDifferentHashes_BecauseOfTheSalt()
    {
        string first = _hasher.Hash("Secret123");
        string second = _hasher.Hash("Secret123");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Verify_AcceptsTheRightPassword_AndRejectsAWrongOne()
    {
        string hash = _hasher.Hash("Secret123");

        Assert.True(_hasher.Verify("Secret123", hash));
        Assert.False(_hasher.Verify("secret123", hash));
        Assert.False(_hasher.Verify("Secret123", "not-a-valid-hash"));
    }
}
