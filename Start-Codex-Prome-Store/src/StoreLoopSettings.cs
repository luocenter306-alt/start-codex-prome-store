using System;
using System.Globalization;
using System.IO;

internal static class StoreLoopSettings
{
    private static readonly string FilePath = Path.Combine(PromeFiles.RuntimeDirectory, "loop-opacity.txt");

    internal static double Read(double defaultOpacity, double lastOpacity)
    {
        try
        {
            int percent;
            string value;
            using (var stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var reader = new StreamReader(stream))
                value = reader.ReadToEnd();
            if (Int32.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out percent)
                && percent >= 0 && percent <= 100)
                return percent / 100.0;
            return lastOpacity;
        }
        catch (FileNotFoundException) { return defaultOpacity; }
        catch (DirectoryNotFoundException) { return defaultOpacity; }
        catch (IOException) { return lastOpacity; }
        catch (UnauthorizedAccessException) { return lastOpacity; }
    }

    internal static void Save(int percent)
    {
        if (percent < 0 || percent > 100) throw new ArgumentOutOfRangeException("percent");
        Directory.CreateDirectory(PromeFiles.RuntimeDirectory);
        var tempPath = Path.Combine(PromeFiles.RuntimeDirectory, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            File.WriteAllText(tempPath, percent.ToString(CultureInfo.InvariantCulture));
            if (File.Exists(FilePath)) File.Replace(tempPath, FilePath, null);
            else File.Move(tempPath, FilePath);
        }
        finally
        {
            File.Delete(tempPath);
        }
    }
}
