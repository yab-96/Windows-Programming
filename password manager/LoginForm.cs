using System;
using System.Drawing;
using System.Windows.Forms;

public class LoginForm : Form
{
    private readonly TextBox pass = new() { Width = 280, UseSystemPasswordChar = true };
    private readonly TextBox confirm = new() { Width = 280, UseSystemPasswordChar = true };

    public LoginForm()
    {
        Text = "Password Manager";
        ClientSize = new Size(320, 220);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(16)
        };

        var show = new CheckBox { Text = "Show password", AutoSize = true };
        show.CheckedChanged += (_, _) =>
            pass.UseSystemPasswordChar = confirm.UseSystemPasswordChar = !show.Checked;

        var button = new Button { Text = "Create", Width = 280, Height = 32 };
        button.Click += (_, _) =>
        {
            if (pass.Text.Length < 8)
                MessageBox.Show("Use at least 8 characters.");
            else if (pass.Text != confirm.Text)
                MessageBox.Show("The passwords don't match.");
            else
                DialogResult = DialogResult.OK;
        };

        panel.Controls.AddRange(new Control[]
        {
            new Label { Text = "Create a master password", AutoSize = true }, pass,
            new Label { Text = "Confirm password", AutoSize = true }, confirm,
            show, button
        });

        Controls.Add(panel);
        AcceptButton = button;
    }
}