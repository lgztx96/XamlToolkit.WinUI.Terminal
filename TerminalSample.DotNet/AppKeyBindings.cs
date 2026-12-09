using Microsoft.Terminal.Control;
using Windows.System;

namespace TerminalSample.DotNet;

internal sealed partial class AppKeyBindings(TermControl termControl) : IKeyBindings
{
    private const int VK_C = 67;
    private const int VK_V = 86;

    private const VirtualKeyModifiers Ctrl = VirtualKeyModifiers.Control;
    private const VirtualKeyModifiers CtrlShift = VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift;

    private TermControl? _termControl = termControl;

    /// <summary>
    /// Breaks AppKeyBindings -> TermControl. TermControl still holds this object in its
    /// native _keyBindings field, but after this call the edge back to TermControl is gone.
    /// </summary>
    public void Detach()
    {
        _termControl = null;
    }

    public bool TryKeyChord(KeyChord kc)
    {
        TermControl? termControl = _termControl;
        if (termControl is null)
        {
            return false;
        }

        return kc.Vkey switch
        {
            VK_C => HandleCopy(termControl, kc.Modifiers),
            VK_V => HandlePaste(termControl, kc.Modifiers),
            _ => false
        };
    }

    private static bool HandleCopy(TermControl termControl, VirtualKeyModifiers mods)
    {
        bool dismissSelection;

        if (mods == Ctrl)
            dismissSelection = true;
        else if (mods == CtrlShift)
            dismissSelection = false;
        else
            return false;

        string text = termControl.SelectedText(trimTrailingWhitespace: false);

        if (string.IsNullOrEmpty(text))
            return false; // No selection — let ^C through as SIGINT

        termControl.CopySelectionToClipboard(
               dismissSelection: dismissSelection,
               singleLine: false,
               withControlSequences: false,
               formats: CopyFormat.None);

        return true;
    }

    private static bool HandlePaste(TermControl termControl, VirtualKeyModifiers mods)
    {
        if (mods is Ctrl or CtrlShift)
        {
            termControl.PasteTextFromClipboard();
            return true;
        }

        return false;
    }

    public bool IsKeyChordExplicitlyUnbound(KeyChord kc) => false;
}
