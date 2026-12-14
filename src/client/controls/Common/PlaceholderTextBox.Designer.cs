#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

partial class PlaceholderTextBox
{
    private System.ComponentModel.IContainer? components = null;
    private TextBox _textBox = null!;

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
        _textBox = new TextBox();
        SuspendLayout();
        //
        // _textBox
        //
        _textBox.BackColor = Color.FromArgb(238, 235, 255);
        _textBox.BorderStyle = BorderStyle.None;
        _textBox.Font = new Font("Arial", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        _textBox.ForeColor = Color.FromArgb(42, 42, 122);
        _textBox.Location = new Point(12, 10);
        _textBox.Name = "_textBox";
        _textBox.Size = new Size(216, 20);
        _textBox.TabIndex = 0;
        //
        // PlaceholderTextBox
        //
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Transparent;
        Controls.Add(_textBox);
        Name = "PlaceholderTextBox";
        Padding = new Padding(12, 9, 12, 9);
        Size = new Size(240, 40);
        ResumeLayout(false);
        PerformLayout();
    }
}
