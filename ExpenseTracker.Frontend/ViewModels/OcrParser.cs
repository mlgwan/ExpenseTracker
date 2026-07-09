namespace ExpenseTracker.Frontend.ViewModels
{
    using System.Globalization;
    using System.Text.Json.Nodes;
    using System.Text.RegularExpressions;

    public static class OcrParser
    {
        // =====================================================
        // Models
        // =====================================================

        public record OcrWord(
            string Text,
            int Left,
            int Top,
            int Right,
            int Bottom,
            float Confidence)
        {
            public int Width => Right - Left;
            public int Height => Bottom - Top;
            public int CenterY => Top + Height / 2;
        }

        public class OcrLine
        {
            public List<OcrWord> Words { get; } = new();

            public int Top => Words.Min(w => w.Top);

            public int CenterY => Words.Sum(w => w.CenterY) / Words.Count;

            public string Text =>
                string.Join(" ", Words.OrderBy(w => w.Left).Select(w => w.Text));
        }

        public record ReceiptItem(string Name, decimal Price);

        public record ReceiptResult(List<ReceiptItem> Items, DateOnly? Date);

        private record PriceLine(OcrLine Line, decimal Price, int Index);

        // =====================================================
        // Public API
        // =====================================================

        public static ReceiptResult Parse(JsonNode root)
        {
            var words = ParseWords(root);
            var lines = BuildLines(words);

            return Extract(lines);
        }

        // =====================================================
        // Step 1: OCR → Words
        // =====================================================

        public static List<OcrWord> ParseWords(JsonNode root)
        {
            var prediction = root["predictions"]?["res"];
            if (prediction is null)
                return [];

            var texts = prediction["rec_texts"]!.AsArray();
            var boxes = prediction["rec_boxes"]!.AsArray();
            var scores = prediction["rec_scores"]!.AsArray();

            var words = new List<OcrWord>();

            for (int i = 0; i < texts.Count; i++)
            {
                var box = boxes[i]!.AsArray();

                words.Add(new OcrWord(
                    texts[i]!.GetValue<string>(),
                    box[0]!.GetValue<int>(),
                    box[1]!.GetValue<int>(),
                    box[2]!.GetValue<int>(),
                    box[3]!.GetValue<int>(),
                    scores[i]!.GetValue<float>()
                ));
            }

            return words;
        }

        // =====================================================
        // Step 2: Words → Lines
        // =====================================================

        public static List<OcrLine> BuildLines(IEnumerable<OcrWord> words, int verticalTolerance = 4)
        {
            var sorted = words
                .OrderBy(w => w.CenterY)
                .ThenBy(w => w.Left)
                .ToList();

            var lines = new List<OcrLine>();

            foreach (var word in sorted)
            {
                var line = lines.FirstOrDefault(l =>
                    Math.Abs(l.CenterY - word.CenterY) <= verticalTolerance);

                if (line is null)
                {
                    line = new OcrLine();
                    lines.Add(line);
                }

                line.Words.Add(word);
            }

            foreach (var line in lines)
                line.Words.Sort((a, b) => a.Left.CompareTo(b.Left));

            return lines.OrderBy(l => l.Top).ToList();
        }

        // =====================================================
        // Step 3: Extract domain model
        // =====================================================

        public static ReceiptResult Extract(List<OcrLine> lines)
        {
            var items = new List<ReceiptItem>();
            DateOnly? date = null;

            foreach (var line in lines)
            {
                // -------------------------
                // Date extraction
                // -------------------------
                if (date is null && TryGetDate(line, out var parsedDate))
                {
                    date = parsedDate;
                    continue;
                }
            }

            // -------------------------
            // Price candidates
            // -------------------------
            var candidates = GetPriceLines(lines);

            // -------------------------
            // SUMME / total logic (core)
            // -------------------------
            var productLines = FilterBySumLogic(candidates, tolerance: 0.05m);

            // -------------------------
            // Map to result
            // -------------------------
            foreach (var p in productLines)
            {
                var name = ExtractName(p.Line);

                if (!string.IsNullOrWhiteSpace(name))
                {
                    items.Add(new ReceiptItem(name, p.Price));
                }
            }

            return new ReceiptResult(items, date);
        }

        // =====================================================
        // Price extraction pipeline
        // =====================================================

        private static List<PriceLine> GetPriceLines(List<OcrLine> lines)
        {
            var result = new List<PriceLine>();

            for (int i = 0; i < lines.Count; i++)
            {
                if (TryGetPrice(lines[i], out var price))
                {
                    result.Add(new PriceLine(lines[i], price, i));
                }
            }

            return result;
        }

        private static List<PriceLine> FilterBySumLogic(
            List<PriceLine> candidates,
            decimal tolerance)
        {
            if (candidates.Count < 2)
                return candidates;

            for (int i = candidates.Count - 2; i >= 0; i--)
            {
                var current = candidates[i];
                var next = candidates[i + 1];

                // Detect SUMME + duplicate total (VISA etc.)
                if (Math.Abs(current.Price - next.Price) > tolerance)
                    continue;

                var expectedTotal = current.Price;

                var calculatedTotal = candidates
                    .Take(i)
                    .Sum(x => x.Price);

                if (Math.Abs(calculatedTotal - expectedTotal) <= tolerance)
                {
                    return candidates.Take(i).ToList();
                }
            }

            return candidates;
        }

        // =====================================================
        // Helpers
        // =====================================================

        private static readonly Regex PriceRegex =
            new(@"\b(\d+[\.,]\s*\d{2})\s*\w*$", RegexOptions.Compiled);

        private static readonly Regex DateRegex =
            new(@"\b(\d{2}\.\d{2}\.\d{4})\b", RegexOptions.Compiled);

        private static bool TryGetPrice(OcrLine line, out decimal price)
        {
            price = 0;

            var match = PriceRegex.Match(line.Text);
            if (!match.Success)
                return false;

            var matchValue =
                match.Groups[1].Value.Replace(',', '.').Replace(" ", "");

            return decimal.TryParse(
                matchValue,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out price);
        }

        private static string ExtractName(OcrLine line)
        {
            return PriceRegex.Replace(line.Text, "").Trim();
        }

        private static bool TryGetDate(OcrLine line, out DateOnly date)
        {
            date = default;

            var match = DateRegex.Match(line.Text);
            if (!match.Success)
                return false;

            return DateOnly.TryParseExact(
                match.Groups[1].Value,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
        }
    }
}
