namespace my_app;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        // Card panel
        var card = new Panel
        {
            Size = new Size(380, 340),
            BackColor = Color.FromArgb(249, 249, 249),
            Anchor = AnchorStyles.None
        };

        // Title
        var title = new Label
        {
            Text = "koderAI",
            Font = new Font("Arial", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(95, 1, 209),
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Welcome text
        var welcome = new Label
        {
            Text = "Welcome to your app on koderAI",
            Font = new Font("Arial", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(23, 23, 23),
            AutoSize = true,
            MaximumSize = new Size(320, 0),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Subtitle
        var subtitle = new Label
        {
            Text = "This is your starting point. Edit the files below to build something amazing.",
            Font = new Font("Arial", 10),
            ForeColor = Color.FromArgb(163, 165, 168),
            AutoSize = true,
            MaximumSize = new Size(320, 0),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // File badges
        var filesPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Anchor = AnchorStyles.None
        };

        var files = new[] { "Form1.cs", "Form1.Designer.cs", "Program.cs" };
        foreach (var file in files)
        {
            var badge = new Label
            {
                Text = file,
                Font = new Font("Consolas", 9),
                ForeColor = Color.FromArgb(163, 165, 168),
                BackColor = Color.FromArgb(240, 240, 240),
                AutoSize = true,
                Padding = new Padding(6, 3, 6, 3),
                Margin = new Padding(4)
            };
            filesPanel.Controls.Add(badge);
        }

        // Button
        var button = new Button
        {
            Text = "Open koderAI",
            Font = new Font("Arial", 10, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(95, 1, 209),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(160, 40),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += OpenKoder_Click;

        // Layout
        var layout = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(30, 30, 30, 30)
        };

        title.Margin = new Padding(0, 0, 0, 12);
        welcome.Margin = new Padding(0, 0, 0, 8);
        subtitle.Margin = new Padding(0, 0, 0, 12);
        filesPanel.Margin = new Padding(0, 0, 0, 16);

        layout.Controls.Add(title);
        layout.Controls.Add(welcome);
        layout.Controls.Add(subtitle);
        layout.Controls.Add(filesPanel);
        layout.Controls.Add(button);

        card.Controls.Add(layout);
        this.Controls.Add(card);

        // Form settings
        this.Text = "koderAI";
        this.ClientSize = new Size(450, 450);
        this.BackColor = Color.White;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Center card
        this.Resize += (s, e) =>
        {
            card.Location = new Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2
            );
        };
        card.Location = new Point(
            (this.ClientSize.Width - card.Width) / 2,
            (this.ClientSize.Height - card.Height) / 2
        );

        this.ResumeLayout(false);
    }
}