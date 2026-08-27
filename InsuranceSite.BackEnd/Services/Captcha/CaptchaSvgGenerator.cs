using System.Text;
using System.Security.Cryptography;

namespace InsuranceSite.BackEnd.Services.Captcha
{
    public class CaptchaSvgGenerator
    {
        private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
        private const string Letters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz";
        private const string Digits = "23456789";
        private static readonly string[] Fonts = { "Arial", "Verdana", "Georgia", "Courier New", "Tahoma", "serif", "monospace" };
        public (string Text, string DataUrl) Generate(int length = 5, int width = 150, int height = 40)
        {
            var text = new string(Enumerable.Range(0, length).Select(_ => Pick(Chars)).ToArray());
            if (!text.Any(char.IsLetter))
                text = Pick(Letters) + text[1..];
            if (!text.Any(char.IsDigit))
                text = text[..^1] + Pick(Digits);

            var sb = new StringBuilder();
            sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\" viewBox=\"0 0 {width} {height}\">");
            sb.Append($"<rect width=\"{width}\" height=\"{height}\" fill=\"#f4f4f4\"/>");

            for (var i = 0; i < 4; i++)
            {
                sb.Append(
                    $"<path d=\"M {Rand(0, width):F1} {Rand(0, height):F1} " +
                    $"C {Rand(0, width):F1} {Rand(0, height):F1}, {Rand(0, width):F1} {Rand(0, height):F1}, " +
                    $"{Rand(0, width):F1} {Rand(0, height):F1}\" " +
                    $"stroke=\"{Rgb(80, 190)}\" stroke-width=\"{Rand(1, 1.8):F1}\" fill=\"none\"/>");
            }

            var padding = 8;
            var charWidth = (width - padding * 2) / (double)length;
            for (var i = 0; i < text.Length; i++)
            {
                var fontSize = Next(20, 28);
                var x = padding + i * charWidth + charWidth / 2;
                var y = height / 2 + Rand(-4, 4);
                var angle = Rand(-22, 22);
                sb.Append(
                    $"<text x=\"0\" y=\"0\" font-family=\"{PickFont()}\" font-size=\"{fontSize}\" font-weight=\"bold\" " +
                    $"fill=\"{Rgb(20, 150)}\" text-anchor=\"middle\" dominant-baseline=\"central\" " +
                    $"transform=\"translate({x:F1} {y:F1}) rotate({angle:F1})\">{Escape(text[i])}</text>");
            }

            for (var i = 0; i < 35; i++)
            {
                sb.Append($"<circle cx=\"{Rand(0, width):F1}\" cy=\"{Rand(0, height):F1}\" " +
                          $"r=\"{Rand(0.6, 1.4):F1}\" fill=\"{Rgb(0, 200)}\"/>");
            }

            sb.Append("</svg>");

            var svg = sb.ToString();
            var dataUrl = "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(svg));
            return (text, dataUrl);
        }

        private static char Pick(string set) => set[Next(0, set.Length - 1)];

        private static string PickFont() => Fonts[Next(0, Fonts.Length - 1)];

        private static int Next(int min, int max) => RandomNumberGenerator.GetInt32(min, max + 1);

        private static double Rand(double min, double max) =>
            min + RandomNumberGenerator.GetInt32(0, 1_000_000) / 1_000_000d * (max - min);

        private static string Rgb(int min, int max) =>
            $"rgb({Next(min, max)},{Next(min, max)},{Next(min, max)})";

        private static string Escape(char c) => c switch
        {
            '&' => "&amp;",
            '<' => "&lt;",
            '>' => "&gt;",
            '"' => "&quot;",
            _ => c.ToString()
        };
    }
}


