using Library.Classes;
using Library.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static Library.Classes.Enums;

// SRAM currently holds its save slots in static fields shared by GameService instances.
[assembly: DoNotParallelize]

namespace Library.Tests;

[TestClass]
public class SramTests
{
    private const int StandardSize = 0x2000;
    private const int MaximumSize = 0x8000;

    [TestMethod]
    [DataRow(StandardSize)]
    [DataRow(StandardSize + 1)]
    [DataRow(0x4000)]
    [DataRow(MaximumSize)]
    public void AcceptsStandardAndZeroPaddedSram(int length)
    {
        var original = ReadSample();
        var bytes = new byte[length];
        original.CopyTo(bytes, 0);

        var service = new GameService();
        var result = service.LoadSramData(bytes, new TextCharacterData());

        Assert.IsTrue(result is LoadedSram { Region: SaveRegion.USA });
        // Padded inputs, like standard inputs, are written back at the canonical SRAM size.
        CollectionAssert.AreEqual(original, service.GetSaveData());
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(StandardSize - 1)]
    [DataRow(MaximumSize + 1)]
    public void RejectsOutOfRangeLengths(int length)
    {
        var result = new SramFileService().LoadSramData(new byte[length]);

        Assert.IsTrue(result is SramLoadError);
    }

    [TestMethod]
    [DataRow(StandardSize + 1, StandardSize)]
    [DataRow(MaximumSize, MaximumSize - 1)]
    public void RejectsNonzeroPadding(int length, int offset)
    {
        var bytes = new byte[length];
        bytes[offset] = 1;

        var result = new SramFileService().LoadSramData(bytes);

        Assert.IsTrue(result is SramLoadError);
    }

    [TestMethod]
    public void FailureDoesNotReplaceTheOpenedSave()
    {
        var path = Path.GetTempFileName();
        try
        {
            var sample = ReadSample();
            File.WriteAllBytes(path, sample);
            var service = new GameService();
            var characters = new TextCharacterData();
            Assert.IsTrue(service.OpenFile(path, characters) is LoadedSram { Region: SaveRegion.USA });

            Assert.IsTrue(service.OpenFile(path + ".missing", characters) is SramLoadError);
            Assert.IsTrue(service.LoadSramData([1], characters) is SramLoadError);

            Assert.AreEqual(path, service.CurrentFilePath);
            CollectionAssert.AreEqual(sample, service.GetSaveData());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    [DataRow(SaveRegion.USA)]
    [DataRow(SaveRegion.JPN)]
    public void EditsRoundTripWithExpectedNameRupeeAndChecksumBytes(SaveRegion region)
    {
        var characters = new TextCharacterData();
        var original = ReadSample();
        var service = new GameService();
        Assert.IsTrue(service.LoadSramData(original, characters) is LoadedSram);
        service.CreateFile(2, region, characters);
        service.SetCurrentSlot(2);

        var slot = service.GetCurrentSaveSlot();
        var japanese = region == SaveRegion.JPN;
        var expectedName = japanese ? "あAン　" : "Zelda ";
        byte[] expectedNameBytes = japanese
            ? [0x00, 0x00, 0x4A, 0x01, 0xAF, 0x00, 0x8C, 0x01]
            : [0x29, 0x00, 0x2E, 0x00, 0xAF, 0x00, 0x2D, 0x00, 0x2A, 0x00, 0xA9, 0x00];
        service.SetPlayerName(japanese ? "あaン" : "Zelda");
        Assert.AreEqual(expectedName, service.GetPlayerName());
        slot.GetPlayer().SetRupeesValue(0x0234);

        var saved = service.GetSaveData();
        var slotBytes = saved[0x500..0xA00];
        CollectionAssert.AreEqual(expectedNameBytes, slotBytes[0x3D9..(0x3D9 + expectedNameBytes.Length)]);
        CollectionAssert.AreEqual(new byte[] { 0x34, 0x02 }, slotBytes[0x362..0x364]);
        CollectionAssert.AreEqual(slotBytes, saved[0x1400..0x1900]);
        CollectionAssert.AreEqual(original[0x1E00..0x2000], saved[0x1E00..0x2000]);

        // Read the checksum independently of the code under test.
        var sum = 0;
        for (var i = 0; i < slotBytes.Length; i += 2)
        {
            sum += slotBytes[i] | slotBytes[i + 1] << 8;
        }
        Assert.AreEqual(0x5A5A, sum & 0xFFFF);

        Assert.IsTrue(service.LoadSramData(saved, characters) is LoadedSram);
        var reopened = service.GetCurrentSaveSlot();
        Assert.AreEqual(region, reopened.GetRegion());
        Assert.AreEqual(expectedName, reopened.GetPlayerName());
        Assert.AreEqual((ushort)0x0234, reopened.GetPlayer().GetRupeesValue());
        CollectionAssert.AreEqual(saved, service.GetSaveData());

        slotBytes[0x362] ^= 1;
        Assert.IsFalse(new SaveSlot(slotBytes, 2, characters).SaveIsValid());
    }

    [TestMethod]
    [DataRow(SaveRegion.USA, "Z§", "character")]
    [DataRow(SaveRegion.USA, "TOOLONG", "at most 6")]
    [DataRow(SaveRegion.JPN, "あいうえお", "at most 4")]
    [DataRow(SaveRegion.JPN, "あ?", "character")]
    public void InvalidNameDoesNotChangeDisplayOrSram(SaveRegion region, string input, string expectedError)
    {
        var characters = new TextCharacterData();
        var service = new GameService();
        Assert.IsTrue(service.LoadSramData(ReadSample(), characters) is LoadedSram);
        service.CreateFile(2, region, characters);
        service.SetCurrentSlot(2);
        var originalName = service.GetPlayerName();
        var before = service.GetSaveData().ToArray();

        Assert.IsFalse(service.TrySetPlayerName(input, out var error));
        StringAssert.Contains(error, expectedError);
        Assert.AreEqual(originalName, service.GetPlayerName());
        CollectionAssert.AreEqual(before, service.GetSaveData());
    }

    [TestMethod]
    [DataRow("a- ")]
    [DataRow("a－")]
    public void JapaneseNamesNormalizeRomanLettersHyphensAndSpaces(string input)
    {
        var characters = new TextCharacterData();
        var service = new GameService();
        Assert.IsTrue(service.LoadSramData(ReadSample(), characters) is LoadedSram);
        service.CreateFile(2, SaveRegion.JPN, characters);
        service.SetCurrentSlot(2);

        Assert.IsTrue(service.TrySetPlayerName(input, out _));
        var bytes = service.GetSaveData();
        CollectionAssert.AreEqual(new byte[] { 0x4A, 0x01, 0x89, 0x01, 0x8C, 0x01, 0x8C, 0x01 },
            bytes[0x8D9..0x8E1]);
        Assert.IsTrue(service.LoadSramData(bytes, characters) is LoadedSram);
        Assert.AreEqual("Aー　　", service.GetPlayerName());
    }

    [TestMethod]
    public void CannotRenameAnEmptySlot()
    {
        var service = new GameService();
        Assert.IsTrue(service.LoadSramData(new byte[StandardSize], new TextCharacterData()) is LoadedSram);

        Assert.IsFalse(service.TrySetPlayerName("Link", out var error));
        StringAssert.Contains(error, "Create a save");
        Assert.AreEqual(string.Empty, service.GetPlayerName());
    }

    [TestMethod]
    public void UnrecognizedNameCodeIsPreservedWhenTheDisplayedNameIsUnchanged()
    {
        var characters = new TextCharacterData();
        var service = new GameService();
        Assert.IsTrue(service.LoadSramData(ReadSample(), characters) is LoadedSram);
        service.GetCurrentSaveSlot().SetPlayerNameRaw([0xFFFF, 0x00A9, 0x00A9, 0x00A9, 0x00A9, 0x00A9]);

        Assert.IsTrue(service.LoadSramData(service.GetSaveData(), characters) is LoadedSram);
        Assert.AreEqual("      ", service.GetPlayerName());
        Assert.IsTrue(service.TrySetPlayerName(service.GetPlayerName(), out _));
        CollectionAssert.AreEqual(new byte[] { 0xFF, 0xFF }, service.GetSaveData()[0x3D9..0x3DB]);
    }

    private static byte[] ReadSample() =>
        File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "sample.srm"));
}
