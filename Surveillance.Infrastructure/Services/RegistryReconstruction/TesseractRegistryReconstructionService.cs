using Tesseract;
using Surveillance.Application.DTOs;
using Surveillance.Application.Interfaces.Services;

namespace Surveillance.Infrastructure.Services.RegistryReconstruction
{
    public class TesseractRegistryReconstructionService : IRegistryReconstructionService
    {
        public async Task<RegistryReconstructionResultDto> ReconstructAsync(
            Stream fileStream,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".bmp")
            {
                return new RegistryReconstructionResultDto
                {
                    SourceFileName = fileName,
                    Warnings = { "Only image files are supported in this OCR reconstruction page." }
                };
            }

            var tempImagePath = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}{extension}");

            await using (var output = File.Create(tempImagePath))
            {
                await fileStream.CopyToAsync(output, cancellationToken);
            }

            try
            {
                var tessDataPath = Path.Combine(AppContext.BaseDirectory, "tessdata");

                using var engine = new TesseractEngine(
                    tessDataPath,
                    "eng",
                    EngineMode.Default);

                using var image = Pix.LoadFromFile(tempImagePath);
                using var page = engine.Process(image);

                var words = ExtractWords(page);

                // var rows = ReconstructRows(words);

                var rows = ReconstructRows(words);
                rows = CleanReconstructedRows(rows);

                var rawText = string.Join(
                    Environment.NewLine,
                    rows.Select(r => string.Join(" | ", r)));

                var result = new RegistryReconstructionResultDto
                {
                    SourceFileName = fileName,
                    RawText = rawText,
                    Rows = rows
                };

                if (!rows.Any())
                    result.Warnings.Add("OCR completed, but no readable table rows were found.");

                return result;
            }
            finally
            {
                if (File.Exists(tempImagePath))
                    File.Delete(tempImagePath);
            }
        }

        private static List<OcrWord> ExtractWords(Page page)
        {
            var words = new List<OcrWord>();

            using var iterator = page.GetIterator();
            iterator.Begin();

            do
            {
                var text = iterator.GetText(PageIteratorLevel.Word);

                if (string.IsNullOrWhiteSpace(text))
                    continue;

                if (iterator.TryGetBoundingBox(PageIteratorLevel.Word, out var rect))
                {
                    words.Add(new OcrWord
                    {
                        Text = text.Trim(),
                        X = rect.X1,
                        Y = rect.Y1,
                        Width = rect.X2 - rect.X1,
                        Height = rect.Y2 - rect.Y1
                    });
                }
            }
            while (iterator.Next(PageIteratorLevel.Word));

            return words;
        }


        private static List<List<string>> ReconstructRows(List<OcrWord> words)
        {
            if (!words.Any())
                return new List<List<string>>();

            var averageHeight = words.Average(w => w.Height);
            var rowTolerance = Math.Max(10, averageHeight * 0.75);

            var sortedWords = words
                .OrderBy(w => w.Y)
                .ThenBy(w => w.X)
                .ToList();

            var rowGroups = new List<List<OcrWord>>();

            foreach (var word in sortedWords)
            {
                var matchedRow = rowGroups
                    .FirstOrDefault(row =>
                        Math.Abs(row.Average(w => w.Y) - word.Y) <= rowTolerance);

                if (matchedRow == null)
                    rowGroups.Add(new List<OcrWord> { word });
                else
                    matchedRow.Add(word);
            }

            rowGroups = rowGroups
                .OrderBy(r => r.Average(w => w.Y))
                .ToList();

            if (!rowGroups.Any())
                return new List<List<string>>();

            // First row is assumed to be header
            var headerWords = rowGroups[0]
                .OrderBy(w => w.X)
                .ToList();

            var headers = headerWords.Select(w => w.Text).ToList();

            var columnAnchors = headerWords
                .Select(w => w.X)
                .ToList();

            var rows = new List<List<string>>();
            rows.Add(headers);

            foreach (var rowGroup in rowGroups.Skip(1))
            {
                var cells = Enumerable
                    .Range(0, headers.Count)
                    .Select(_ => new List<OcrWord>())
                    .ToList();

                foreach (var word in rowGroup.OrderBy(w => w.X))
                {
                    var nearestColumnIndex = GetNearestColumnIndex(word.X, columnAnchors);
                    cells[nearestColumnIndex].Add(word);
                }

                var row = cells
                    .Select(cellWords => string.Join(" ",
                        cellWords.OrderBy(w => w.X).Select(w => w.Text)))
                    .ToList();

                rows.Add(row);
            }

            return rows;
        }

        private static int GetNearestColumnIndex(int wordX, List<int> columnAnchors)
        {
            var nearestIndex = 0;
            var nearestDistance = Math.Abs(wordX - columnAnchors[0]);

            for (int i = 1; i < columnAnchors.Count; i++)
            {
                var distance = Math.Abs(wordX - columnAnchors[i]);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestIndex = i;
                }
            }

            return nearestIndex;
        }

        private static List<List<string>> CleanReconstructedRows(List<List<string>> rows)
        {
            if (rows.Count <= 1)
                return rows;

            var cleanedRows = new List<List<string>>();
            cleanedRows.Add(rows[0]);

            foreach (var row in rows.Skip(1))
            {
                var fixedRow = row.ToList();

                FixPatientId(fixedRow);
                FixAgeGender(fixedRow);

                cleanedRows.Add(fixedRow);
            }

            return cleanedRows;
        }

        private static void FixPatientId(List<string> row)
        {
            if (row.Count == 0)
                return;

            var value = row[0];

            value = value.Replace("O", "0")
                         .Replace("o", "0")
                         .Replace("S", "5")
                         .Replace("I", "1")
                         .Replace("l", "1")
                         .Replace("(", "0")
                         .Replace("‘", "")
                         .Replace("'", "");

            if (!value.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                value = "P" + value;

            row[0] = value;
        }

        private static void FixAgeGender(List<string> row)
        {
            if (row.Count < 3)
                return;

            var age = row[1];
            var gender = row[2];

            if (string.IsNullOrWhiteSpace(age) && gender.Contains(' '))
            {
                var parts = gender.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 2 && int.TryParse(parts[0], out _))
                {
                    row[1] = parts[0];
                    row[2] = string.Join(" ", parts.Skip(1));
                }
            }
        }

        private class OcrWord
        {
            public string Text { get; set; } = string.Empty;
            public int X { get; set; }
            public int Y { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
        }
    }
}





































//using Tesseract;
//using Surveillance.Application.DTOs;
//using Surveillance.Application.Interfaces.Services;

//namespace Surveillance.Infrastructure.Services.RegistryReconstruction
//{
//    public class TesseractRegistryReconstructionService : IRegistryReconstructionService
//    {
//        public async Task<RegistryReconstructionResultDto> ReconstructAsync(
//            Stream fileStream,
//            string fileName,
//            CancellationToken cancellationToken = default)
//        {
//            var extension = Path.GetExtension(fileName).ToLowerInvariant();

//            if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".bmp")
//            {
//                return new RegistryReconstructionResultDto
//                {
//                    SourceFileName = fileName,
//                    Warnings = { "Only image files are supported in this OCR reconstruction page." }
//                };
//            }

//            var tempImagePath = Path.Combine(
//                Path.GetTempPath(),
//                $"{Guid.NewGuid()}{extension}");

//            await using (var output = File.Create(tempImagePath))
//            {
//                await fileStream.CopyToAsync(output, cancellationToken);
//            }

//            try
//            {
//                var tessDataPath = Path.Combine(AppContext.BaseDirectory, "tessdata");

//                using var engine = new TesseractEngine(
//                    tessDataPath,
//                    "eng",
//                    EngineMode.Default);

//                using var image = Pix.LoadFromFile(tempImagePath);

//                using var page = engine.Process(image);

//                var rawText = page.GetText();

//                var rows = rawText
//                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
//                    .Select(line => line
//                        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
//                        .Select(x => x.Trim())
//                        .ToList())
//                    .Where(row => row.Any())
//                    .ToList();

//                var result = new RegistryReconstructionResultDto
//                {
//                    SourceFileName = fileName,
//                    RawText = rawText,
//                    Rows = rows
//                };

//                if (!rows.Any())
//                    result.Warnings.Add("OCR completed, but no readable table rows were found.");

//                return result;
//            }
//            finally
//            {
//                if (File.Exists(tempImagePath))
//                    File.Delete(tempImagePath);
//            }
//        }
//    }
//}