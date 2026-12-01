namespace Library.Services;

/// <summary>
/// Service responsible for SRAM file I/O operations
/// </summary>
public class SramFileService
{
    public const int MaximumFileSize = srm_randomizer_size_2;

    private const string UnsupportedSizeOrPadding = "Invalid SRAM file. Randomizer saves are not supported.";

    /// <summary>
    /// Loads and validates an SRAM file
    /// </summary>
    public SramDataLoadResult LoadSramFile(string filePath)
    {
        try
        {
            using var stream = File.OpenRead(filePath);
            var length = stream.Length;
            if (length > MaximumFileSize)
            {
                return new SramLoadError(UnsupportedSizeOrPadding);
            }

            var bytes = new byte[(int)length];
            stream.ReadExactly(bytes);
            return LoadSramData(bytes);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return new SramLoadError("File does not exist.");
        }
        catch (IOException ex)
        {
            return new SramLoadError($"File reading conflict: {ex.Message}");
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or UnauthorizedAccessException)
        {
            return new SramLoadError($"The file could not be read: {ex.Message}");
        }
    }

    /// <summary>
    /// Loads and validates SRAM data from an in-memory buffer
    /// </summary>
    public SramDataLoadResult LoadSramData(byte[] data)
    {
        if (data.Length < srm_size)
        {
            return new SramLoadError("Invalid SRAM file.");
        }

        // Some emulators pad standard SRAM. Accept up to 32 KiB only if the extra bytes are all zero.
        if (data.Length > MaximumFileSize || data.AsSpan(srm_size).ContainsAnyExcept((byte)0))
        {
            return new SramLoadError(UnsupportedSizeOrPadding);
        }

        return new ValidatedSramData(data);
    }

    /// <summary>
    /// Saves SRAM data to a file
    /// </summary>
    public FileSaveResult SaveSramFile(string filePath, byte[] data)
    {
        try
        {
            File.WriteAllBytes(filePath, data);
            return new FileSaveResult(true);
        }
        catch (IOException ex)
        {
            return new FileSaveResult(false, $"File writing conflict: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new FileSaveResult(false, $"Could not save file: {ex.Message}");
        }
    }

    public record FileSaveResult(
        bool Success,
        string? ErrorMessage = null);
}
