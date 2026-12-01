namespace ALTTPSRAMEditor;

internal static class PixelArt
{
    public static void Draw(Graphics graphics, Image image, Rectangle bounds, Rectangle source)
    {
        var state = graphics.Save();
        try
        {
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            graphics.DrawImage(image, bounds, source, GraphicsUnit.Pixel);
        }
        finally
        {
            graphics.Restore(state);
        }
    }

    public static Rectangle Tile(int tileId, SaveRegion region)
    {
        var columns = region == SaveRegion.JPN ? 20 : 27;
        return new Rectangle(tileId % columns * 8, tileId / columns * 16, 8, 16);
    }

    public static Rectangle ScaleBounds(Size target, Size design, Rectangle bounds) => Rectangle.FromLTRB(
        (int)Math.Round(bounds.Left * (double)target.Width / design.Width),
        (int)Math.Round(bounds.Top * (double)target.Height / design.Height),
        (int)Math.Round(bounds.Right * (double)target.Width / design.Width),
        (int)Math.Round(bounds.Bottom * (double)target.Height / design.Height));
}

internal sealed class PixelArtPictureBox : PictureBox
{
    internal Rectangle? SourceRegion { get; private set; }

    public void EnableInteraction(string label)
    {
        SetStyle(ControlStyles.Selectable, true);
        AccessibleRole = AccessibleRole.PushButton;
        AccessibleName = label;
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    public void SetGlyph(Bitmap atlas, int tileId, SaveRegion region)
    {
        SourceRegion = PixelArt.Tile(tileId, region);
        Image = atlas;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Image is not { } image)
        {
            base.OnPaint(e);
        }
        else if (ClientSize.Width > 0 && ClientSize.Height > 0)
        {
            var source = SourceRegion ?? new Rectangle(Point.Empty, image.Size);
            var bounds = ClientRectangle;
            if (SizeMode != PictureBoxSizeMode.StretchImage)
            {
                var scale = Math.Min((double)bounds.Width / source.Width, (double)bounds.Height / source.Height);
                if (SizeMode != PictureBoxSizeMode.Zoom)
                {
                    scale = Math.Min(scale, 1.5 * DeviceDpi / 96.0);
                }

                var width = Math.Max(1, (int)Math.Round(source.Width * scale));
                var height = Math.Max(1, (int)Math.Round(source.Height * scale));
                bounds = new Rectangle((Width - width) / 2, (Height - height) / 2, width, height);
            }

            PixelArt.Draw(e.Graphics, image, bounds, source);
        }

        if (Focused)
        {
            ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -2, -2), Color.White, BackColor);
        }
    }

    protected override void OnEnter(EventArgs e)
    {
        base.OnEnter(e);
        Invalidate();
    }

    protected override void OnLeave(EventArgs e)
    {
        base.OnLeave(e);
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (TabStop && e.Button == MouseButtons.Left)
        {
            Focus();
        }

        base.OnMouseDown(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyData is Keys.Space or Keys.Enter or (Keys.Shift | Keys.Space))
        {
            if (!e.Shift)
            {
                OnClick(EventArgs.Empty);
            }

            OnMouseClick(new MouseEventArgs(e.Shift ? MouseButtons.Right : MouseButtons.Left, 1, Width / 2, Height / 2, 0));
            e.SuppressKeyPress = true;
        }

        base.OnKeyDown(e);
    }

    protected override bool IsInputKey(Keys keyData) =>
        TabStop && keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);
}
