// ============================================================================
// 优雅草豆芽浏览器（Youyacao Sprout Browser）
// 产品来自成都市一颗优雅草科技有限公司
// 优雅草软件大全
// www.youyacao.cn
// 主程序：卓伊凡
// 抖音号：zhuoivan
// 微信号：yikeyouyacao
// QQ号：422108995
// 优雅草科技官网：www.youyacao.com
// 本产品是优雅草科技2026年12月31日年末发出的重磅产品之一
// 世界都进入人工智能AI时代，未来编码能力之上的就是创意能力，产品能力，运营能力，以及为用户体验考虑的能力
// ============================================================================

using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using YouyacaoSproutBrowser.Models;

namespace YouyacaoSproutBrowser.Services;

public static class BookmarkHtml
{
    private static readonly Regex TokenRegex = new(
        @"<H3[^>]*>(?<folder>.*?)</H3>|<A\s+[^>]*HREF\s*=\s*[""'](?<href>[^""']+)[""'][^>]*>(?<title>.*?)</A>|</DL>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    public static void Export(BookmarkItem root, string path)
    {
        var builder = new StringBuilder();
        builder.AppendLine("<!DOCTYPE NETSCAPE-Bookmark-file-1>");
        builder.AppendLine("<META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">");
        builder.AppendLine("<TITLE>优雅草豆芽浏览器收藏夹</TITLE>");
        builder.AppendLine("<H1>优雅草豆芽浏览器收藏夹</H1>");
        WriteFolder(builder, root, 0);
        File.WriteAllText(path, builder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public static BookmarkItem Import(string path)
    {
        var html = File.ReadAllText(path);
        var root = BookmarkStore.CreateRoot();
        var stack = new Stack<BookmarkItem>();
        stack.Push(root);

        foreach (Match match in TokenRegex.Matches(html))
        {
            if (match.Value.StartsWith("</DL", StringComparison.OrdinalIgnoreCase))
            {
                if (stack.Count > 1)
                {
                    stack.Pop();
                }

                continue;
            }

            if (match.Groups["folder"].Success)
            {
                var folder = new BookmarkItem
                {
                    Title = Decode(match.Groups["folder"].Value),
                    Url = null
                };
                stack.Peek().Children.Add(folder);
                stack.Push(folder);
                continue;
            }

            if (match.Groups["href"].Success)
            {
                var url = Decode(match.Groups["href"].Value);
                if (string.IsNullOrWhiteSpace(url) || url.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                stack.Peek().Children.Add(new BookmarkItem
                {
                    Title = Decode(match.Groups["title"].Value),
                    Url = url
                });
            }
        }

        return root;
    }

    private static void WriteFolder(StringBuilder builder, BookmarkItem folder, int indent)
    {
        var pad = new string(' ', indent * 4);
        builder.AppendLine($"{pad}<DL><p>");
        foreach (var child in folder.Children)
        {
            if (child.IsFolder)
            {
                builder.AppendLine($"{pad}    <DT><H3>{Encode(child.Title)}</H3>");
                WriteFolder(builder, child, indent + 1);
            }
            else
            {
                builder.AppendLine($"{pad}    <DT><A HREF=\"{Encode(child.Url ?? string.Empty)}\">{Encode(child.Title)}</A>");
            }
        }

        builder.AppendLine($"{pad}</DL><p>");
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);

    private static string Decode(string value) => WebUtility.HtmlDecode(StripTags(value)).Trim();

    private static string StripTags(string value) => Regex.Replace(value, "<.*?>", string.Empty);
}
