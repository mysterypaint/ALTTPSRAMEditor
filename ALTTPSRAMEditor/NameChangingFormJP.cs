// ReSharper disable LocalizableElement

namespace ALTTPSRAMEditor;

[SuppressMessage("Interoperability", "CA1416:Validate platform compatibility",
    Justification = "This is a Windows Forms application.")]
[SuppressMessage("Style", "IDE1006:Naming Styles")]
public partial class NameChangingFormJp : NameEditorForm
{
    private readonly char[] currName;
    private readonly Dictionary<char, int> jpChar;
    private readonly MainForm mainForm;
    private int charPos;
    private readonly Bitmap jpFnt = jpn_font;

    public NameChangingFormJp(MainForm mainForm)
    {
        InitializeComponent();
        ConfigureArtwork(pictureJPCharHeart, kbdJPMoveLeft, kbdJPMoveRight, kbdJPSpace, kbdJPEnd);
        this.mainForm = mainForm;
        jpChar = mainForm.TextCharacterData.JpChar;
        currName = CreateNameBuffer(mainForm.GetPlayerName(), SaveRegion.JPN);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Left:
                MoveCursor(-1);
                return true;
            case Keys.Right:
                MoveCursor(1);
                return true;
            case Keys.Back:
                MoveCursor(-1);
                currName[charPos] = '　';
                UpdateDisplayName();
                return true;
            case Keys.Delete:
                currName[charPos] = '　';
                UpdateDisplayName();
                return true;
            case Keys.Enter:
                ApplyName();
                return true;
            case Keys.Escape:
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        var character = TextCharacterData.NormalizePlayerNameCharacter(e.KeyChar, SaveRegion.JPN);
        if (jpChar.ContainsKey(character))
        {
            TypeChar(character);
            e.Handled = true;
        }

        base.OnKeyPress(e);
    }

    private void NameChangingFormJp_Load(object sender, EventArgs e)
    {
        // Draw the name to the screen
        UpdateDisplayName();

        // Hiragana
        SetGlyph(kbdHiraganaCharA, jpFnt, 05, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharI, jpFnt, 06, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharU, jpFnt, 07, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharE, jpFnt, 08, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharO, jpFnt, 09, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharKa, jpFnt, 10, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharKi, jpFnt, 11, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharKu, jpFnt, 12, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharKe, jpFnt, 13, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharKo, jpFnt, 14, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharSa, jpFnt, 15, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharShi, jpFnt, 16, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSu, jpFnt, 17, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSe, jpFnt, 18, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSo, jpFnt, 19, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharTa, jpFnt, 20, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharChi, jpFnt, 21, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharTsu, jpFnt, 22, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharTe, jpFnt, 23, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharTo, jpFnt, 24, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharNa, jpFnt, 25, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharNi, jpFnt, 26, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharNu, jpFnt, 27, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharNe, jpFnt, 28, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharNo, jpFnt, 29, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharHa, jpFnt, 30, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharHi, jpFnt, 31, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharFu, jpFnt, 32, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharHe, jpFnt, 33, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharHo, jpFnt, 34, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharMa, jpFnt, 35, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharMi, jpFnt, 36, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharMu, jpFnt, 37, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharMe, jpFnt, 38, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharMo, jpFnt, 39, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharYa, jpFnt, 40, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharYu, jpFnt, 42, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharYo, jpFnt, 44, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharRa, jpFnt, 45, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharRi, jpFnt, 46, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharRu, jpFnt, 47, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharRe, jpFnt, 48, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharRo, jpFnt, 49, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharWa, jpFnt, 50, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharWo, jpFnt, 51, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharN, jpFnt, 52, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharHyphen, jpFnt, 54, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharGa, jpFnt, 55, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharGi, jpFnt, 56, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharGu, jpFnt, 57, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharGe, jpFnt, 58, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharGo, jpFnt, 59, SaveRegion.JPN);


        SetGlyph(kbdHiraganaCharZa, jpFnt, 60, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharJi, jpFnt, 61, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharZu, jpFnt, 62, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharZe, jpFnt, 63, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharZo, jpFnt, 64, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharDa, jpFnt, 65, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharDi, jpFnt, 66, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharDu, jpFnt, 67, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharDe, jpFnt, 68, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharDo, jpFnt, 69, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharBa, jpFnt, 70, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharBi, jpFnt, 71, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharBu, jpFnt, 72, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharBe, jpFnt, 73, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharBo, jpFnt, 74, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharPa, jpFnt, 75, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharPi, jpFnt, 76, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharPu, jpFnt, 77, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharPe, jpFnt, 78, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharPo, jpFnt, 79, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharSmallA, jpFnt, 80, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSmallI, jpFnt, 81, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSmallU, jpFnt, 82, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSmallE, jpFnt, 83, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSmallO, jpFnt, 84, SaveRegion.JPN);

        SetGlyph(kbdHiraganaCharSmallYa, jpFnt, 85, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSmallYu, jpFnt, 86, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSmallYo, jpFnt, 87, SaveRegion.JPN);
        SetGlyph(kbdHiraganaCharSmallTsu, jpFnt, 89, SaveRegion.JPN);

        // Katakana

        SetGlyph(kbdKatakanaCharA, jpFnt, 95, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharI, jpFnt, 96, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharU, jpFnt, 97, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharE, jpFnt, 98, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharO, jpFnt, 99, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharKa, jpFnt, 100, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharKi, jpFnt, 101, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharKu, jpFnt, 102, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharKe, jpFnt, 103, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharKo, jpFnt, 104, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharSa, jpFnt, 105, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharShi, jpFnt, 106, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSu, jpFnt, 107, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSe, jpFnt, 108, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSo, jpFnt, 109, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharTa, jpFnt, 110, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharChi, jpFnt, 111, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharTsu, jpFnt, 112, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharTe, jpFnt, 113, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharTo, jpFnt, 114, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharNa, jpFnt, 115, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharNi, jpFnt, 116, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharNu, jpFnt, 117, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharNe, jpFnt, 118, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharNo, jpFnt, 119, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharHa, jpFnt, 120, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharHi, jpFnt, 121, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharFu, jpFnt, 122, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharHe, jpFnt, 123, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharHo, jpFnt, 124, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharMa, jpFnt, 125, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharMi, jpFnt, 126, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharMu, jpFnt, 127, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharMe, jpFnt, 128, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharMo, jpFnt, 129, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharYa, jpFnt, 130, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharYu, jpFnt, 132, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharYo, jpFnt, 134, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharRa, jpFnt, 135, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharRi, jpFnt, 136, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharRu, jpFnt, 137, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharRe, jpFnt, 138, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharRo, jpFnt, 139, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharWa, jpFnt, 140, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharWo, jpFnt, 141, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharN, jpFnt, 142, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharHyphen, jpFnt, 144, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharGa, jpFnt, 145, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharGi, jpFnt, 146, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharGu, jpFnt, 147, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharGe, jpFnt, 148, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharGo, jpFnt, 149, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharZa, jpFnt, 150, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharJi, jpFnt, 151, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharZu, jpFnt, 152, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharZe, jpFnt, 153, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharZo, jpFnt, 154, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharDa, jpFnt, 155, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharDi, jpFnt, 156, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharDu, jpFnt, 157, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharDe, jpFnt, 158, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharDo, jpFnt, 159, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharBa, jpFnt, 160, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharBi, jpFnt, 161, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharBu, jpFnt, 162, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharBe, jpFnt, 163, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharBo, jpFnt, 164, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharPa, jpFnt, 165, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharPi, jpFnt, 166, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharPu, jpFnt, 167, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharPe, jpFnt, 168, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharPo, jpFnt, 169, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharSmallA, jpFnt, 170, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSmallI, jpFnt, 171, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSmallU, jpFnt, 172, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSmallE, jpFnt, 173, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSmallO, jpFnt, 174, SaveRegion.JPN);

        SetGlyph(kbdKatakanaCharSmallYa, jpFnt, 175, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSmallYu, jpFnt, 176, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSmallYo, jpFnt, 177, SaveRegion.JPN);
        SetGlyph(kbdKatakanaCharSmallTsu, jpFnt, 179, SaveRegion.JPN);

        // Romaji

        SetGlyph(kbdRomajiCharA, jpFnt, 180, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharB, jpFnt, 181, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharC, jpFnt, 182, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharD, jpFnt, 183, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharE, jpFnt, 184, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharF, jpFnt, 185, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharG, jpFnt, 186, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharH, jpFnt, 187, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharI, jpFnt, 188, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharJ, jpFnt, 189, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharK, jpFnt, 190, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharL, jpFnt, 191, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharM, jpFnt, 192, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharN, jpFnt, 193, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharO, jpFnt, 194, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharP, jpFnt, 195, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharQ, jpFnt, 196, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharR, jpFnt, 197, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharS, jpFnt, 198, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharT, jpFnt, 199, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharU, jpFnt, 200, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharV, jpFnt, 201, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharW, jpFnt, 202, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharX, jpFnt, 203, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharY, jpFnt, 204, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharZ, jpFnt, 205, SaveRegion.JPN);

        SetGlyph(kbdRomajiCharHyphen, jpFnt, 206, SaveRegion.JPN);
        SetGlyph(kbdRomajiCharTilde, jpFnt, 207, SaveRegion.JPN);

        SetGlyph(kbdJPMoveLeft, jpFnt, 90, SaveRegion.JPN);
        SetGlyph(kbdJPMoveRight, jpFnt, 91, SaveRegion.JPN);
        Refresh();
    }

    private void UpdateDisplayName()
    {
        SetGlyph(pictureJPNameChar0, jpFnt, jpChar.GetValueOrDefault(currName[0], jpChar['　']), SaveRegion.JPN);
        SetGlyph(pictureJPNameChar1, jpFnt, jpChar.GetValueOrDefault(currName[1], jpChar['　']), SaveRegion.JPN);
        SetGlyph(pictureJPNameChar2, jpFnt, jpChar.GetValueOrDefault(currName[2], jpChar['　']), SaveRegion.JPN);
        SetGlyph(pictureJPNameChar3, jpFnt, jpChar.GetValueOrDefault(currName[3], jpChar['　']), SaveRegion.JPN);

        PositionCursor(pictureJPCharHeart, charPos);
    }

    private void TypeChar(char c)
    {
        currName[charPos] = c;

        MoveCursor(1);
        UpdateDisplayName();
    }

    private void MoveCursor(int step)
    {
        charPos = (charPos + step + currName.Length) % currName.Length;
        PositionCursor(pictureJPCharHeart, charPos);
    }

    private void kbdJpMoveLeft_Click(object sender, EventArgs e) => MoveCursor(-1);

    private void kbdJpMoveRight_Click(object sender, EventArgs e) => MoveCursor(1);

    private void KbdJpChar_Click(object sender, EventArgs e)
    {
        char? charToType = (sender as PictureBox)?.Name switch
        {
            nameof(kbdHiraganaCharA) => 'あ',
            nameof(kbdHiraganaCharI) => 'い',
            nameof(kbdHiraganaCharU) => 'う',
            nameof(kbdHiraganaCharE) => 'え',
            nameof(kbdHiraganaCharO) => 'お',
            nameof(kbdHiraganaCharKa) => 'か',
            nameof(kbdHiraganaCharKi) => 'き',
            nameof(kbdHiraganaCharKu) => 'く',
            nameof(kbdHiraganaCharKe) => 'け',
            nameof(kbdHiraganaCharKo) => 'こ',
            nameof(kbdHiraganaCharSa) => 'さ',
            nameof(kbdHiraganaCharShi) => 'し',
            nameof(kbdHiraganaCharSu) => 'す',
            nameof(kbdHiraganaCharSe) => 'せ',
            nameof(kbdHiraganaCharSo) => 'そ',
            nameof(kbdHiraganaCharTa) => 'た',
            nameof(kbdHiraganaCharChi) => 'ち',
            nameof(kbdHiraganaCharTsu) => 'つ',
            nameof(kbdHiraganaCharTe) => 'て',
            nameof(kbdHiraganaCharTo) => 'と',
            nameof(kbdHiraganaCharNa) => 'な',
            nameof(kbdHiraganaCharNi) => 'に',
            nameof(kbdHiraganaCharNu) => 'ぬ',
            nameof(kbdHiraganaCharNe) => 'ね',
            nameof(kbdHiraganaCharNo) => 'の',
            nameof(kbdHiraganaCharHa) => 'は',
            nameof(kbdHiraganaCharHi) => 'ひ',
            nameof(kbdHiraganaCharFu) => 'ふ',
            nameof(kbdHiraganaCharHe) => 'へ',
            nameof(kbdHiraganaCharHo) => 'ほ',
            nameof(kbdHiraganaCharMa) => 'ま',
            nameof(kbdHiraganaCharMi) => 'み',
            nameof(kbdHiraganaCharMu) => 'む',
            nameof(kbdHiraganaCharMe) => 'め',
            nameof(kbdHiraganaCharMo) => 'も',
            nameof(kbdHiraganaCharYa) => 'や',
            nameof(kbdHiraganaCharYu) => 'ゆ',
            nameof(kbdHiraganaCharYo) => 'よ',
            nameof(kbdHiraganaCharRa) => 'ら',
            nameof(kbdHiraganaCharRi) => 'り',
            nameof(kbdHiraganaCharRu) => 'る',
            nameof(kbdHiraganaCharRe) => 'れ',
            nameof(kbdHiraganaCharRo) => 'ろ',
            nameof(kbdHiraganaCharWa) => 'わ',
            nameof(kbdHiraganaCharWo) => 'を',
            nameof(kbdHiraganaCharN) => 'ん',

            nameof(kbdHiraganaCharHyphen) => 'ー',

            nameof(kbdHiraganaCharGa) => 'が',
            nameof(kbdHiraganaCharGi) => 'ぎ',
            nameof(kbdHiraganaCharGu) => 'ぐ',
            nameof(kbdHiraganaCharGe) => 'げ',
            nameof(kbdHiraganaCharGo) => 'ご',
            nameof(kbdHiraganaCharZa) => 'ざ',
            nameof(kbdHiraganaCharJi) => 'じ',
            nameof(kbdHiraganaCharZu) => 'ず',
            nameof(kbdHiraganaCharZe) => 'ぜ',
            nameof(kbdHiraganaCharZo) => 'ぞ',
            nameof(kbdHiraganaCharDa) => 'だ',
            nameof(kbdHiraganaCharDi) => 'ぢ',
            nameof(kbdHiraganaCharDu) => 'づ',
            nameof(kbdHiraganaCharDe) => 'で',
            nameof(kbdHiraganaCharDo) => 'ど',
            nameof(kbdHiraganaCharBa) => 'ば',
            nameof(kbdHiraganaCharBi) => 'び',
            nameof(kbdHiraganaCharBu) => 'ぶ',
            nameof(kbdHiraganaCharBe) => 'べ',
            nameof(kbdHiraganaCharBo) => 'ぼ',
            nameof(kbdHiraganaCharPa) => 'ぱ',
            nameof(kbdHiraganaCharPi) => 'ぴ',
            nameof(kbdHiraganaCharPu) => 'ぷ',
            nameof(kbdHiraganaCharPe) => 'ぺ',
            nameof(kbdHiraganaCharPo) => 'ぽ',

            nameof(kbdHiraganaCharSmallA) => 'ぁ',
            nameof(kbdHiraganaCharSmallI) => 'ぃ',
            nameof(kbdHiraganaCharSmallU) => 'ぅ',
            nameof(kbdHiraganaCharSmallE) => 'ぇ',
            nameof(kbdHiraganaCharSmallO) => 'ぉ',
            nameof(kbdHiraganaCharSmallYa) => 'ゃ',
            nameof(kbdHiraganaCharSmallYu) => 'ゅ',
            nameof(kbdHiraganaCharSmallYo) => 'ょ',
            nameof(kbdHiraganaCharSmallTsu) => 'っ',

            nameof(kbdKatakanaCharA) => 'ア',
            nameof(kbdKatakanaCharI) => 'イ',
            nameof(kbdKatakanaCharU) => 'ウ',
            nameof(kbdKatakanaCharE) => 'エ',
            nameof(kbdKatakanaCharO) => 'オ',
            nameof(kbdKatakanaCharKa) => 'カ',
            nameof(kbdKatakanaCharKi) => 'キ',
            nameof(kbdKatakanaCharKu) => 'ク',
            nameof(kbdKatakanaCharKe) => 'ケ',
            nameof(kbdKatakanaCharKo) => 'コ',
            nameof(kbdKatakanaCharSa) => 'サ',
            nameof(kbdKatakanaCharShi) => 'シ',
            nameof(kbdKatakanaCharSu) => 'ス',
            nameof(kbdKatakanaCharSe) => 'セ',
            nameof(kbdKatakanaCharSo) => 'ソ',
            nameof(kbdKatakanaCharTa) => 'タ',
            nameof(kbdKatakanaCharChi) => 'チ',
            nameof(kbdKatakanaCharTsu) => 'ツ',
            nameof(kbdKatakanaCharTe) => 'テ',
            nameof(kbdKatakanaCharTo) => 'ト',
            nameof(kbdKatakanaCharNa) => 'ナ',
            nameof(kbdKatakanaCharNi) => 'ニ',
            nameof(kbdKatakanaCharNu) => 'ヌ',
            nameof(kbdKatakanaCharNe) => 'ネ',
            nameof(kbdKatakanaCharNo) => 'ノ',
            nameof(kbdKatakanaCharHa) => 'ハ',
            nameof(kbdKatakanaCharHi) => 'ヒ',
            nameof(kbdKatakanaCharFu) => 'フ',
            nameof(kbdKatakanaCharHe) => 'ヘ',
            nameof(kbdKatakanaCharHo) => 'ホ',
            nameof(kbdKatakanaCharMa) => 'マ',
            nameof(kbdKatakanaCharMi) => 'ミ',
            nameof(kbdKatakanaCharMu) => 'ム',
            nameof(kbdKatakanaCharMe) => 'メ',
            nameof(kbdKatakanaCharMo) => 'モ',
            nameof(kbdKatakanaCharYa) => 'ヤ',
            nameof(kbdKatakanaCharYu) => 'ユ',
            nameof(kbdKatakanaCharYo) => 'ヨ',
            nameof(kbdKatakanaCharRa) => 'ラ',
            nameof(kbdKatakanaCharRi) => 'リ',
            nameof(kbdKatakanaCharRu) => 'ル',
            nameof(kbdKatakanaCharRe) => 'レ',
            nameof(kbdKatakanaCharRo) => 'ロ',
            nameof(kbdKatakanaCharWa) => 'ワ',
            nameof(kbdKatakanaCharWo) => 'ヲ',
            nameof(kbdKatakanaCharN) => 'ン',

            nameof(kbdKatakanaCharHyphen) => 'ー',

            nameof(kbdKatakanaCharGa) => 'ガ',
            nameof(kbdKatakanaCharGi) => 'ギ',
            nameof(kbdKatakanaCharGu) => 'グ',
            nameof(kbdKatakanaCharGe) => 'ゲ',
            nameof(kbdKatakanaCharGo) => 'ゴ',
            nameof(kbdKatakanaCharZa) => 'ザ',
            nameof(kbdKatakanaCharJi) => 'ジ',
            nameof(kbdKatakanaCharZu) => 'ズ',
            nameof(kbdKatakanaCharZe) => 'ゼ',
            nameof(kbdKatakanaCharZo) => 'ゾ',
            nameof(kbdKatakanaCharDa) => 'ダ',
            nameof(kbdKatakanaCharDi) => 'ヂ',
            nameof(kbdKatakanaCharDu) => 'ヅ',
            nameof(kbdKatakanaCharDe) => 'デ',
            nameof(kbdKatakanaCharDo) => 'ド',
            nameof(kbdKatakanaCharBa) => 'バ',
            nameof(kbdKatakanaCharBi) => 'ビ',
            nameof(kbdKatakanaCharBu) => 'ブ',
            nameof(kbdKatakanaCharBe) => 'ベ',
            nameof(kbdKatakanaCharBo) => 'ボ',
            nameof(kbdKatakanaCharPa) => 'パ',
            nameof(kbdKatakanaCharPi) => 'ピ',
            nameof(kbdKatakanaCharPu) => 'プ',
            nameof(kbdKatakanaCharPe) => 'ペ',
            nameof(kbdKatakanaCharPo) => 'ポ',

            nameof(kbdKatakanaCharSmallA) => 'ァ',
            nameof(kbdKatakanaCharSmallI) => 'ィ',
            nameof(kbdKatakanaCharSmallU) => 'ゥ',
            nameof(kbdKatakanaCharSmallE) => 'ェ',
            nameof(kbdKatakanaCharSmallO) => 'ォ',
            nameof(kbdKatakanaCharSmallYa) => 'ャ',
            nameof(kbdKatakanaCharSmallYu) => 'ュ',
            nameof(kbdKatakanaCharSmallYo) => 'ョ',
            nameof(kbdKatakanaCharSmallTsu) => 'ッ',

            nameof(kbdRomajiCharA) => 'A',
            nameof(kbdRomajiCharB) => 'B',
            nameof(kbdRomajiCharC) => 'C',
            nameof(kbdRomajiCharD) => 'D',
            nameof(kbdRomajiCharE) => 'E',
            nameof(kbdRomajiCharF) => 'F',
            nameof(kbdRomajiCharG) => 'G',
            nameof(kbdRomajiCharH) => 'H',
            nameof(kbdRomajiCharI) => 'I',
            nameof(kbdRomajiCharJ) => 'J',
            nameof(kbdRomajiCharK) => 'K',
            nameof(kbdRomajiCharL) => 'L',
            nameof(kbdRomajiCharM) => 'M',
            nameof(kbdRomajiCharN) => 'N',
            nameof(kbdRomajiCharO) => 'O',
            nameof(kbdRomajiCharP) => 'P',
            nameof(kbdRomajiCharQ) => 'Q',
            nameof(kbdRomajiCharR) => 'R',
            nameof(kbdRomajiCharS) => 'S',
            nameof(kbdRomajiCharT) => 'T',
            nameof(kbdRomajiCharU) => 'U',
            nameof(kbdRomajiCharV) => 'V',
            nameof(kbdRomajiCharW) => 'W',
            nameof(kbdRomajiCharX) => 'X',
            nameof(kbdRomajiCharY) => 'Y',
            nameof(kbdRomajiCharZ) => 'Z',

            nameof(kbdRomajiCharHyphen) => 'ー',
            nameof(kbdRomajiCharTilde) => '~',

            nameof(kbdJPSpace) => '　',

            _ => null
        };
        if (charToType is not null)
        {
            TypeChar(charToType.Value);
        }
    }

    private void kbdJpEnd_Click(object sender, EventArgs e) => ApplyName();

    private void ApplyName() => ApplyNameToSlot(mainForm, currName);
}
