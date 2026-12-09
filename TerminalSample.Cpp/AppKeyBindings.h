#pragma once
#include <winrt/Microsoft.Terminal.Core.h>
#include <winrt/Microsoft.Terminal.Control.h>
#include <winrt/Microsoft.Terminal.Settings.Model.h>
#include <winrt/Microsoft.Terminal.TerminalConnection.h>

namespace winrt::TerminalSample::Cpp::implementation
{
    struct AppKeyBindings : winrt::implements<AppKeyBindings,
        Microsoft::Terminal::Control::IKeyBindings>
    {
        AppKeyBindings(Microsoft::Terminal::Control::TermControl const& termControl);

        bool TryKeyChord(Microsoft::Terminal::Control::KeyChord const& kc);
        bool IsKeyChordExplicitlyUnbound(Microsoft::Terminal::Control::KeyChord const& kc);

        // Drops the edge back to TermControl before the tab lets go of the bindings.
        void Detach()
        {
            m_termControl = nullptr;
        }

    private:
        bool HandleCopy(Windows::System::VirtualKeyModifiers mods);
        bool HandlePaste(Windows::System::VirtualKeyModifiers mods);

        // TermControl holds this IKeyBindings strongly. This field is the reverse edge, so it
        // must be cleared by Detach() when the tab closes; otherwise the two objects keep each
        // other alive after the terminal window is gone.
        Microsoft::Terminal::Control::TermControl m_termControl{ nullptr };

        static constexpr int VK_C = 67;
        static constexpr int VK_V = 86;
    };
}
