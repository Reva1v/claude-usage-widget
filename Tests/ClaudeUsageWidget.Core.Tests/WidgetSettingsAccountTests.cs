namespace ClaudeUsageWidget.Core.Tests;

public class WidgetSettingsAccountTests
{
    private static readonly WidgetSettingsData Two = new()
    {
        Accounts =
        [
            new AccountProfile("a", "Personal", "org-a", null, 0),
            new AccountProfile("b", "Work", "org-b", null, 1),
        ],
    };

    [Fact]
    public void AccountFindsById()
    {
        Assert.Equal("Work", Two.Account("b")?.DisplayName);
        Assert.Null(Two.Account("missing"));
    }

    [Fact]
    public void AccountWithOrganizationFindsAnotherAccountOnly()
    {
        Assert.Equal("Work", Two.AccountWithOrganization("org-b", exceptId: "a")?.DisplayName);
        Assert.Null(Two.AccountWithOrganization("org-b", exceptId: "b"));
        Assert.Null(Two.AccountWithOrganization("org-c", exceptId: "a"));
    }

    [Fact]
    public void DuplicateAccountNamesTheOtherAccount()
    {
        var error = UsageError.DuplicateAccount("Work");

        Assert.Equal(UsageErrorKind.Unauthorized, error.Kind);
        Assert.Contains("\"Work\"", error.Description);
        Assert.Contains("expired", UsageError.Unauthorized.Description);
    }

    [Fact]
    public void WithAccountRewritesOnlyThatAccount()
    {
        var updated = Two.WithAccount("a", a => a with { DisplayName = "Renamed" });

        Assert.Equal("Renamed", updated.Account("a")?.DisplayName);
        Assert.Equal(Two.Account("b"), updated.Account("b"));
        Assert.Equal(2, updated.Accounts.Count);
    }

    [Fact]
    public void WithAccountForUnknownIdChangesNothing()
    {
        var updated = Two.WithAccount("missing", a => a with { DisplayName = "Ghost" });

        Assert.Equal(Two.Accounts, updated.Accounts);
    }

    private static readonly WidgetSettingsData Three = new()
    {
        Accounts =
        [
            new AccountProfile("a", "A", null, null, 0),
            new AccountProfile("b", "B", null, null, 1),
            new AccountProfile("c", "C", null, null, 2),
        ],
    };

    private static string Ids(WidgetSettingsData d) => string.Concat(d.Accounts.Select(a => a.Id));

    [Theory]
    [InlineData("b", -1, "bac")]
    [InlineData("b", 1, "acb")]
    [InlineData("a", 1, "bac")]
    [InlineData("c", -1, "acb")]
    [InlineData("a", -1, "abc")]
    [InlineData("c", 1, "abc")]
    [InlineData("missing", 1, "abc")]
    public void WithAccountMovedReordersWithinBounds(string id, int delta, string expected)
    {
        Assert.Equal(expected, Ids(Three.WithAccountMoved(id, delta)));
    }

    [Fact]
    public void WithAccountMovedAtEdgeReturnsSameInstance()
    {
        Assert.Same(Three, Three.WithAccountMoved("a", -1));
        Assert.Same(Three, Three.WithAccountMoved("c", 1));
    }
}
