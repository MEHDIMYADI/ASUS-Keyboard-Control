' Copyright (c) 2026 Mehdi Dimyadi (https://github.com/mehdimyadi)
' Licensed under the MIT License. See the LICENSE file in the project root.

Public Class Form1

    Private Const AppTitle As String = "ASUS Keyboard Control"

    Private Shared ReadOnly BackgroundColor As Color = Color.FromArgb(22, 27, 38)
    Private Shared ReadOnly AccentColor As Color = Color.FromArgb(40, 100, 190)
    Private Shared ReadOnly SuccessColor As Color = Color.LightGreen
    Private Shared ReadOnly ErrorColor As Color = Color.IndianRed

    Private ReadOnly _statusLabel As New Label()
    Private ReadOnly _buttons As New List(Of Button)()

    Public Sub New()
        InitializeComponent()
        BuildInterface()
    End Sub

    ' ---------------------------------------------------------------
    ' User interface
    ' ---------------------------------------------------------------

    Private Sub BuildInterface()
        Text = AppTitle
        Size = New Size(540, 440)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        BackColor = BackgroundColor
        ForeColor = Color.White

        AddLabel("ASUS KEYBOARD CONTROL", New Font("Segoe UI", 19, FontStyle.Bold), Color.White, 25, 45)
        AddLabel("Keyboard Backlight Management", New Font("Segoe UI", 10), Color.LightGray, 75, 25)

        AddButton("OFF", 45, 130, Async Sub(s As Object, e As EventArgs) Await ApplyLevelAsync(BacklightLevel.Off, "Keyboard OFF"))
        AddButton("LOW", 270, 130, Async Sub(s As Object, e As EventArgs) Await ApplyLevelAsync(BacklightLevel.Low, "Brightness LOW"))
        AddButton("MEDIUM", 45, 195, Async Sub(s As Object, e As EventArgs) Await ApplyLevelAsync(BacklightLevel.Medium, "Brightness MEDIUM"))
        AddButton("HIGH", 270, 195, Async Sub(s As Object, e As EventArgs) Await ApplyLevelAsync(BacklightLevel.High, "Brightness HIGH"))

        AddButton("INSTALL AUTO-OFF", 45, 285, Async Sub(s As Object, e As EventArgs) Await InstallAutoOffAsync())
        AddButton("REMOVE AUTO-OFF", 270, 285, Async Sub(s As Object, e As EventArgs) Await RemoveAutoOffAsync())

        _statusLabel.Text = "Status: Ready"
        _statusLabel.Font = New Font("Segoe UI", 10)
        _statusLabel.ForeColor = SuccessColor
        _statusLabel.Location = New Point(35, 365)
        _statusLabel.Size = New Size(460, 30)
        _statusLabel.TextAlign = ContentAlignment.MiddleCenter
        Controls.Add(_statusLabel)
    End Sub

    Private Sub AddLabel(caption As String, labelFont As Font, color As Color, y As Integer, height As Integer)
        Controls.Add(New Label With {
            .Text = caption,
            .Font = labelFont,
            .ForeColor = color,
            .Location = New Point(35, y),
            .Size = New Size(460, height),
            .TextAlign = ContentAlignment.MiddleCenter
        })
    End Sub

    Private Sub AddButton(caption As String, x As Integer, y As Integer, onClick As EventHandler)
        Dim btn As New Button With {
            .Text = caption,
            .Location = New Point(x, y),
            .Size = New Size(205, 48),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = AccentColor,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        btn.FlatAppearance.BorderSize = 0
        AddHandler btn.Click, onClick

        _buttons.Add(btn)
        Controls.Add(btn)
    End Sub

    Private Sub SetStatus(message As String, color As Color)
        _statusLabel.Text = message
        _statusLabel.ForeColor = color
    End Sub

    Private Sub SetBusy(isBusy As Boolean)
        For Each btn As Button In _buttons
            btn.Enabled = Not isBusy
        Next
    End Sub

    ' ---------------------------------------------------------------
    ' Actions
    ' ---------------------------------------------------------------

    Private Function ApplyLevelAsync(level As BacklightLevel, description As String) As Task
        Return RunOperationAsync(
            Function() AsusBacklight.SetLevel(level),
            "Applying...",
            "Success: " & description)
    End Function

    Private Function InstallAutoOffAsync() As Task
        Return RunOperationAsync(
            AddressOf AutoOffTask.Install,
            "Installing...",
            "Auto-OFF installed successfully.")
    End Function

    Private Function RemoveAutoOffAsync() As Task
        Return RunOperationAsync(
            AddressOf AutoOffTask.Remove,
            "Removing...",
            "Auto-OFF task removed.")
    End Function

    ''' <summary>
    ''' Runs a blocking operation on a worker thread so the window stays responsive,
    ''' then reports the outcome in the status bar (and a dialog on failure).
    ''' </summary>
    Private Async Function RunOperationAsync(
            operation As Func(Of OperationResult),
            busyText As String,
            successText As String) As Task

        SetBusy(True)
        SetStatus(busyText, Color.White)

        Dim result As OperationResult = Await Task.Run(operation)

        SetBusy(False)

        If result.Success Then
            SetStatus(successText, SuccessColor)
        Else
            SetStatus("Failed. See the error dialog for details.", ErrorColor)
            MessageBox.Show(Me, result.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Function

End Class
