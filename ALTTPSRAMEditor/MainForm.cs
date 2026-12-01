// ReSharper disable InconsistentNaming
// ReSharper disable LocalizableElement

namespace ALTTPSRAMEditor;

[SuppressMessage("Interoperability", "CA1416:Validate platform compatibility",
    Justification = "This is a Windows Forms application.")]
[SuppressMessage("Style", "IDE1006:Naming Styles")]
public partial class MainForm : Form
{
    // Define bottle array
    private static readonly int[] bottleContents =
    [
        (int)BottleContents.NONE,
        (int)BottleContents.EMPTY,
        (int)BottleContents.RED_POTION,
        (int)BottleContents.GREEN_POTION,
        (int)BottleContents.BLUE_POTION,
        (int)BottleContents.FAERIE,
        (int)BottleContents.BEE,
        (int)BottleContents.GOOD_BEE,
        (int)BottleContents.MUSHROOM
    ];

    private static readonly Bitmap[] bottleContentsImg =
    [
        D_Bottle,
        Bottle,
        Red_Potion,
        Green_Potion,
        Blue_Potion,
        Fairy,
        Bee,
        Bee,
        Mushroom
    ];

    // Services
    private readonly GameService _gameService;

    private readonly ToolTip editorTips = new();
    private int? copiedSlot;
    private string displayPlayerName = string.Empty;
    private SaveRegion saveRegion = SaveRegion.JPN;

    public MainForm(TextCharacterData textCharacterData)
    {
        InitializeComponent();
        TextCharacterData = textCharacterData;
        _gameService = new GameService();
        ConfigureEditorControls();

        // Subscribe to service events
        _gameService.SaveSlotChanged += OnSaveSlotChanged;
    }

    public TextCharacterData TextCharacterData { get; }

    private void OnSaveSlotChanged(object? sender, SaveSlotChangedEventArgs e)
    {
        HideAllGroupBoxesExcept(groupItemDetails);
        UpdatePlayerName();
        UpdateAllConfigurables(e.SaveSlot);
        UpdatePasteButton();
    }

    private SaveSlot GetSaveSlot() => _gameService.GetCurrentSaveSlot();

    private Link GetCurrentSlotPlayer() => _gameService.GetCurrentPlayer();

    private void opensrmToolStripMenuItem_Click(object sender, EventArgs e) => OpenSRM();

    private void OpenSRM()
    {
        using var fd1 = new OpenFileDialog
        {
            Filter = "SRAM files (*.srm;*.SaveRAM)|*.srm;*.SaveRAM|All files (*.*)|*.*",
            Title = "Open a Zelda SRAM file"
        };

        // Prompt the user to open a file, then check if a valid file was opened.
        if (fd1.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        LoadSramFile(fd1.FileName);
    }

    private void LoadSramFile(string path)
    {
        switch (_gameService.OpenFile(path, TextCharacterData))
        {
            case LoadedSram loaded:
                ApplyLoadedSram(loaded);
                break;
            case SramLoadError error:
                helperText.Text = error.Message;
                MessageBox.Show(this, error.Message, "Could not open SRAM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }

    private void ApplyLoadedSram(LoadedSram loaded)
    {
        helperText.Text = loaded.Message;
        saveRegion = loaded.Region;
        copiedSlot = null;
        buttonOpenSram.Visible = false;
        saveCTRLSToolStripMenuItem.Enabled = true;

        radioFile1.Enabled = true;
        radioFile2.Enabled = true;
        radioFile3.Enabled = true;

        _gameService.SetCurrentSlot(SelectedSlot);
    }

    private void SaveSRM()
    {
        if (!_gameService.HasLoadedFile)
        {
            helperText.Text = "Load a file first!";
            return;
        }

        var (success, message) = _gameService.SaveFile();
        helperText.Text = message;

        if (!success)
        {
            MessageBox.Show(this, message, "Could not save SRAM", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int SelectedSlot => radioFile1.Checked ? 1 : radioFile2.Checked ? 2 : 3;

    private void exitToolStripMenuItem_Click(object sender, EventArgs e) =>
        // Terminate the program if we select "Exit" in the Menu Bar
        Application.Exit();

    private void saveCTRLSToolStripMenuItem_Click(object sender, EventArgs e) => SaveSRM();

    private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
    {
        const string toolCredits = """
                                   ALTTP SRAM Editor
                                   - Created by mysterypaint 2018

                                   Special thanks to alttp.run for the reverse-engineering documentation. http://alttp.run/hacking/index.php?title=SRAM_Map
                                   """;
        MessageBox.Show(toolCredits);
    }

    private void buttonCreate_Click(object sender, EventArgs e)
    {
        _gameService.CreateFile(SelectedSlot, saveRegion, TextCharacterData);
        helperText.Text = $"Created slot {SelectedSlot}. Use File → Save SRAM to write it to disk.";
    }

    private void buttonCopy_Click(object sender, EventArgs e)
    {
        var slot = SelectedSlot;
        var current = GetSaveSlot();
        // Copy what the editor shows, even before the SRAM has been written to disk.
        current.UpdatePlayer();
        current.CommitPlayerName();
        current.ValidateSave();
        var message = _gameService.CopyFile(slot, TextCharacterData);
        copiedSlot = slot;
        helperText.Text = $"Copied slot {slot}. Select a different slot, then choose Paste slot.";

        if (message is { Length: > 0 })
        {
            MessageBox.Show(this, message);
        }

        UpdatePasteButton();
    }

    private void buttonWrite_Click(object sender, EventArgs e)
    {
        var slot = SelectedSlot;
        if (copiedSlot is not { } source || source == slot)
        {
            return;
        }

        if (GetSaveSlot().SaveIsValid() && MessageBox.Show(this,
                $"Replace slot {slot} with the copy of slot {source}?",
                "Replace save slot?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        var savslot = _gameService.WriteFile(slot, TextCharacterData);
        UpdatePlayerName();
        UpdateAllConfigurables(savslot);
        helperText.Text = $"Pasted into slot {slot}. Use File → Save SRAM to write it to disk.";
    }

    private void UpdatePasteButton() => buttonWrite.Enabled = copiedSlot is { } source && source != SelectedSlot;

    private void buttonErase_Click(object sender, EventArgs e)
    {
        var selFile = SelectedSlot;

        var dialogResult = MessageBox.Show(this,
            $"Erase slot {selFile}? The change will be written to disk when you save the SRAM.",
            $"Erase slot {selFile}?",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

        if (dialogResult != DialogResult.Yes)
        {
            return;
        }

        _gameService.EraseFile(selFile);
        _gameService.SetCurrentSlot(selFile);
        helperText.Text = $"Erased slot {selFile}. Use File → Save SRAM to write it to disk.";
    }

    public bool TrySetPlayerName(ReadOnlySpan<char> name, out string error)
    {
        if (!_gameService.TrySetPlayerName(name, out error))
        {
            return false;
        }

        UpdatePlayerName();
        return true;
    }

    public string GetPlayerName() => GetSaveSlot().GetPlayerName();

    public void UpdatePlayerName(string? _str = null)
    {
        var savslot = GetSaveSlot();
        if (!savslot.SaveIsValid())
        {
            displayPlayerName = string.Empty;
            buttonChangeName.Enabled = false;
            buttonResetDeaths.Enabled = false;
        }
        else
        {
            displayPlayerName = _str ?? savslot.GetPlayerName();
        }

        playerNamePreview.AccessibleName = $"In-game name {displayPlayerName.Trim()}";
        playerNamePreview.Invalidate();
    }

    private void UpdateArrowsMax()
    {
        var maxArrows = ItemManagementService.GetMaxArrows((int)numericUpDownArrowUpgrades.Value);
        numericUpDownArrowsHeld.Maximum = maxArrows;
    }

    private void UpdateBombsMax()
    {
        var maxBombs = ItemManagementService.GetMaxBombs((int)numericUpDownBombUpgrades.Value);
        numericUpDownBombsHeld.Maximum = maxBombs;
    }

    private void UpdateAllConfigurables(SaveSlot? savslot)
    {
        using var painting = this.SuspendPainting(LayoutSuspendTraversal.TargetAndDescendants);
        if (savslot is null || !savslot.SaveIsValid())
        {
            HideAllGroupBoxesExcept(groupItemDetails);
            itemDetailsHint.Text = "This slot is empty or invalid. Create a slot or paste one you copied.";

            buttonCreate.Enabled = true;
            buttonCreate.Visible = true;
            buttonCopy.Visible = false;
            groupBoxHUD.Visible = false;
            groupInventory.Visible = false;
            groupPlayer.Visible = false;
            numericUpDownRupeeCounter.Visible = false;
            labelRupees.Visible = false;
            labelFilename.Visible = false;
            buttonCopy.Enabled = false;
            buttonErase.Enabled = false;
            buttonChangeName.Visible = false;
            buttonResetDeaths.Visible = false;
            buttonChangeName.Enabled = false;
            buttonResetDeaths.Enabled = false;
            pictureBoxMagicBar.Visible = false;
            numericUpDownHeartContainers.Visible = false;
            labelHeartContainers.Visible = false;
            numericUpDownMagic.Visible = false;
            labelMagic.Visible = false;
            labelMagic.Enabled = false;
            groupPendantsCrystals.Visible = false;
            return;
        }

        buttonCreate.Enabled = false;
        buttonCreate.Visible = false;
        buttonCopy.Visible = true;
        groupBoxHUD.Visible = true;
        groupInventory.Visible = true;
        groupPlayer.Visible = true;
        itemDetailsHint.Text = "Select an inventory icon to edit its equipment or toggle it on or off.";
        numericUpDownRupeeCounter.Visible = true;
        labelRupees.Visible = true;
        labelFilename.Visible = true;
        buttonCopy.Enabled = true;
        buttonErase.Enabled = true;
        buttonChangeName.Visible = true;
        buttonChangeName.Enabled = true;
        buttonResetDeaths.Visible = true;
        buttonResetDeaths.Enabled = true;
        pictureBoxMagicBar.Visible = true;
        numericUpDownHeartContainers.Visible = true;
        labelHeartContainers.Visible = true;
        numericUpDownMagic.Visible = true;
        labelMagic.Visible = true;
        labelMagic.Enabled = true;
        groupPendantsCrystals.Visible = true;

        var player = savslot.GetPlayer();
        displayPlayerName = savslot.GetPlayerName();
        numericUpDownRupeeCounter.Value = player.GetRupeesValue();
        numericUpDownHeartContainers.Value = player.GetHeartContainers();
        numericUpDownMagic.Value = player.GetCurrMagic();
        UpdateMagicUpgradeUI(player.GetCurrMagicUpgrade());

        CheckBowAndArrows();

        numericUpDownArrowUpgrades.Value = player.GetCurrArrowUpgrades();
        UpdateArrowsMax();
        var _arrowCount = player.GetHeldArrows();
        if (_arrowCount > numericUpDownArrowsHeld.Maximum)
        {
            _arrowCount = (int)numericUpDownArrowsHeld.Maximum;
        }

        numericUpDownArrowsHeld.Value = _arrowCount;

        // Bombs
        numericUpDownBombUpgrades.Value = player.GetCurrBombUpgrades();
        UpdateBombsMax();
        var _bombCount = player.GetHeldBombs();
        if (_bombCount > numericUpDownBombsHeld.Maximum)
        {
            _bombCount = (int)numericUpDownBombsHeld.Maximum;
        }

        numericUpDownBombsHeld.Value = _bombCount;

        pictureBombs.Image = numericUpDownBombsHeld.Value <= 0
            ? D_Bomb
            : (Image)Bomb;

        CheckBoomerang();
        CheckShovelAndFlute();
        CheckGloves();

        // Hookshot
        pictureHookshot.Image = player.GetItemEquipment(HookshotAddress) == 0x1
            ? Hookshot
            : (Image)D_Hookshot;

        // Fire Rod
        pictureFireRod.Image = player.GetItemEquipment(FireRodAddress) == 0x1
            ? Fire_Rod
            : (Image)D_Fire_Rod;

        // Ice Rod
        pictureIceRod.Image = player.GetItemEquipment(IceRodAddress) == 0x1
            ? Ice_Rod
            : (Image)D_Ice_Rod;

        // Bombos
        pictureBombos.Image = player.GetItemEquipment(BombosMedallionAddress) == 0x1
            ? Bombos
            : (Image)D_Bombos;

        // Ether
        pictureEther.Image = player.GetItemEquipment(EtherMedallionAddress) == 0x1
            ? Ether
            : (Image)D_Ether;

        // Quake
        pictureQuake.Image = player.GetItemEquipment(QuakeMedallionAddress) == 0x1
            ? Quake
            : (Image)D_Quake;

        // Lamp
        pictureLamp.Image = player.GetItemEquipment(LampAddress) == 0x1
            ? Lamp
            : (Image)D_Lamp;

        // Magic Hammer
        pictureMagicHammer.Image = player.GetItemEquipment(MagicHammerAddress) == 0x1
            ? Magic_Hammer
            : (Image)D_Magic_Hammer;

        // Bug Catching Net
        pictureBugCatchingNet.Image = player.GetItemEquipment(BugNetAddress) == 0x1
            ? Bug_Catching_Net
            : (Image)D_Bug_Catching_Net;

        // Book of Mudora
        pictureBookOfMudora.Image = player.GetItemEquipment(BookAddress) == 0x1
            ? Book_of_Mudora
            : (Image)D_Book_of_Mudora;

        // Cane of Somaria
        pictureCaneOfSomaria.Image = player.GetItemEquipment(CaneOfSomariaAddress) == 0x1
            ? Cane_of_Somaria
            : (Image)D_Cane_of_Somaria;

        // Cane of Byrna
        pictureCaneOfByrna.Image = player.GetItemEquipment(CaneOfByrnaAddress) == 0x1
            ? Cane_of_Byrna
            : (Image)D_Cane_of_Byrna;

        // Magic Cape
        pictureMagicCape.Image = player.GetItemEquipment(MagicCapeAddress) == 0x1
            ? Magic_Cape
            : (Image)D_Magic_Cape;

        // Magic Mirror
        pictureMagicMirror.Image = player.GetItemEquipment(MagicMirrorAddress) == 0x2
            ? Magic_Mirror
            : (Image)D_Magic_Mirror;

        // Moon Pearl
        pictureMoonPearl.Image = player.GetItemEquipment(MoonPearlAddress) == 0x1
            ? Moon_Pearl
            : (Image)D_Moon_Pearl;

        var aflags = player.GetAbilityFlags(); // Grab the ability flags from this save slot

        pictureBoots.Image = GetBit(aflags, 0x4) && player.GetItemEquipment(PegasusBootsAddress) > 0x0
            ? Pegasus_Boots
            : (Image)D_Pegasus_Boots;

        pictureZorasFlippers.Image = GetBit(aflags, 0x1) && player.GetItemEquipment(ZorasFlippersAddress) > 0x0
            ? Zora_s_Flippers
            : (Image)D_Zora_s_Flippers;

        CheckMushroomPowder();
        CheckSword();
        CheckShield();
        CheckArmor();

        // Update the picture so it represents what the inventory bottle should actually have
        var _inventoryBottleFill = 0;
        if (player.GetItemEquipment(Bottle1ContentsAddress) > 0)
        {
            _inventoryBottleFill = player.GetItemEquipment(Bottle1ContentsAddress);
        }
        else if (player.GetItemEquipment(Bottle2ContentsAddress) > 0)
        {
            _inventoryBottleFill = player.GetItemEquipment(Bottle2ContentsAddress);
        }
        else if (player.GetItemEquipment(Bottle3ContentsAddress) > 0)
        {
            _inventoryBottleFill = player.GetItemEquipment(Bottle3ContentsAddress);
        }
        else if (player.GetItemEquipment(Bottle4ContentsAddress) > 0)
        {
            _inventoryBottleFill = player.GetItemEquipment(Bottle4ContentsAddress);
        }
        else
        {
            pictureBottles.Image = D_Bottle;
        }

        if (_inventoryBottleFill == 1)
        {
            _inventoryBottleFill = 9;
        }

        if (_inventoryBottleFill - 1 < 0)
        {
            _inventoryBottleFill = 1;
        }

        pictureBottles.Image = bottleContentsImg[bottleContents[_inventoryBottleFill - 1]];

        // Fill the 1st bottle with the value the file has; Remap to actual game values so they match the dropdown list, too
        var fillContents = player.GetItemEquipment(Bottle1ContentsAddress);
        if (fillContents == 1)
        {
            fillContents = 9;
        }

        if (fillContents - 1 < 0)
        {
            comboBoxBottle1.SelectedIndex = 0;
            fillContents = 1;
        }
        else
        {
            comboBoxBottle1.SelectedIndex = fillContents - 1;
        }

        // Update the picture so it represents what the 1st bottle actually has
        pictureBottle1.Image = bottleContentsImg[bottleContents[fillContents - 1]];

        // Fill the 2nd bottle with the value the file has; Remap to actual game values so they match the dropdown list, too
        fillContents = player.GetItemEquipment(Bottle2ContentsAddress);
        if (fillContents == 1)
        {
            fillContents = 9;
        }

        if (fillContents - 1 < 0)
        {
            comboBoxBottle2.SelectedIndex = 0;
            fillContents = 1;
        }
        else
        {
            comboBoxBottle2.SelectedIndex = fillContents - 1;
        }

        // Update the picture so it represents what the 2nd bottle actually has
        pictureBottle2.Image = bottleContentsImg[bottleContents[fillContents - 1]];

        // Fill the 3rd bottle with the value the file has; Remap to actual game values so they match the dropdown list, too
        fillContents = player.GetItemEquipment(Bottle3ContentsAddress);
        if (fillContents == 1)
        {
            fillContents = 9;
        }

        if (fillContents - 1 < 0)
        {
            comboBoxBottle3.SelectedIndex = 0;
            fillContents = 1;
        }
        else
        {
            comboBoxBottle3.SelectedIndex = fillContents - 1;
        }

        // Update the picture so it represents what the 3rd bottle actually has
        pictureBottle3.Image = bottleContentsImg[bottleContents[fillContents - 1]];

        // Fill the 4th bottle with the value the file has; Remap to actual game values so they match the dropdown list, too
        fillContents = player.GetItemEquipment(Bottle4ContentsAddress);
        if (fillContents == 1)
        {
            fillContents = 9;
        }

        if (fillContents - 1 < 0)
        {
            comboBoxBottle4.SelectedIndex = 0;
            fillContents = 1;
        }
        else
        {
            comboBoxBottle4.SelectedIndex = fillContents - 1;
        }

        // Update the picture so it represents what the 4th bottle actually has
        pictureBottle4.Image = bottleContentsImg[bottleContents[fillContents - 1]];

        // Update the pendants
        var _pendants = GetSaveSlot().GetPendants();

        pictureGreenPendant.Image = !GetBit(_pendants, GreenPendantAddress)
            ? Clear_Pendant
            : (Image)Green_Pendant;

        pictureBluePendant.Image = !GetBit(_pendants, BluePendantAddress)
            ? Clear_Pendant
            : (Image)Blue_Pendant;

        pictureRedPendant.Image = !GetBit(_pendants, RedPendantAddress)
            ? Clear_Pendant
            : (Image)Red_Pendant;

        // Update the crystals
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalPoD.Image = !GetBit(_crystals, CrystalPoD)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        pictureCrystalSP.Image = !GetBit(_crystals, CrystalSPAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        pictureCrystalSW.Image = !GetBit(_crystals, CrystalSWAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        pictureCrystalTT.Image = !GetBit(_crystals, CrystalTTAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        pictureCrystalIP.Image = !GetBit(_crystals, CrystalIPAddress)
            ? Clear_Crystal
            : (Image)Red_Crystal;

        pictureCrystalMM.Image = !GetBit(_crystals, CrystalMMAddress)
            ? Clear_Crystal
            : (Image)Red_Crystal;

        pictureCrystalTR.Image = !GetBit(_crystals, CrystalTRAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        // Update the playerName textbox
        UpdatePlayerName();
        pictureBoxHeartContainerPreview.Invalidate();
        pictureBoxMagicBar.Invalidate();

        void CheckBowAndArrows()
        {
            var (option, image) = player.GetItemEquipment(BowAddress) switch
            {
                0x1 => (bowOption1, Bow),
                0x2 => (bowOption2, Bow_and_Arrow),
                0x3 => (bowOption3, Bow_and_Light_Arrow),
                0x4 => (bowOption4, Bow_and_Light_Arrow),
                _ => (bowOptionNone, D_Bow)
            };
            option.Checked = true;
            pictureBow.Image = image;
        }

        void CheckBoomerang()
        {
            var (option, image) = player.GetItemEquipment(BoomerangAddress) switch
            {
                0x1 => (radioButtonBlueBoomerang, Boomerang),
                0x2 => (radioButtonRedBoomerang, Magical_Boomerang),
                _ => (radioButtonNoBoomerang, D_Boomerang)
            };
            option.Checked = true;
            pictureBoomerang.Image = image;
        }

        void CheckShovelAndFlute()
        {
            var (option, image) = player.GetItemEquipment(ShovelFluteAddress) switch
            {
                0x1 => (radioButtonShovel, Shovel),
                0x2 => (radioButtonFlute, Flute),
                0x3 => (radioButtonFluteAndBird, Flute),
                _ => (radioButtonNoShovelOrFlute, D_Shovel)
            };
            option.Checked = true;
            pictureShovelFlute.Image = image;
        }

        void CheckGloves()
        {
            var (option, image) = player.GetItemEquipment(GlovesAddress) switch
            {
                0x1 => (radioButtonPowerGloves, Power_Glove),
                0x2 => (radioButtonTitansMitts, Titan_s_Mitt),
                _ => (radioButtonNoGloves, D_Power_Glove)
            };
            option.Checked = true;
            picturePowerGlove.Image = image;
        }

        void CheckMushroomPowder()
        {
            var (option, image) = player.GetItemEquipment(MushroomPowderAddress) switch
            {
                0x1 => (radioButtonMushroom, Mushroom),
                0x2 => (radioButtonPowder, Magic_Powder),
                _ => (radioButtonNoMushPowd, D_Mushroom)
            };
            option.Checked = true;
            pictureMushPowd.Image = image;
        }

        void CheckSword()
        {
            var (option, image) = player.GetItemEquipment(SwordAddress) switch
            {
                0x1 => (radioButtonFighterSword, Fighter_s_Sword),
                0x2 => (radioButtonMasterSword, Master_Sword),
                0x3 => (radioButtonTemperedSword, Tempered_Sword),
                0x4 => (radioButtonGoldenSword, Golden_Sword),
                _ => (radioButtonNoSword, D_Fighter_s_Sword)
            };
            option.Checked = true;
            pictureSword.Image = image;
        }

        void CheckShield()
        {
            var (option, image) = player.GetItemEquipment(ShieldAddress) switch
            {
                0x1 => (radioButtonBlueShield, Fighter_s_Shield),
                0x2 => (radioButtonHerosShield, Red_Shield),
                0x3 => (radioButtonMirrorShield, Mirror_Shield),
                _ => (radioButtonNoShield, D_Fighter_s_Shield)
            };
            option.Checked = true;
            pictureShield.Image = image;
        }

        void CheckArmor()
        {
            var (option, image) = player.GetItemEquipment(ArmorAddress) switch
            {
                0x1 => (radioButtonBlueMail, Blue_Tunic),
                0x2 => (radioButtonRedMail, Red_Tunic),
                _ => (radioButtonGreenMail, Green_Tunic)
            };
            option.Checked = true;
            pictureMail.Image = image;
        }
    }

    private void pictureBow_Click(object sender, EventArgs e) =>
        HideAllGroupBoxesExcept(groupBoxBowConfig);

    private void bowRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(bowOptionNone) => (0x0, D_Bow), // Give No Bow
            nameof(bowOption1) => (0x1, Bow), // Give Bow
            nameof(bowOption2) => (0x2, Bow_and_Arrow), // Give Bow & Arrows
            nameof(bowOption3) => (0x3, Bow_and_Light_Arrow), // Give Silver Bow
            nameof(bowOption4) => (0x4, Bow_and_Light_Arrow), // Give Bow & Silver Arrows
            _ => (0, null)
        };
        player.SetHasItemEquipment(BowAddress, (byte)flag);
        pictureBow.Image = image;
    }

    private void numericUpDownRupeeCounter_ValueChanged(object sender, EventArgs e)
    {
        var player = GetCurrentSlotPlayer();
        var val = (ushort)numericUpDownRupeeCounter.Value;
        player.SetRupeesValue(val > 999
            ? (ushort)999
            : val);
    }

    private void fileRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } || !_gameService.HasLoadedFile)
        {
            return;
        }

        var slot = SelectedSlot;
        _gameService.SetCurrentSlot(slot);
        helperText.Text = copiedSlot is { } source && buttonWrite.Enabled
            ? $"Slot {source} is copied. Paste it into slot {slot}, or keep editing."
            : GetSaveSlot().SaveIsValid()
                ? $"Editing slot {slot}."
                : $"Slot {slot} is empty or invalid.";
    }

    private void PaintPlayerName(object? sender, PaintEventArgs e)
    {
        var region = GetSaveSlot().GetRegion();
        var japanese = region == SaveRegion.JPN;
        var atlas = japanese ? jpn_font : en_font;
        var glyphs = japanese ? TextCharacterData.JpChar : TextCharacterData.EnChar;
        var width = japanese ? 32 : 16;
        var limit = japanese ? 4 : 6;
        for (var i = 0; i < Math.Min(displayPlayerName.Length, limit); i++)
        {
            var character = displayPlayerName[i];
            if (glyphs.TryGetValue(character, out var tile))
            {
                var bounds = PixelArt.ScaleBounds(playerNamePreview.ClientSize, new Size(136, 36),
                    new Rectangle(4 + i * width, 2, 16, 32));
                PixelArt.Draw(e.Graphics, atlas, bounds, PixelArt.Tile(tile, region));
            }
        }
    }

    private void PaintHeartPreview(object? sender, PaintEventArgs e)
    {
        var health = GetCurrentSlotPlayer().GetHeartContainers();
        for (var i = 0; i < Math.Min(20, (health + 7) / 8); i++)
        {
            var image = health >= (i + 1) * 8 ? HeartContainerFull : HeartContainerPartial;
            var bounds = PixelArt.ScaleBounds(pictureBoxHeartContainerPreview.ClientSize, new Size(84, 20),
                new Rectangle(2 + i % 10 * 8, 2 + i / 10 * 8, 8, 8));
            PixelArt.Draw(e.Graphics, image, bounds, new Rectangle(Point.Empty, image.Size));
        }
    }

    private void PaintMagicPreview(object? sender, PaintEventArgs e)
    {
        var player = GetCurrentSlotPlayer();
        var image = player.GetCurrMagicUpgrade() switch
        {
            1 => lttp_magic_bar_halved,
            2 => lttp_magic_bar_quarter,
            _ => lttp_magic_bar
        };
        var size = pictureBoxMagicBar.ClientSize;
        PixelArt.Draw(e.Graphics, image, new Rectangle(Point.Empty, size), new Rectangle(Point.Empty, image.Size));

        var fill = (player.GetCurrMagic() + 3) / 4;
        if (fill > 0)
        {
            using var green = new SolidBrush(Color.FromArgb(33, 195, 41));
            e.Graphics.FillRectangle(green, PixelArt.ScaleBounds(size, image.Size, new Rectangle(4, 40 - fill, 8, fill)));
            e.Graphics.FillRectangle(Brushes.White, PixelArt.ScaleBounds(size, image.Size, new Rectangle(5, 40 - fill, 6, 1)));
        }
    }

    private void buttonChangeName_Click(object sender, EventArgs e)
    {
        using Form nameForm = GetSaveSlot().GetRegion() == SaveRegion.JPN
            ? new NameChangingFormJp(this)
            : new NameChangingFormEn(this);
        if (nameForm.ShowDialog(this) == DialogResult.OK)
        {
            helperText.Text = "Name updated. Use File → Save SRAM to write it to disk.";
        }
    }
    private void numericUpDownArrowsHeld_ValueChanged(object sender, EventArgs e)
    {
        var player = GetCurrentSlotPlayer();
        player.SetHasItemEquipment(ArrowCountAddress,
            (byte)numericUpDownArrowsHeld.Value); // Set the new arrow count value
    }

    private void pictureBox1_Click(object sender, EventArgs e) =>
        HideAllGroupBoxesExcept(groupBoxBoomerangConfig);

    private void boomerangRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(radioButtonNoBoomerang) => (0x0, D_Boomerang), // Give No Boomerang
            nameof(radioButtonBlueBoomerang) => (0x1, Boomerang), // Give Blue Boomerang
            nameof(radioButtonRedBoomerang) => (0x2, Magical_Boomerang), // Give Red Boomerang
            _ => (0, null)
        };
        player.SetHasItemEquipment(BoomerangAddress, (byte)flag);
        pictureBoomerang.Image = image;
    }

    private void pictureHookshot_Click(object sender, EventArgs e) =>
        ToggleItem(HookshotAddress, 0x1, pictureHookshot, Hookshot, D_Hookshot);

    private void ToggleItem(int addr, int enabledVal, PictureBox picObj, Bitmap imgOn, Bitmap imgOff)
    {
        var player = GetCurrentSlotPlayer();
        if (player.GetItemEquipment(addr) == enabledVal)
        {
            player.SetHasItemEquipment(addr, 0x0); // Give the item if we don't already have it
            picObj.Image = imgOff;
        }
        else
        {
            player.SetHasItemEquipment(addr, (byte)enabledVal); // Take the item because we must already have it
            picObj.Image = imgOn;
        }
    }

    private void numericUpDownBombsHeld_ValueChanged(object sender, EventArgs e)
    {
        var player = GetCurrentSlotPlayer();
        player.SetHasItemEquipment(BombCountAddress,
            (byte)numericUpDownBombsHeld.Value); // Set the new bomb count value

        // Update the UI picture if necessary
        pictureBombs.Image = numericUpDownBombsHeld.Value <= 0
            ? D_Bomb
            : (Image)Bomb;
    }

    private void pictureBombs_Click(object sender, EventArgs e) => HideAllGroupBoxesExcept(groupBoxBombs);

    private void pictureMushPowd_Click(object sender, EventArgs e) => HideAllGroupBoxesExcept(groupBoxMushroomPowder);

    private void mushPowdRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(radioButtonNoMushPowd) => (0x0, D_Mushroom), // Give Neither Mushroom nor Powder
            nameof(radioButtonMushroom) => (0x1, Mushroom), // Give Mushroom
            nameof(radioButtonPowder) => (0x2, Magic_Powder), // Give Magic Powder
            _ => (0, null)
        };
        player.SetHasItemEquipment(MushroomPowderAddress, (byte)flag);
        pictureMushPowd.Image = image;
    }

    private void swordRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(radioButtonNoSword) => (0x0, D_Fighter_s_Sword), // Give No Sword
            nameof(radioButtonFighterSword) => (0x1, Fighter_s_Sword), // Give Fighter's Sword
            nameof(radioButtonMasterSword) => (0x2, Master_Sword), // Give Master Sword
            nameof(radioButtonTemperedSword) => (0x3, Tempered_Sword), // Give Tempered Sword
            nameof(radioButtonGoldenSword) => (0x4, Golden_Sword), // Give Golden Sword
            _ => (0, null)
        };
        player.SetHasItemEquipment(SwordAddress, (byte)flag);
        pictureSword.Image = image;
    }

    private void pictureSword_Click(object sender, EventArgs e) => HideAllGroupBoxesExcept(groupBoxSword);

    private void radioShield(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(radioButtonNoShield) => (0x0, D_Fighter_s_Shield), // Give No Shield
            nameof(radioButtonBlueShield) => (0x1, Fighter_s_Shield), // Give Fighter's Shield
            nameof(radioButtonHerosShield) => (0x2, Red_Shield), // Give Hero's Shield
            nameof(radioButtonMirrorShield) => (0x3, Mirror_Shield), // Give Mirror Shield
            _ => (0, null)
        };
        player.SetHasItemEquipment(ShieldAddress, (byte)flag);
        pictureShield.Image = image;
    }

    private void pictureShield_Click(object sender, EventArgs e) => HideAllGroupBoxesExcept(groupBoxShield);

    private void pictureMail_Click(object sender, EventArgs e) => HideAllGroupBoxesExcept(groupBoxMails);

    private void mailRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(radioButtonGreenMail) => (0x0, Green_Tunic), // Give Green Mail
            nameof(radioButtonBlueMail) => (0x1, Blue_Tunic), // Give Blue Mail
            nameof(radioButtonRedMail) => (0x2, Red_Tunic), // Give Red Mail
            _ => (0, null)
        };
        player.SetHasItemEquipment(ArmorAddress, (byte)flag);
        pictureMail.Image = image;
    }

    private void CheckForBottles()
    {
        var player = GetCurrentSlotPlayer();
        ItemManagementService.UpdateSelectedBottle(player);

        var inventoryBottleFill = ItemManagementService.GetInventoryBottleContents(player);
        inventoryBottleFill = ItemManagementService.NormalizeBottleContent(inventoryBottleFill);

        pictureBottles.Image = bottleContentsImg[bottleContents[inventoryBottleFill - 1]];
    }

    private void comboBoxBottle1_SelectionChangeCommitted(object sender, EventArgs e)
    {
        // Fill the bottle with the value the user selected in the UI; Remap to actual game values by referring to the bottleContents[] array
        var fillContents = bottleContents[comboBoxBottle1.SelectedIndex];

        // Update the picture so it represents what the bottle actually has
        pictureBottle1.Image = bottleContentsImg[fillContents];

        var player = GetCurrentSlotPlayer();
        player.SetHasItemEquipment(Bottle1ContentsAddress, (byte)fillContents);
        CheckForBottles();
    }

    private void pictureBottles_Click(object sender, EventArgs e) => HideAllGroupBoxesExcept(groupBoxBottles);

    private void comboBoxBottle2_SelectionChangeCommitted(object sender, EventArgs e)
    {
        // Fill the bottle with the value the user selected in the UI; Remap to actual game values by referring to the bottleContents[] array
        var fillContents = bottleContents[comboBoxBottle2.SelectedIndex];

        // Update the picture so it represents what the bottle actually has
        pictureBottle2.Image = bottleContentsImg[fillContents];

        var player = GetCurrentSlotPlayer();
        player.SetHasItemEquipment(Bottle2ContentsAddress, (byte)fillContents);
        CheckForBottles();
    }

    private void comboBoxBottle3_SelectionChangeCommitted(object sender, EventArgs e)
    {
        // Fill the bottle with the value the user selected in the UI; Remap to actual game values by referring to the bottleContents[] array
        var fillContents = bottleContents[comboBoxBottle3.SelectedIndex];

        // Update the picture so it represents what the bottle actually has
        pictureBottle3.Image = bottleContentsImg[fillContents];

        var player = GetCurrentSlotPlayer();
        player.SetHasItemEquipment(Bottle3ContentsAddress, (byte)fillContents);
        CheckForBottles();
    }

    private void comboBoxBottle4_SelectionChangeCommitted(object sender, EventArgs e)
    {
        // Fill the bottle with the value the user selected in the UI; Remap to actual game values by referring to the bottleContents[] array
        var fillContents = bottleContents[comboBoxBottle4.SelectedIndex];

        // Update the picture so it represents what the bottle actually has
        pictureBottle4.Image = bottleContentsImg[fillContents];

        var player = GetCurrentSlotPlayer();
        player.SetHasItemEquipment(Bottle4ContentsAddress, (byte)fillContents);
        CheckForBottles();
    }

    private void pictureBoots_Click(object sender, EventArgs e)
    {
        var player = GetCurrentSlotPlayer();
        var wasEnabled = player.GetItemEquipment(PegasusBootsAddress) == 1;

        ItemManagementService.TogglePegasusBoots(player);

        pictureBoots.Image = wasEnabled
            ? D_Pegasus_Boots
            : Pegasus_Boots;
    }

    private void pictureZorasFlippers_Click(object sender, EventArgs e)
    {
        var player = GetCurrentSlotPlayer();
        var wasEnabled = player.GetItemEquipment(ZorasFlippersAddress) == 1;

        ItemManagementService.ToggleZorasFlippers(player);

        pictureZorasFlippers.Image = wasEnabled
            ? D_Zora_s_Flippers
            : Zora_s_Flippers;
    }

    private static bool GetBit(byte b, int bitNumber)
    {
        bitNumber++;
        return (b & 1 << bitNumber - 1) != 0;
    }

    private void pictureMagicMirror_Click(object sender, EventArgs e) =>
        ToggleItem(MagicMirrorAddress, 0x2, pictureMagicMirror, Magic_Mirror, D_Magic_Mirror);

    private void pictureFireRod_Click(object sender, EventArgs e) =>
        ToggleItem(FireRodAddress, 0x1, pictureFireRod, Fire_Rod, D_Fire_Rod);

    private void pictureIceRod_Click(object sender, EventArgs e) =>
        ToggleItem(IceRodAddress, 0x1, pictureIceRod, Ice_Rod, D_Ice_Rod);

    private void pictureBombos_Click(object sender, EventArgs e) =>
        ToggleItem(BombosMedallionAddress, 0x1, pictureBombos, Bombos, D_Bombos);

    private void pictureEther_Click(object sender, EventArgs e) =>
        ToggleItem(EtherMedallionAddress, 0x1, pictureEther, Ether, D_Ether);

    private void pictureQuake_Click(object sender, EventArgs e) =>
        ToggleItem(QuakeMedallionAddress, 0x1, pictureQuake, Quake, D_Quake);

    private void pictureLamp_Click(object sender, EventArgs e) =>
        ToggleItem(LampAddress, 0x1, pictureLamp, Lamp, D_Lamp);

    private void pictureMagicHammer_Click(object sender, EventArgs e) =>
        ToggleItem(MagicHammerAddress, 0x1, pictureMagicHammer, Magic_Hammer, D_Magic_Hammer);

    private void pictureBugCatchingNet_Click(object sender, EventArgs e) =>
        ToggleItem(BugNetAddress, 0x1, pictureBugCatchingNet, Bug_Catching_Net, D_Bug_Catching_Net);

    private void pictureBookOfMudora_Click(object sender, EventArgs e) =>
        ToggleItem(BookAddress, 0x1, pictureBookOfMudora, Book_of_Mudora, D_Book_of_Mudora);

    private void pictureCaneOfSomaria_Click(object sender, EventArgs e) =>
        ToggleItem(CaneOfSomariaAddress, 0x1, pictureCaneOfSomaria, Cane_of_Somaria, D_Cane_of_Somaria);

    private void pictureCaneOfByrna_Click(object sender, EventArgs e) =>
        ToggleItem(CaneOfByrnaAddress, 0x1, pictureCaneOfByrna, Cane_of_Byrna, D_Cane_of_Byrna);

    private void pictureMagicCape_Click(object sender, EventArgs e) =>
        ToggleItem(MagicCapeAddress, 0x1, pictureMagicCape, Magic_Cape, D_Magic_Cape);

    private void pictureMoonPearl_Click(object sender, EventArgs e) =>
        ToggleItem(MoonPearlAddress, 0x1, pictureMoonPearl, Moon_Pearl, D_Moon_Pearl);

    private void numericUpDownHeartContainers_ValueChanged(object sender, EventArgs e)
    {
        GetSaveSlot().GetPlayer().SetHeartContainers((int)numericUpDownHeartContainers.Value);
        pictureBoxHeartContainerPreview.Invalidate();
    }

    private void numericUpDownMagic_ValueChanged(object sender, EventArgs e)
    {
        GetSaveSlot().GetPlayer().SetMagic((int)numericUpDownMagic.Value);
        pictureBoxMagicBar.Invalidate();
    }

    private void pictureShovelFlute_Click(object sender, EventArgs e) =>
        HideAllGroupBoxesExcept(groupBoxShovelFlute);

    private void picturePowerGlove_Click(object sender, EventArgs e) =>
        HideAllGroupBoxesExcept(groupBoxGloves);

    private void shovelFluteRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(radioButtonNoShovelOrFlute) => (0x0, D_Shovel), // Give neither Shovel nor Flute
            nameof(radioButtonShovel) => (0x1, Shovel), // Give Shovel
            nameof(radioButtonFlute) => (0x2, Flute), // Give Flute
            nameof(radioButtonFluteAndBird) => (0x3, Flute), // Give Flute and Bird
            _ => (0, null)
        };
        player.SetHasItemEquipment(ShovelFluteAddress, (byte)flag);
        pictureShovelFlute.Image = image;
    }

    private void gloveUpgradesRadio(object sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } btn)
        {
            return;
        }

        var player = GetCurrentSlotPlayer();
        var (flag, image) = btn.Name switch
        {
            nameof(radioButtonNoGloves) => (0x0, D_Power_Glove), // Give neither Power Glove nor Titan's Mitts
            nameof(radioButtonPowerGloves) => (0x1, Power_Glove), // Give Power Glove
            nameof(radioButtonTitansMitts) => (0x2, Titan_s_Mitt), // Give Titan's Mitts
            _ => (0, null)
        };
        player.SetHasItemEquipment(GlovesAddress, (byte)flag);
        picturePowerGlove.Image = image;
    }

    private void UpdateHeartPieceUI()
    {
        var heartPieces = GetSaveSlot().GetPlayer().GetHeartPieces();
        Image outImg = (heartPieces % 4) switch
        {
            1 => Piece_of_Heart_Quarter,
            2 => Piece_of_Heart_Half,
            3 => Piece_of_Heart_Three_Quarters,
            _ => Piece_of_Heart_Empty
        };
        pictureHeartPieces.Image = outImg;
        Refresh();
    }

    private void pictureHeartPieces_MouseClick(object sender, MouseEventArgs e)
    {
        var player = GetCurrentSlotPlayer();

        // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
        switch (e.Button)
        {
            case MouseButtons.Left:
                {
                    var (newContainers, newPieces) = ItemManagementService.IncrementHeartPiece(
                        player.GetHeartContainers(),
                        player.GetHeartPieces());

                    if (newContainers != player.GetHeartContainers())
                    {
                        player.SetHeartContainers(newContainers);
                        player.IncrementHeartPieces();
                    }
                    else if (newPieces != player.GetHeartPieces())
                    {
                        player.IncrementHeartPieces();
                    }

                    break;
                }
            case MouseButtons.Right:
                {
                    var (newContainers, newPieces) = ItemManagementService.DecrementHeartPiece(
                        player.GetHeartContainers(),
                        player.GetHeartPieces());

                    if (newContainers != player.GetHeartContainers())
                    {
                        player.SetHeartContainers(newContainers);
                        player.DecrementHeartPieces();
                    }
                    else if (newPieces != player.GetHeartPieces())
                    {
                        player.DecrementHeartPieces();
                    }

                    break;
                }
            default:
                throw new ArgumentOutOfRangeException($"{nameof(e)}.{nameof(e.Button)}");
        }

        UpdateHeartPieceUI();
        numericUpDownHeartContainers.Value = player.GetHeartContainers();
    }

    private void ToggleCrystalPendant(bool isCrystal, int _val)
    {
        if (!isCrystal)
        {
            GetSaveSlot().TogglePendant(_val);
        }
        else
        {
            GetSaveSlot().ToggleCrystal(_val);
        }
    }

    private void pictureGreenPendant_Click(object sender, EventArgs e)
    {
        var _pendants = GetSaveSlot().GetPendants();

        pictureGreenPendant.Image = GetBit(_pendants, GreenPendantAddress)
            ? Clear_Pendant
            : (Image)Green_Pendant;

        ToggleCrystalPendant(false, GreenPendantAddress);
    }

    private void pictureBluePendant_Click(object sender, EventArgs e)
    {
        var _pendants = GetSaveSlot().GetPendants();

        pictureBluePendant.Image = GetBit(_pendants, BluePendantAddress)
            ? Clear_Pendant
            : (Image)Blue_Pendant;

        ToggleCrystalPendant(false, BluePendantAddress);
    }

    private void pictureRedPendant_Click(object sender, EventArgs e)
    {
        var _pendants = GetSaveSlot().GetPendants();

        pictureRedPendant.Image = GetBit(_pendants, RedPendantAddress)
            ? Clear_Pendant
            : (Image)Red_Pendant;

        ToggleCrystalPendant(false, RedPendantAddress);
    }

    private void pictureCrystalPoD_Click(object sender, EventArgs e)
    {
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalPoD.Image = GetBit(_crystals, CrystalPoD)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        ToggleCrystalPendant(true, CrystalPoD);
    }

    private void pictureCrystalSP_Click(object sender, EventArgs e)
    {
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalSP.Image = GetBit(_crystals, CrystalSPAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        ToggleCrystalPendant(true, CrystalSPAddress);
    }

    private void pictureCrystalSW_Click(object sender, EventArgs e)
    {
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalSW.Image = GetBit(_crystals, CrystalSWAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        ToggleCrystalPendant(true, CrystalSWAddress);
    }

    private void pictureCrystalTT_Click(object sender, EventArgs e)
    {
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalTT.Image = GetBit(_crystals, CrystalTTAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        ToggleCrystalPendant(true, CrystalTTAddress);
    }

    private void pictureCrystalIP_Click(object sender, EventArgs e)
    {
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalIP.Image = GetBit(_crystals, CrystalIPAddress)
            ? Clear_Crystal
            : (Image)Red_Crystal;

        ToggleCrystalPendant(true, CrystalIPAddress);
    }

    private void pictureCrystalMM_Click(object sender, EventArgs e)
    {
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalMM.Image = GetBit(_crystals, CrystalMMAddress)
            ? Clear_Crystal
            : (Image)Red_Crystal;

        ToggleCrystalPendant(true, CrystalMMAddress);
    }

    private void pictureCrystalTR_Click(object sender, EventArgs e)
    {
        var _crystals = GetSaveSlot().GetCrystals();

        pictureCrystalTR.Image = GetBit(_crystals, CrystalTRAddress)
            ? Clear_Crystal
            : (Image)Blue_Crystal;

        ToggleCrystalPendant(true, CrystalTRAddress);
    }

    private void pictureBoxMagicBar_Click(object sender, EventArgs e)
    {
        var currentUpgrade = GetCurrentSlotPlayer().GetCurrMagicUpgrade();
        SetMagicUpgrade(ItemManagementService.CycleMagicUpgrade(currentUpgrade));
    }

    private void SetMagicUpgrade(int upgrade)
    {
        GetCurrentSlotPlayer().SetMagicUpgrade(upgrade);
        UpdateMagicUpgradeUI(upgrade);
        pictureBoxMagicBar.Invalidate();
    }

    private void UpdateMagicUpgradeUI(int upgrade)
    {
        magicUpgradeChoice.SelectedIndex = upgrade is 0 or 1 or 2 ? upgrade : 0;
        textQuarterMagic.Visible = upgrade == 2;
    }

    private void numericUpDownBombUpgrades_ValueChanged(object sender, EventArgs e)
    {
        // Get the player
        var player = GetCurrentSlotPlayer();
        player.SetCurrBombUpgrades((int)numericUpDownBombUpgrades.Value);

        // Update Max bombs
        UpdateBombsMax();
        var _bombCount = numericUpDownBombsHeld.Value;
        if (_bombCount > numericUpDownBombsHeld.Maximum)
        {
            _bombCount = (int)numericUpDownBombsHeld.Maximum;
        }

        numericUpDownBombsHeld.Value = _bombCount;
    }

    private void numericUpDownArrowUpgrades_ValueChanged(object sender, EventArgs e)
    {
        // Get the player
        var player = GetCurrentSlotPlayer();
        player.SetCurrArrowUpgrades((int)numericUpDownArrowUpgrades.Value);

        // Update Max arrows
        UpdateArrowsMax();
        var _bombCount = numericUpDownArrowsHeld.Value;
        if (_bombCount > numericUpDownArrowsHeld.Maximum)
        {
            _bombCount = (int)numericUpDownArrowsHeld.Maximum;
        }

        numericUpDownArrowsHeld.Value = _bombCount;
    }

    private void buttonResetDeaths_Click(object sender, EventArgs e)
    {
        var savslot = GetSaveSlot();
        var dialogResult = MessageBox.Show("Reset all deaths/saves for this save file?", "Reset Deaths/Saves?",
            MessageBoxButtons.YesNo);
        if (dialogResult != DialogResult.Yes)
        {
            return;
        }

        var postGame = MessageBox.Show("Show the deaths on the File Select Screen?", "Show on File Select Screen?",
            MessageBoxButtons.YesNo);
        savslot.ResetFileDeaths(postGame != DialogResult.No);
    }
}
