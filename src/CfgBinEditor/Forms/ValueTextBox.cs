using System;
using Hexa.NET.ImGui;
using ImGui.Forms.Controls.Text;
using ImGui.Forms.Models;
using ImGui.Forms.Support;

namespace CfgBinEditor.Forms;

public partial class ValueTextBox : TextBox
{
    public bool IsHovering { get; private set; }
    public bool IsFocused { get; private set; }

    public event EventHandler? HoverChanged;
    public event EventHandler? FocusChanged;
    

    protected override void UpdateInternal(Rectangle contentRect)
    {
        base.UpdateInternal(contentRect);

        bool wasHovering = IsHovering;
        IsHovering = Hexa.NET.ImGui.ImGui.IsItemHovered();

        bool wasFocused = IsFocused;
        IsFocused = Hexa.NET.ImGui.ImGui.IsItemActive();

        if (IsHovering != wasHovering)
            HoverChanged?.Invoke(this, EventArgs.Empty);

        if (IsFocused != wasFocused)
            FocusChanged?.Invoke(this, EventArgs.Empty);
    }
}