namespace ITDictionary
{
    public static class FullScreenHelper
    {
        public static void MakeFullScreen(Form form)
        {
            var side = form.Controls.OfType<PictureBox>()
                .OrderByDescending(p => p.Width * p.Height)
                .FirstOrDefault();

            var content = form.Controls.Cast<Control>().Where(c => c != side).ToList();
            if (content.Count == 0) return;

            Rectangle box = content[0].Bounds;
            foreach (var c in content)
                box = Rectangle.Union(box, c.Bounds);

            var original = content.ToDictionary(c => c, c => (Bounds: c.Bounds, Font: c.Font));

            if (side != null)
            {
                side.Dock = DockStyle.Left;
                side.SizeMode = PictureBoxSizeMode.Zoom;
                side.BackColor = Color.FromArgb(10, 55, 120);
            }

            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.MinimizeBox = true;
            form.WindowState = FormWindowState.Maximized;

            void Arrange()
            {
                if (form.WindowState == FormWindowState.Minimized) return;

                int left = 0;
                if (side != null)
                {
                    side.Width = form.ClientSize.Width / 2;
                    left = side.Width;
                }

                int areaW = form.ClientSize.Width - left;
                int areaH = form.ClientSize.Height;

                float f = Math.Min(areaW * 0.75f / box.Width, areaH * 0.8f / box.Height);
                f = Math.Max(1f, Math.Min(f, 1.6f));

                int x = left + (int)((areaW - box.Width * f) / 2);
                int y = (int)((areaH - box.Height * f) / 2);

                form.SuspendLayout();
                foreach (var pair in original)
                {
                    var c = pair.Key;
                    var o = pair.Value;
                    c.Font = new Font(o.Font.FontFamily, o.Font.Size * f, o.Font.Style);
                    c.Location = new Point(
                        x + (int)((o.Bounds.Left - box.Left) * f),
                        y + (int)((o.Bounds.Top - box.Top) * f));
                    c.Size = new Size((int)(o.Bounds.Width * f), (int)(o.Bounds.Height * f));
                }
                form.ResumeLayout();
            }

            form.Resize += (s, e) => Arrange();
            form.Load += (s, e) => Arrange();
        }
    }
}