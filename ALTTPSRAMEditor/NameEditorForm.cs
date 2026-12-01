namespace ALTTPSRAMEditor;

public class NameEditorForm : Form
{
    private readonly ToolTip keyTips = new();
    private readonly Dictionary<Control, Rectangle> artBounds = [];
    private Control? cursorControl;
    private int cursorIndex;
    private double artScale = 1;

    protected static char[] CreateNameBuffer(string name, SaveRegion region)
    {
        var buffer = new char[TextCharacterData.GetPlayerNameLength(region)];
        buffer.AsSpan().Fill(TextCharacterData.NormalizePlayerNameCharacter(' ', region));
        name.AsSpan(0, Math.Min(name.Length, buffer.Length)).CopyTo(buffer);
        return buffer;
    }

    protected void ApplyNameToSlot(MainForm mainForm, ReadOnlySpan<char> name)
    {
        if (!mainForm.TrySetPlayerName(name, out var error))
        {
            MessageBox.Show(this, error, "Could not change name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    protected void ConfigureArtwork(PictureBox cursor, PictureBox left, PictureBox right, PictureBox space, PictureBox end)
    {
        // The designer coordinates are artwork pixels, not font-relative positions.
        foreach (var picture in Controls.OfType<PictureBox>())
        {
            artBounds.Add(picture, picture.Bounds);
            picture.BackColor = Color.Black;
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            if (picture.Name.StartsWith("kbd", StringComparison.Ordinal))
            {
                picture.Cursor = Cursors.Hand;
            }
        }

        cursorControl = cursor;
        cursor.BackgroundImage = null;
        cursor.Image = Player_Name_Heart;
        keyTips.SetToolTip(left, "Move left (Left arrow)");
        keyTips.SetToolTip(right, "Move right (Right arrow)");
        keyTips.SetToolTip(space, "Insert a space");
        keyTips.SetToolTip(end, "Apply name (Enter). Esc cancels.");
    }

    protected void PositionCursor(Control cursor, int index)
    {
        cursorIndex = index;
        var bounds = artBounds[cursor];
        bounds.Offset(index * 32, 0);
        cursor.Bounds = ScaleArtworkBounds(bounds);
    }

    protected static void SetGlyph(PictureBox picture, Bitmap atlas, int tileId, SaveRegion region) =>
        ((PixelArtPictureBox)picture).SetGlyph(atlas, tileId, region);

    protected override void OnLoad(EventArgs e)
    {
        FitArtwork(Screen.FromControl(this).WorkingArea, centerOnOwner: true);
        base.OnLoad(e);
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        if (e.Cancel)
        {
            return;
        }

        FitArtwork(Screen.FromRectangle(e.SuggestedRectangle).WorkingArea, centerOnOwner: false);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (BackgroundImage is { } artwork)
        {
            PixelArt.Draw(e.Graphics, artwork, ClientRectangle, new Rectangle(Point.Empty, artwork.Size));
            return;
        }

        base.OnPaintBackground(e);
    }

    private void FitArtwork(Rectangle workArea, bool centerOnOwner)
    {
        if (BackgroundImage is not { } artwork || artBounds.Count == 0)
        {
            return;
        }

        var frame = SizeFromClientSize(Size.Empty);
        artScale = Math.Min(DeviceDpi / 96.0, Math.Min(
            (double)(workArea.Width - frame.Width) / artwork.Width,
            (double)(workArea.Height - frame.Height) / artwork.Height));

        var previousBounds = Bounds;
        using var painting = this.SuspendPainting(LayoutSuspendTraversal.TargetOnly);
        ClientSize = ScaleArtworkBounds(new Rectangle(Point.Empty, artwork.Size)).Size;
        foreach (var (control, bounds) in artBounds)
        {
            // Preserve a moved cursor when Windows switches monitors.
            var currentBounds = control == cursorControl
                ? new Rectangle(bounds.X + cursorIndex * 32, bounds.Y, bounds.Width, bounds.Height)
                : bounds;
            control.Bounds = ScaleArtworkBounds(currentBounds);
        }
        var center = Owner?.Bounds ?? previousBounds;
        var target = centerOnOwner
            ? new Point(center.Left + (center.Width - Width) / 2, center.Top + (center.Height - Height) / 2)
            : previousBounds.Location;
        Location = new Point(
            Math.Clamp(target.X, workArea.Left, Math.Max(workArea.Left, workArea.Right - Width)),
            Math.Clamp(target.Y, workArea.Top, Math.Max(workArea.Top, workArea.Bottom - Height)));
        Invalidate();
    }

    private Rectangle ScaleArtworkBounds(Rectangle bounds) => Rectangle.FromLTRB(
        ScaleEdge(bounds.Left), ScaleEdge(bounds.Top), ScaleEdge(bounds.Right), ScaleEdge(bounds.Bottom));

    private int ScaleEdge(int edge) => (int)Math.Round(edge * artScale);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            keyTips.Dispose();
        }

        base.Dispose(disposing);
    }
}
