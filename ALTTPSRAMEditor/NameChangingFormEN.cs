// ReSharper disable LocalizableElement

namespace ALTTPSRAMEditor;

[SuppressMessage("Interoperability", "CA1416:Validate platform compatibility",
    Justification = "This is a Windows Forms application.")]
[SuppressMessage("Style", "IDE1006:Naming Styles")]
public partial class NameChangingFormEn : NameEditorForm
{
    private readonly char[] currName;
    private readonly Dictionary<char, int> enChar;
    private readonly MainForm mainForm;
    private int charPos;
    private readonly Bitmap enFnt = en_font;

    public NameChangingFormEn(MainForm mainForm)
    {
        InitializeComponent();
        ConfigureArtwork(pictureENCharHeart, kbdENMoveLeft, kbdENMoveRight, kbdENSpace, kbdENEnd);
        this.mainForm = mainForm;
        enChar = mainForm.TextCharacterData.EnChar;
        currName = CreateNameBuffer(mainForm.GetPlayerName(), SaveRegion.USA);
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
                currName[charPos] = ' ';
                UpdateDisplayName();
                return true;
            case Keys.Delete:
                currName[charPos] = ' ';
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
        var character = e.KeyChar;
        if (enChar.ContainsKey(character))
        {
            TypeChar(character);
            e.Handled = true;
        }

        base.OnKeyPress(e);
    }

    private void NameChangingFormEn_Load(object sender, EventArgs e)
    {
        // Draw the name to the screen
        UpdateDisplayName();

        SetGlyph(kbdENCharA, enFnt, 01, SaveRegion.USA);
        SetGlyph(kbdENCharB, enFnt, 02, SaveRegion.USA);
        SetGlyph(kbdENCharC, enFnt, 03, SaveRegion.USA);
        SetGlyph(kbdENCharD, enFnt, 04, SaveRegion.USA);
        SetGlyph(kbdENCharE, enFnt, 05, SaveRegion.USA);
        SetGlyph(kbdENCharF, enFnt, 06, SaveRegion.USA);
        SetGlyph(kbdENCharG, enFnt, 07, SaveRegion.USA);
        SetGlyph(kbdENCharH, enFnt, 08, SaveRegion.USA);
        SetGlyph(kbdENCharI, enFnt, 09, SaveRegion.USA);
        SetGlyph(kbdENCharJ, enFnt, 10, SaveRegion.USA);
        SetGlyph(kbdENCharK, enFnt, 11, SaveRegion.USA);
        SetGlyph(kbdENCharL, enFnt, 12, SaveRegion.USA);
        SetGlyph(kbdENCharM, enFnt, 13, SaveRegion.USA);
        SetGlyph(kbdENCharN, enFnt, 14, SaveRegion.USA);
        SetGlyph(kbdENCharO, enFnt, 15, SaveRegion.USA);
        SetGlyph(kbdENCharP, enFnt, 16, SaveRegion.USA);
        SetGlyph(kbdENCharQ, enFnt, 17, SaveRegion.USA);
        SetGlyph(kbdENCharR, enFnt, 18, SaveRegion.USA);
        SetGlyph(kbdENCharS, enFnt, 19, SaveRegion.USA);
        SetGlyph(kbdENCharT, enFnt, 20, SaveRegion.USA);
        SetGlyph(kbdENCharU, enFnt, 21, SaveRegion.USA);
        SetGlyph(kbdENCharV, enFnt, 22, SaveRegion.USA);
        SetGlyph(kbdENCharW, enFnt, 23, SaveRegion.USA);
        SetGlyph(kbdENCharX, enFnt, 24, SaveRegion.USA);
        SetGlyph(kbdENCharY, enFnt, 25, SaveRegion.USA);
        SetGlyph(kbdENCharZ, enFnt, 26, SaveRegion.USA);

        SetGlyph(kbdENCharSmallA, enFnt, 28, SaveRegion.USA);
        SetGlyph(kbdENCharSmallB, enFnt, 29, SaveRegion.USA);
        SetGlyph(kbdENCharSmallC, enFnt, 30, SaveRegion.USA);
        SetGlyph(kbdENCharSmallD, enFnt, 31, SaveRegion.USA);
        SetGlyph(kbdENCharSmallE, enFnt, 32, SaveRegion.USA);
        SetGlyph(kbdENCharSmallF, enFnt, 33, SaveRegion.USA);
        SetGlyph(kbdENCharSmallG, enFnt, 34, SaveRegion.USA);
        SetGlyph(kbdENCharSmallH, enFnt, 35, SaveRegion.USA);
        SetGlyph(kbdENCharSmallI, enFnt, 36, SaveRegion.USA);
        SetGlyph(kbdENCharSmallJ, enFnt, 37, SaveRegion.USA);
        SetGlyph(kbdENCharSmallK, enFnt, 38, SaveRegion.USA);
        SetGlyph(kbdENCharSmallL, enFnt, 39, SaveRegion.USA);
        SetGlyph(kbdENCharSmallM, enFnt, 40, SaveRegion.USA);
        SetGlyph(kbdENCharSmallN, enFnt, 41, SaveRegion.USA);
        SetGlyph(kbdENCharSmallO, enFnt, 42, SaveRegion.USA);
        SetGlyph(kbdENCharSmallP, enFnt, 43, SaveRegion.USA);
        SetGlyph(kbdENCharSmallQ, enFnt, 44, SaveRegion.USA);
        SetGlyph(kbdENCharSmallR, enFnt, 45, SaveRegion.USA);
        SetGlyph(kbdENCharSmallS, enFnt, 46, SaveRegion.USA);
        SetGlyph(kbdENCharSmallT, enFnt, 47, SaveRegion.USA);
        SetGlyph(kbdENCharSmallU, enFnt, 48, SaveRegion.USA);
        SetGlyph(kbdENCharSmallV, enFnt, 49, SaveRegion.USA);
        SetGlyph(kbdENCharSmallW, enFnt, 50, SaveRegion.USA);
        SetGlyph(kbdENCharSmallX, enFnt, 51, SaveRegion.USA);
        SetGlyph(kbdENCharSmallY, enFnt, 52, SaveRegion.USA);
        SetGlyph(kbdENCharSmallZ, enFnt, 53, SaveRegion.USA);

        SetGlyph(kbdENCharHyphen, enFnt, 54, SaveRegion.USA);
        SetGlyph(kbdENCharPeriod, enFnt, 55, SaveRegion.USA);
        SetGlyph(kbdENCharComma, enFnt, 56, SaveRegion.USA);

        SetGlyph(kbdENChar0, enFnt, 59, SaveRegion.USA);
        SetGlyph(kbdENChar1, enFnt, 60, SaveRegion.USA);
        SetGlyph(kbdENChar2, enFnt, 61, SaveRegion.USA);
        SetGlyph(kbdENChar3, enFnt, 62, SaveRegion.USA);
        SetGlyph(kbdENChar4, enFnt, 63, SaveRegion.USA);
        SetGlyph(kbdENChar5, enFnt, 64, SaveRegion.USA);
        SetGlyph(kbdENChar6, enFnt, 65, SaveRegion.USA);
        SetGlyph(kbdENChar7, enFnt, 66, SaveRegion.USA);
        SetGlyph(kbdENChar8, enFnt, 67, SaveRegion.USA);
        SetGlyph(kbdENChar9, enFnt, 68, SaveRegion.USA);
        SetGlyph(kbdENCharExclamation, enFnt, 69, SaveRegion.USA);
        SetGlyph(kbdENCharQuestion, enFnt, 70, SaveRegion.USA);
        SetGlyph(kbdENCharParenthaseesLeft, enFnt, 71, SaveRegion.USA);
        SetGlyph(kbdENCharParenthaseesRight, enFnt, 72, SaveRegion.USA);

        SetGlyph(kbdENMoveLeft, enFnt, 57, SaveRegion.USA);
        SetGlyph(kbdENMoveRight, enFnt, 58, SaveRegion.USA);
        Refresh();
    }

    private void UpdateDisplayName()
    {
        SetGlyph(pictureENNameChar0, enFnt, enChar.GetValueOrDefault(currName[0], enChar[' ']), SaveRegion.USA);
        SetGlyph(pictureENNameChar1, enFnt, enChar.GetValueOrDefault(currName[1], enChar[' ']), SaveRegion.USA);
        SetGlyph(pictureENNameChar2, enFnt, enChar.GetValueOrDefault(currName[2], enChar[' ']), SaveRegion.USA);
        SetGlyph(pictureENNameChar3, enFnt, enChar.GetValueOrDefault(currName[3], enChar[' ']), SaveRegion.USA);
        SetGlyph(pictureENNameChar4, enFnt, enChar.GetValueOrDefault(currName[4], enChar[' ']), SaveRegion.USA);
        SetGlyph(pictureENNameChar5, enFnt, enChar.GetValueOrDefault(currName[5], enChar[' ']), SaveRegion.USA);

        PositionCursor(pictureENCharHeart, charPos);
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
        PositionCursor(pictureENCharHeart, charPos);
    }

    private void kbdEnMoveLeft_Click(object sender, EventArgs e) => MoveCursor(-1);

    private void kbdEnMoveRight_Click(object sender, EventArgs e) => MoveCursor(1);

    private void KbdEnChar_Click(object sender, EventArgs e)
    {
        char? charToType = (sender as PictureBox)?.Name switch
        {
            nameof(kbdENCharA) => 'A',
            nameof(kbdENCharB) => 'B',
            nameof(kbdENCharC) => 'C',
            nameof(kbdENCharD) => 'D',
            nameof(kbdENCharE) => 'E',
            nameof(kbdENCharF) => 'F',
            nameof(kbdENCharG) => 'G',
            nameof(kbdENCharH) => 'H',
            nameof(kbdENCharI) => 'I',
            nameof(kbdENCharJ) => 'J',
            nameof(kbdENCharK) => 'K',
            nameof(kbdENCharL) => 'L',
            nameof(kbdENCharM) => 'M',
            nameof(kbdENCharN) => 'N',
            nameof(kbdENCharO) => 'O',
            nameof(kbdENCharP) => 'P',
            nameof(kbdENCharQ) => 'Q',
            nameof(kbdENCharR) => 'R',
            nameof(kbdENCharS) => 'S',
            nameof(kbdENCharT) => 'T',
            nameof(kbdENCharU) => 'U',
            nameof(kbdENCharV) => 'V',
            nameof(kbdENCharW) => 'W',
            nameof(kbdENCharX) => 'X',
            nameof(kbdENCharY) => 'Y',
            nameof(kbdENCharZ) => 'Z',

            nameof(kbdENCharSmallA) => 'a',
            nameof(kbdENCharSmallB) => 'b',
            nameof(kbdENCharSmallC) => 'c',
            nameof(kbdENCharSmallD) => 'd',
            nameof(kbdENCharSmallE) => 'e',
            nameof(kbdENCharSmallF) => 'f',
            nameof(kbdENCharSmallG) => 'g',
            nameof(kbdENCharSmallH) => 'h',
            nameof(kbdENCharSmallI) => 'i',
            nameof(kbdENCharSmallJ) => 'j',
            nameof(kbdENCharSmallK) => 'k',
            nameof(kbdENCharSmallL) => 'l',
            nameof(kbdENCharSmallM) => 'm',
            nameof(kbdENCharSmallN) => 'n',
            nameof(kbdENCharSmallO) => 'o',
            nameof(kbdENCharSmallP) => 'p',
            nameof(kbdENCharSmallQ) => 'q',
            nameof(kbdENCharSmallR) => 'r',
            nameof(kbdENCharSmallS) => 's',
            nameof(kbdENCharSmallT) => 't',
            nameof(kbdENCharSmallU) => 'u',
            nameof(kbdENCharSmallV) => 'v',
            nameof(kbdENCharSmallW) => 'w',
            nameof(kbdENCharSmallX) => 'x',
            nameof(kbdENCharSmallY) => 'y',
            nameof(kbdENCharSmallZ) => 'z',

            nameof(kbdENChar0) => '0',
            nameof(kbdENChar1) => '1',
            nameof(kbdENChar2) => '2',
            nameof(kbdENChar3) => '3',
            nameof(kbdENChar4) => '4',
            nameof(kbdENChar5) => '5',
            nameof(kbdENChar6) => '6',
            nameof(kbdENChar7) => '7',
            nameof(kbdENChar8) => '8',
            nameof(kbdENChar9) => '9',

            nameof(kbdENCharHyphen) => '-',
            nameof(kbdENCharPeriod) => '.',
            nameof(kbdENCharComma) => ',',
            nameof(kbdENCharExclamation) => '!',
            nameof(kbdENCharQuestion) => '?',
            nameof(kbdENCharParenthaseesLeft) => '(',
            nameof(kbdENCharParenthaseesRight) => ')',
            nameof(kbdENSpace) => ' ',

            _ => null
        };
        if (charToType is not null)
        {
            TypeChar(charToType.Value);
        }
    }

    private void kbdEnEnd_Click(object sender, EventArgs e) => ApplyName();

    private void ApplyName() => ApplyNameToSlot(mainForm, currName);
}
