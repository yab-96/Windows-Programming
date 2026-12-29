using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class Login
{
    public string Site { get; set; } = "";
    public string Username { get; set; } = "";
    [Browsable(false)] public string Password { get; set; } = "";
}

public class DashboardForm : Form
{
    private readonly BindingList<Login> items = new()
    {
        new() { Site = "GitHub", Username = "testuser", Password = "demo1234" },
        new() { Site = "Example", Username = "student1", Password = "demo5678" }
    };

    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        RowHeadersVisible = false, BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly TextBox site = new() { PlaceholderText = "Site", Width = 160 };
    private readonly TextBox user = new() { PlaceholderText = "Username", Width = 160 };
    private readonly TextBox pass = new() { PlaceholderText = "Password", Width = 160, UseSystemPasswordChar = true };

    public DashboardForm()
    {
        Text = "Password Manager - Dashboard";
        Size = new Size(850, 500);
        StartPosition = FormStartPosition.CenterScreen;

        var header = new Label
        {
            Text = "My Passwords", Dock = DockStyle.Top, Height = 55,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White, BackColor = Color.FromArgb(35, 55, 90),
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0)
        };

        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        bar.Controls.AddRange(new Control[] { site, user, pass });

        AddButton(bar, "Add", () =>
        {
            if (Valid()) { items.Add(Read()); ClearBoxes(); }
        });
        AddButton(bar, "Update", () =>
        {
            if (grid.CurrentRow is { Selected: true } row && Valid()) items[row.Index] = Read();
        });
        AddButton(bar, "Delete", () =>
        {
            if (grid.CurrentRow is { Selected: true } row &&
                MessageBox.Show("Delete this entry?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                items.RemoveAt(row.Index);
                ClearBoxes();
            }
        });

        Controls.Add(grid);
        Controls.Add(bar);
        Controls.Add(header);

        grid.DataSource = items;
        grid.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var x = items[e.RowIndex];
            (site.Text, user.Text, pass.Text) = (x.Site, x.Username, x.Password);
        };
    }

    private Login Read() => new() { Site = site.Text, Username = user.Text, Password = pass.Text };
    private void ClearBoxes() { site.Clear(); user.Clear(); pass.Clear(); }

    private bool Valid()
    {
        if (site.Text != "" && pass.Text != "") return true;
        MessageBox.Show("Site and password are required.");
        return false;
    }

    private static void AddButton(Control parent, string text, Action action)
    {
        var b = new Button { Text = text };
        b.Click += (_, _) => action();
        parent.Controls.Add(b);
    }
}