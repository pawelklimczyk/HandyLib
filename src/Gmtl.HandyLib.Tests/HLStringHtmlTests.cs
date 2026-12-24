// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLStringHtmlTests.cs" project="Gmtl.HandyLib.Tests" date="2015-10-22 20:24">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using Gmtl.HandyLib;
using Xunit;
using System.Collections.Generic;

public class HLStringHtmlTests
{
    [Fact]
    public void FilterHtml_RemovesAllTags_WhenAllowedTagsIsEmpty()
    {
        string input = "<b>Hello</b> <i>World</i>!";
        string result = input.FilterHtml(new List<string>(), new List<string>());
        Assert.Equal("<b>Hello</b> <i>World</i>!", result);
    }

    [Fact]
    public void FilterHtml_OnlyKeepsAllowedTags()
    {
        string input = "<b>Hello</b> <i>World</i>!";
        string result = input.FilterHtml(new List<string> { "b" }, new List<string>());
        Assert.Equal("<b>Hello</b> World!", result);
    }

    [Fact]
    public void FilterHtml_RemovesAttributes_WhenAllowedAttributesIsEmpty()
    {
        string input = "<a href=\"#\" class=\"btn\">Click</a>";
        string result = input.FilterHtml(new List<string> { "a" }, new List<string>());
        Assert.Equal("<a>Click</a>", result);
    }

    [Fact]
    public void FilterHtml_KeepsAllowedAttributes()
    {
        string input = "<a href=\"#\" class=\"btn\">Click</a>";
        string result = input.FilterHtml(new List<string> { "a" }, new List<string> { "href" });
        Assert.Equal("<a href=\"#\">Click</a>", result);
    }

    [Fact]
    public void FilterHtml_IgnoresCaseInTags()
    {
        string input = "<B>Hello</B> <I>World</I>!";
        string result = input.FilterHtml(new List<string> { "b" }, new List<string>());
        Assert.Equal("<b>Hello</b> World!", result);
    }

    [Fact]
    public void FilterHtml_KeepsNestedTags()
    {
        string input = "<div><p><b>Bold</b> and <i>Italic</i></p></div>";
        string result = input.FilterHtml(new List<string> { "p", "b" }, new List<string>());
        Assert.Equal("<p><b>Bold</b> and Italic</p>", result);
    }

    [Fact]
    public void FilterHtml_KeepsNestedTagsWithAttributes()
    {
        string input = "<div class=\"container\"><p id=\"text\"><b style=\"color:red;\">Bold</b></p></div>";
        string result = input.FilterHtml(new List<string> { "p", "b" }, new List<string> { "id", "style" });
        Assert.Equal("<p id=\"text\"><b style=\"color:red;\">Bold</b></p>", result);
    }

    [Fact]
    public void FilterHtml_RemovesDisallowedNestedTags()
    {
        string input = "<div><span>Hello <b>World</b></span></div>";
        string result = input.FilterHtml(new List<string> { "b" }, new List<string>());
        Assert.Equal("Hello <b>World</b>", result);
    }

    [Fact]
    public void FilterHtml_RemovesAttributesFromNestedTags()
    {
        string input = "<div class=\"container\"><p id=\"text\"><b style=\"color:red;\">Bold</b></p></div>";
        string result = input.FilterHtml(new List<string> { "p", "b" }, new List<string>());
        Assert.Equal("<p><b>Bold</b></p>", result);
    }
}