namespace ALTTPSRAMEditor;

public partial class MainForm
{
    private GroupBox[] itemPanels = [];

    private void ConfigureEditorControls()
    {
        itemPanels =
        [
            groupItemDetails, groupBoxBowConfig, groupBoxBoomerangConfig, groupBoxBombs, groupBoxMushroomPowder,
            groupBoxSword, groupBoxShield, groupBoxMails, groupBoxBottles, groupBoxGloves, groupBoxShovelFlute
        ];

        groupFileSelect.TabIndex = 1;
        groupPlayer.TabIndex = 2;
        groupInventory.TabIndex = 3;
        groupPendantsCrystals.TabIndex = 4;
        groupBoxHUD.TabIndex = 5;
        foreach (var panel in itemPanels)
        {
            panel.TabIndex = 6;
        }

        helperText.TextChanged += (_, _) => editorTips.SetToolTip(helperText, helperText.Text);
        playerNamePreview.Paint += PaintPlayerName;
        pictureBoxHeartContainerPreview.Paint += PaintHeartPreview;
        pictureBoxMagicBar.Paint += PaintMagicPreview;
        magicUpgradeChoice.SelectionChangeCommitted += (_, _) => SetMagicUpgrade(magicUpgradeChoice.SelectedIndex);

        ConfigureIcon(pictureBow, "Bow and arrows", "Configure bow and arrows");
        ConfigureIcon(pictureBoomerang, "Boomerang", "Choose a boomerang");
        ConfigureIcon(pictureHookshot, "Hookshot");
        ConfigureIcon(pictureBombs, "Bombs", "Configure bomb count and upgrades");
        ConfigureIcon(pictureMushPowd, "Mushroom and magic powder", "Choose mushroom or magic powder");
        ConfigureIcon(pictureFireRod, "Fire Rod");
        ConfigureIcon(pictureIceRod, "Ice Rod");
        ConfigureIcon(pictureBombos, "Bombos");
        ConfigureIcon(pictureEther, "Ether");
        ConfigureIcon(pictureQuake, "Quake");
        ConfigureIcon(pictureLamp, "Lamp");
        ConfigureIcon(pictureMagicHammer, "Magic Hammer");
        ConfigureIcon(pictureShovelFlute, "Shovel and flute", "Choose shovel or flute");
        ConfigureIcon(pictureBugCatchingNet, "Bug-Catching Net");
        ConfigureIcon(pictureBookOfMudora, "Book of Mudora");
        ConfigureIcon(pictureBottles, "Bottles", "Edit bottle contents");
        ConfigureIcon(pictureCaneOfSomaria, "Cane of Somaria");
        ConfigureIcon(pictureCaneOfByrna, "Cane of Byrna");
        ConfigureIcon(pictureMagicCape, "Magic Cape");
        ConfigureIcon(pictureMagicMirror, "Magic Mirror");
        ConfigureIcon(pictureBoots, "Pegasus Boots");
        ConfigureIcon(picturePowerGlove, "Gloves", "Choose gloves");
        ConfigureIcon(pictureZorasFlippers, "Zora’s Flippers");
        ConfigureIcon(pictureMoonPearl, "Moon Pearl");
        ConfigureIcon(pictureHeartPieces, "Heart pieces", "Add a piece with left click or Space. Remove one with right click or Shift+Space.");
        ConfigureIcon(pictureSword, "Sword", "Choose a sword");
        ConfigureIcon(pictureShield, "Shield", "Choose a shield");
        ConfigureIcon(pictureMail, "Mail", "Choose armor");

        ConfigureIcon(pictureRedPendant, "Red Pendant");
        ConfigureIcon(pictureBluePendant, "Blue Pendant");
        ConfigureIcon(pictureGreenPendant, "Green Pendant");
        ConfigureIcon(pictureCrystalMM, "Misery Mire crystal");
        ConfigureIcon(pictureCrystalPoD, "Palace of Darkness crystal");
        ConfigureIcon(pictureCrystalIP, "Ice Palace crystal");
        ConfigureIcon(pictureCrystalTR, "Turtle Rock crystal");
        ConfigureIcon(pictureCrystalSP, "Swamp Palace crystal");
        ConfigureIcon(pictureCrystalTT, "Thieves’ Town crystal");
        ConfigureIcon(pictureCrystalSW, "Skull Woods crystal");
        ConfigureIcon(pictureBoxMagicBar, "Magic upgrade", "Cycle normal, half and quarter magic");
        editorTips.SetToolTip(numericUpDownHeartContainers, "Health capacity in game units. Eight units fill one heart.");
        numericUpDownHeartContainers.AccessibleName = "Health capacity";
        numericUpDownMagic.AccessibleName = "Magic";
        numericUpDownRupeeCounter.AccessibleName = "Rupees";
        editorTips.SetToolTip(buttonWrite, "Paste a copied slot into a different slot. This does not save the SRAM file.");
        Disposed += (_, _) => editorTips.Dispose();
    }

    private void ConfigureIcon(PictureBox picture, string label, string? help = null)
    {
        ((PixelArtPictureBox)picture).EnableInteraction(label);
        editorTips.SetToolTip(picture, help ?? $"Toggle {label}");
    }

    private void HideAllGroupBoxesExcept(GroupBox currentGroupBox)
    {
        foreach (var panel in itemPanels)
        {
            panel.Visible = panel == currentGroupBox;
        }
    }
}
