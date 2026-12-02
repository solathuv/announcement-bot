using AnnouncementBot.Application.Common;
using Xunit;

namespace AnnouncementBot.Tests.Validation;

public class HtmlTextTests
{
    [Fact]
    public void Escape_NullOrEmpty_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, HtmlText.Escape(null));
        Assert.Equal(string.Empty, HtmlText.Escape(string.Empty));
    }

    [Fact]
    public void Escape_PlainText_IsUnchanged()
    {
        Assert.Equal("Привет, мир! 🚀", HtmlText.Escape("Привет, мир! 🚀"));
    }

    [Fact]
    public void Escape_HtmlTags_AreEscaped()
    {
        Assert.Equal("&lt;b&gt;text&lt;/b&gt;", HtmlText.Escape("<b>text</b>"));
    }

    [Fact]
    public void Escape_AmpersandIsEscapedFirst()
    {
        Assert.Equal("&amp;lt;", HtmlText.Escape("&lt;"));
    }
}
