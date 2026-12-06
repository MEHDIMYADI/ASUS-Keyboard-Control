' Copyright (c) 2026 Mehdi Dimyadi (https://github.com/mehdimyadi)
' Licensed under the MIT License. See the LICENSE file in the project root.

Imports System.Linq
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    Partial Friend Class MyApplication

        ' Delay before the first attempt and retry policy used by "silent-off" mode.
        Private Const SilentInitialDelayMs As Integer = 1500
        Private Const SilentAttempts As Integer = 5
        Private Const SilentRetryDelayMs As Integer = 2000

        ''' <summary>
        ''' "silent-off" mode (used by the scheduled task): turn the backlight off and
        ''' exit without ever creating or showing the main window.
        ''' </summary>
        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Dim isSilent As Boolean = e.CommandLine.Any(
                Function(arg) String.Equals(arg, AutoOffTask.SilentArgument, StringComparison.OrdinalIgnoreCase))

            If Not isSilent Then Return

            System.Threading.Thread.Sleep(SilentInitialDelayMs)
            AsusBacklight.SetLevelWithRetry(BacklightLevel.Off, SilentAttempts, SilentRetryDelayMs)

            e.Cancel = True
        End Sub

    End Class

End Namespace
