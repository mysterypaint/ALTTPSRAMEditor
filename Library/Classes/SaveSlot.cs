// ReSharper disable InconsistentNaming

using System.Buffers.Binary;

namespace Library.Classes;

public class SaveSlot
{
    private const int PlayerNameOffset = 0x3D9;
    private const int ChecksumOffset = 0x4FE;
    private readonly byte[] Data;
    private readonly byte[] ItemsAndEquipment;
    private readonly Link Player;
    private readonly SaveRegion SaveRegion;
    private readonly TextCharacterData textCharacterData;
    private byte Crystals;
    private bool IsValid;
    private byte Pendants;
    private string PlayerName = string.Empty;
    private readonly ushort[] PlayerNameRaw;
    private int SlotIndex;

    // ReSharper disable once ParameterTypeCanBeEnumerable.Local
    public SaveSlot(byte[] data_in, int _slot, TextCharacterData textCharacterData)
    {
        // Import this save slot's data from the larger global save data
        Data = [.. data_in];
        SlotIndex = _slot;
        this.textCharacterData = textCharacterData;

        // Determine which region this save comes from
        SaveRegion = Data[0x3E5] == 0xAA && Data[0x3E6] == 0x55
            ? SaveRegion.USA
            : Data[0x3E1] == 0xAA && Data[0x3E2] == 0x55
                ? SaveRegion.JPN
                : SaveRegion.EUR;

        PlayerNameRaw = new ushort[TextCharacterData.GetPlayerNameLength(SaveRegion)];
        IsValid = SaveIsValid();
        // Copy global save data's Item&Equipment data to this Save Slot

        ItemsAndEquipment = new byte[0x4B];

        for (var i = 0x0; i < ItemsAndEquipment.Length; i++)
        {
            ItemsAndEquipment[i] = Data[0x340 + i];
        }

        // Copy pendants and crystals to a private variable for this save slot
        Pendants = ItemsAndEquipment[0x34];
        Crystals = ItemsAndEquipment[0x3A];

        // Initialize a player object upon creating this save slot.
        Player = new Link(ItemsAndEquipment);

        GetRawPlayerName();
    }

    public void ResetFileDeaths(bool showOnFileSelect)
    {
        var (_deathCounterAddr, _liveSaveCounterAddr, _deathTotalsTableAddr) = SaveRegion switch
        {
            SaveRegion.JPN => (0x401, 0x3FF, 0x3E3),
            _ => (0x405, 0x403, 0x3E7)
        };
        for (var i = 0x0; i < 0x1B; i += 2)
        {
            Data[_deathTotalsTableAddr + i] = 0x0;
            Data[_deathTotalsTableAddr + i + 1] = 0x0;
        }

        Data[_liveSaveCounterAddr] = 0x0;
        Data[_liveSaveCounterAddr + 1] = 0x0;

        if (showOnFileSelect)
        {
            Data[_deathCounterAddr] = 0x0;
            Data[_deathCounterAddr + 1] = 0x0;
        }
        else
        {
            Data[_deathCounterAddr] = 0xFF;
            Data[_deathCounterAddr + 1] = 0xFF;
        }

        if (IsValid)
        {
            ValidateSave();
        }
    }

    public void CommitPlayerName()
    {
        for (var i = 0; i < PlayerNameRaw.Length; i++)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(Data.AsSpan(PlayerNameOffset + i * sizeof(ushort)), PlayerNameRaw[i]);
        }
    }

    public void SetSaveSlot(int _slot) => SlotIndex = _slot;

    public void SetIsValid(bool _val) => IsValid = _val;

    public bool GetIsValid() => IsValid;

    public override string ToString() => SlotIndex.ToString();

    private void GetRawPlayerName()
    {
        if (!IsValid)
        {
            return;
        }

        for (var i = 0; i < PlayerNameRaw.Length; i++)
        {
            PlayerNameRaw[i] = BinaryPrimitives.ReadUInt16LittleEndian(Data.AsSpan(PlayerNameOffset + i * sizeof(ushort)));
        }

        PlayerName = DecodePlayerName();
    }

    private string DecodePlayerName()
    {
        var characters = SaveRegion == SaveRegion.JPN ? textCharacterData.RawJpChar : textCharacterData.RawEnChar;
        var space = TextCharacterData.NormalizePlayerNameCharacter(' ', SaveRegion);
        Span<char> decoded = stackalloc char[PlayerNameRaw.Length];
        for (var i = 0; i < decoded.Length; i++)
        {
            // Keep unrecognized words in SRAM even if the editor cannot display them.
            decoded[i] = characters.GetValueOrDefault(PlayerNameRaw[i], space);
        }

        return new string(decoded);
    }

    public Link GetPlayer() => Player;

    public void SetPlayerNameRaw(ushort[] _newName)
    {
        _newName.AsSpan(0, PlayerNameRaw.Length).CopyTo(PlayerNameRaw);
        PlayerName = DecodePlayerName();
    }

    public SaveRegion GetRegion() => SaveRegion;

    public byte[] GetData() => [.. Data];

    public void ValidateSave()
    {
        // Including the checksum word, the sum of all 16-bit words must wrap to 0x5A5A.
        var checksum = unchecked((ushort)(0x5A5A - SumWords(Data.AsSpan(0, ChecksumOffset))));
        BinaryPrimitives.WriteUInt16LittleEndian(Data.AsSpan(ChecksumOffset), checksum);
    }

    public bool SaveIsValid()
    {
        // Tests if a loaded save is valid or not.
        switch (SaveRegion)
        {
            case SaveRegion.EUR:
            case SaveRegion.USA:
                if (Data[0x3E5] != 0xAA || Data[0x3E6] != 0x55)
                {
                    return false;
                }

                break;
            case SaveRegion.JPN:
                if (Data[0x3E1] != 0xAA || Data[0x3E2] != 0x55)
                {
                    return false;
                }

                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(SaveRegion));
        }

        return SumWords(Data.AsSpan(0, ChecksumOffset + sizeof(ushort))) == 0x5A5A;
    }

    private static ushort SumWords(ReadOnlySpan<byte> bytes)
    {
        var sum = 0;
        for (var i = 0; i < bytes.Length; i += sizeof(ushort))
        {
            sum += BinaryPrimitives.ReadUInt16LittleEndian(bytes[i..]);
        }

        return unchecked((ushort)sum);
    }

    public void UpdatePlayer()
    {
        // Take player's equipment and update the local data
        var _itemsAndEquipment = Player.GetItemsAndEquipmentArray();

        // Update pendant and crystal data before merging this save
        _itemsAndEquipment[0x34] = Pendants;
        _itemsAndEquipment[0x3A] = Crystals;
        _itemsAndEquipment[0xF] = (byte)Player.GetSelectedBottle();
        var len = _itemsAndEquipment.Length;
        for (var i = 0x0; i < len; i++)
        {
            Data[0x340 + i] = _itemsAndEquipment[i];
        }
    }

    private static bool GetBit(byte b, int bitNumber)
    {
        bitNumber++;
        return (b & 1 << bitNumber - 1) != 0;
    }

    public byte GetPendants() => Pendants;

    public byte GetCrystals() => Crystals;

    public void TogglePendant(int _val)
    {
        switch (_val)
        {
            default:
            // ReSharper disable once RedundantCaseLabel
            case GreenPendantAddress:
                if (GetBit(Pendants, GreenPendantAddress))
                {
                    Pendants &= 0xFB; // Turn it off if we already have the pendant
                }
                else
                {
                    Pendants |= 0x4; // Turn it on if we don't already have the pendant
                }

                break;
            case BluePendantAddress:
                if (GetBit(Pendants, BluePendantAddress))
                {
                    Pendants &= 0xFD; // Turn it off if we already have the pendant
                }
                else
                {
                    Pendants |= 0x2; // Turn it on if we don't already have the pendant
                }

                break;
            case RedPendantAddress:
                if (GetBit(Pendants, RedPendantAddress))
                {
                    Pendants &= 0xFE; // Turn it off if we already have the pendant
                }
                else
                {
                    Pendants |= 0x1; // Turn it on if we don't already have the pendant
                }

                break;
        }

        // Update pendant data for this save slot
        ItemsAndEquipment[0x34] = Pendants;
    }

    public void ToggleCrystal(int _val)
    {
        switch (_val)
        {
            default:
            // ReSharper disable once RedundantCaseLabel
            case CrystalPoD:
                if (GetBit(Crystals, CrystalPoD))
                {
                    Crystals &= 0xFD; // Turn it off if we already have the crystal
                }
                else
                {
                    Crystals |= 0x2; // Turn it on if we don't already have the crystal
                }

                break;
            case CrystalSPAddress:
                if (GetBit(Crystals, CrystalSPAddress))
                {
                    Crystals &= 0xEF; // Turn it off if we already have the crystal
                }
                else
                {
                    Crystals |= 0x10; // Turn it on if we don't already have the crystal
                }

                break;
            case CrystalSWAddress:
                if (GetBit(Crystals, CrystalSWAddress))
                {
                    Crystals &= 0xBF; // Turn it off if we already have the crystal
                }
                else
                {
                    Crystals |= 0x40; // Turn it on if we don't already have the crystal
                }

                break;
            case CrystalTTAddress:
                if (GetBit(Crystals, CrystalTTAddress))
                {
                    Crystals &= 0xDF; // Turn it off if we already have the crystal
                }
                else
                {
                    Crystals |= 0x20; // Turn it on if we don't already have the crystal
                }

                break;
            case CrystalIPAddress:
                if (GetBit(Crystals, CrystalIPAddress))
                {
                    Crystals &= 0xFB; // Turn it off if we already have the crystal
                }
                else
                {
                    Crystals |= 0x4; // Turn it on if we don't already have the crystal
                }

                break;
            case CrystalMMAddress:
                if (GetBit(Crystals, CrystalMMAddress))
                {
                    Crystals &= 0xFE; // Turn it off if we already have the crystal
                }
                else
                {
                    Crystals |= 0x1; // Turn it on if we don't already have the crystal
                }

                break;
            case CrystalTRAddress:
                if (GetBit(Crystals, CrystalTRAddress))
                {
                    Crystals &= 0xF7; // Turn it off if we already have the crystal
                }
                else
                {
                    Crystals |= 0x8; // Turn it on if we don't already have the crystal
                }

                break;
        }

        // Update crystal data for this save slot
        ItemsAndEquipment[0x3A] = Crystals;
    }

    public string GetPlayerName() => PlayerName;

    public void SetPlayerName(string name)
    {
        if (!TrySetPlayerName(name.AsSpan(), out var error))
        {
            throw new ArgumentException(error, nameof(name));
        }
    }

    public bool TrySetPlayerName(ReadOnlySpan<char> name, out string error)
    {
        if (!IsValid)
        {
            error = "Create a save in this slot before changing its name.";
            return false;
        }

        var length = PlayerNameRaw.Length;
        if (name.Length > length)
        {
            error = $"The player name can contain at most {length} characters in this save.";
            return false;
        }

        var space = TextCharacterData.NormalizePlayerNameCharacter(' ', SaveRegion);
        Span<char> normalized = stackalloc char[length];
        Span<ushort> encoded = stackalloc ushort[length];
        for (var i = 0; i < length; i++)
        {
            var character = i < name.Length ? TextCharacterData.NormalizePlayerNameCharacter(name[i], SaveRegion) : space;
            if (!textCharacterData.TryGetPlayerNameCode(character, SaveRegion, out encoded[i]))
            {
                error = $"The character at position {i + 1} is not supported in this save's name.";
                return false;
            }
            normalized[i] = character;
        }

        if (!normalized.SequenceEqual(PlayerName.AsSpan()))
        {
            PlayerName = new string(normalized);
            encoded.CopyTo(PlayerNameRaw);
        }

        error = string.Empty;
        return true;
    }

    public void ClearData()
    {
        Array.Clear(Data, 0,
            Data.Length - 2); // Invalidate the data by storing 0 to everything besides the checksum check
        IsValid = false;
    }
}
