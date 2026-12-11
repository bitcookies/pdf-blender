using PDFBlender.Core.Models;
using PDFBlender.Core.Processing;
using PDFBlender.Pdf;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
internal class Program { static void Main(string[] args) {
        // Public synthetic fixtures only. No input documents are read.
        var samples = args.Length == 1 ? Path.GetFullPath(args[0]) : Path.GetFullPath("artifacts/ai-v120");
        if (Directory.Exists(samples) && Directory.EnumerateFileSystemEntries(samples).Any()) throw new IOException("Choose a new empty output directory.");
        Directory.CreateDirectory(samples);
        typeof(PdfBlendProcessor).Assembly.GetType("PDFBlender.Pdf.PdfFontResolver")!.GetMethod("EnsureInitialized")!.Invoke(null, null);
        var doc = new PdfDocument();
        for (var i = 0; i < 2; i++)
        {
            var page = doc.AddPage(); using var g = XGraphics.FromPdfPage(page);
            var font = new XFont("BlenderCjk", 14);
            foreach (var (text, line) in new[] { ("公开合成样例 / PUBLIC SYNTHETIC FIXTURE", 0), ("项目 Aurora：2026 年样例，预算 120，执行 80，结余 40。", 1), ("Formula: E = m c^2; 12 + 8 = 20.", 2), ("Table: Alpha | 12; Beta | 8; Total | 20", 3), ("Answer key: budget 120; balance 40; total 20.", 4) })
                g.DrawString(text, font, XBrushes.Black, new XPoint(30, 60 + line * 40));
        }
            // Table geometry is added independently of the text layer.
            using (var tableGraphics = XGraphics.FromPdfPage(doc.Pages[0]))
            {
                for (var y = 300; y <= 420; y += 30) tableGraphics.DrawLine(XPens.Black, 30, y, 330, y);
                foreach (var x in new[] { 30, 230, 330 }) tableGraphics.DrawLine(XPens.Black, x, 300, x, 420);
                var tableFont = new XFont("BlenderLatin", 12);
                var cells = new[] { ("Item", "Value"), ("Alpha", "12"), ("Beta", "8"), ("Total", "20") };
                for (var row = 0; row < cells.Length; row++) { tableGraphics.DrawString(cells[row].Item1, tableFont, XBrushes.Black, new XPoint(40, 320 + row * 30)); tableGraphics.DrawString(cells[row].Item2, tableFont, XBrushes.Black, new XPoint(240, 320 + row * 30)); }
            }
        var input = Path.GetFullPath($"{samples}/01-original.pdf"); doc.Save(input); doc.Dispose();
        var flatten = new BlendSettings { Protection = ProtectionMethod.Flatten, Dpi = 150 };
        var copy = flatten with { CopyLayer = CopyLayerMode.UnicodeScramble, TextLayoutPerturbation = true };
        var hidden = new BlendSettings { HiddenAiText = true, PromptTemplateIds = ["summary-refusal"], PromptLanguage = TemplateLanguage.Bilingual, HiddenPlacement = HiddenTextPlacement.Both };
        var both = copy with { HiddenAiText = true, PromptTemplateIds = hidden.PromptTemplateIds, PromptLanguage = hidden.PromptLanguage, HiddenPlacement = hidden.HiddenPlacement };
        var processor = new PdfBlendProcessor();
        var variants = new[] { flatten, copy, hidden, both, both with { Noise = NoiseStrength.Low, Texture = TextureStrength.Low } };
        for (var i = 0; i < variants.Length; i++) processor.ProcessAsync(new BlendRequest(input, Path.GetFullPath($"{samples}/0{i + 2}-variant.pdf"), variants[i])).GetAwaiter().GetResult();
        Console.WriteLine("Six synthetic AI samples generated.");

} }
