namespace Library.Services;

public union SramDataLoadResult(ValidatedSramData, SramLoadError);
public union SramLoadResult(LoadedSram, SramLoadError);

public sealed record ValidatedSramData(byte[] Data);
public sealed record LoadedSram(SaveRegion Region, string Message);
public sealed record SramLoadError(string Message);
