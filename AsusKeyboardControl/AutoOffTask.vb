' Copyright (c) 2026 Mehdi Dimyadi (https://github.com/mehdimyadi)
' Licensed under the MIT License. See the LICENSE file in the project root.

Imports System.IO
Imports System.Security
Imports System.Security.Principal
Imports System.Text

''' <summary>
''' Installs / removes a Windows scheduled task that runs this program with the
''' "silent-off" argument at every logon, turning the keyboard backlight off.
''' </summary>
Friend NotInheritable Class AutoOffTask

    Public Const TaskName As String = "AsusKbdAutoOff"
    Public Const SilentArgument As String = "silent-off"

    Private Sub New()
    End Sub

    Public Shared Function Install() As OperationResult
        Dim exePath As String = Environment.ProcessPath
        If String.IsNullOrEmpty(exePath) Then
            Return OperationResult.Fail("Could not determine the path of the running executable.")
        End If

        Dim xmlPath As String = Path.Combine(Path.GetTempPath(), $"{TaskName}-{Guid.NewGuid():N}.xml")

        Try
            File.WriteAllText(xmlPath, BuildTaskXml(exePath), Encoding.Unicode)
            Return RunSchtasks("/Create", "/TN", TaskName, "/XML", xmlPath, "/F")
        Catch ex As Exception
            Return OperationResult.Fail("Could not create the task: " & ex.Message)
        Finally
            Try
                File.Delete(xmlPath)
            Catch ex As Exception
                ' Best effort: a leftover temp file is harmless.
            End Try
        End Try
    End Function

    Public Shared Function Remove() As OperationResult
        Return RunSchtasks("/Delete", "/TN", TaskName, "/F")
    End Function

    ' A task XML is used instead of "schtasks /Create /SC ONLOGON" because the
    ' command-line form cannot disable "Start only if on AC power", which would
    ' silently skip the task whenever a laptop boots on battery.
    Private Shared Function BuildTaskXml(exePath As String) As String
        Dim user As String = SecurityElement.Escape(WindowsIdentity.GetCurrent().Name)

        Dim xml As New StringBuilder()
        xml.AppendLine("<?xml version=""1.0"" encoding=""UTF-16""?>")
        xml.AppendLine("<Task version=""1.2"" xmlns=""http://schemas.microsoft.com/windows/2004/02/mit/task"">")
        xml.AppendLine("  <RegistrationInfo>")
        xml.AppendLine("    <Description>Turns the ASUS keyboard backlight off at logon.</Description>")
        xml.AppendLine("  </RegistrationInfo>")
        xml.AppendLine("  <Triggers>")
        xml.AppendLine("    <LogonTrigger>")
        xml.AppendLine("      <Enabled>true</Enabled>")
        xml.AppendLine($"      <UserId>{user}</UserId>")
        xml.AppendLine("    </LogonTrigger>")
        xml.AppendLine("  </Triggers>")
        xml.AppendLine("  <Principals>")
        xml.AppendLine("    <Principal id=""Author"">")
        xml.AppendLine($"      <UserId>{user}</UserId>")
        xml.AppendLine("      <LogonType>InteractiveToken</LogonType>")
        xml.AppendLine("      <RunLevel>HighestAvailable</RunLevel>")
        xml.AppendLine("    </Principal>")
        xml.AppendLine("  </Principals>")
        xml.AppendLine("  <Settings>")
        xml.AppendLine("    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>")
        xml.AppendLine("    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>")
        xml.AppendLine("    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>")
        xml.AppendLine("    <AllowHardTerminate>true</AllowHardTerminate>")
        xml.AppendLine("    <StartWhenAvailable>true</StartWhenAvailable>")
        xml.AppendLine("    <AllowStartOnDemand>true</AllowStartOnDemand>")
        xml.AppendLine("    <Enabled>true</Enabled>")
        xml.AppendLine("    <Hidden>false</Hidden>")
        xml.AppendLine("    <ExecutionTimeLimit>PT1M</ExecutionTimeLimit>")
        xml.AppendLine("    <Priority>7</Priority>")
        xml.AppendLine("  </Settings>")
        xml.AppendLine("  <Actions Context=""Author"">")
        xml.AppendLine("    <Exec>")
        xml.AppendLine($"      <Command>{SecurityElement.Escape(exePath)}</Command>")
        xml.AppendLine($"      <Arguments>{SilentArgument}</Arguments>")
        xml.AppendLine("    </Exec>")
        xml.AppendLine("  </Actions>")
        xml.AppendLine("</Task>")
        Return xml.ToString()
    End Function

    Private Shared Function RunSchtasks(ParamArray arguments As String()) As OperationResult
        Try
            Dim psi As New ProcessStartInfo With {
                .FileName = "schtasks.exe",
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True
            }

            For Each argument As String In arguments
                psi.ArgumentList.Add(argument)
            Next

            Using proc As Process = Process.Start(psi)
                If proc Is Nothing Then
                    Return OperationResult.Fail("Could not start schtasks.exe.")
                End If

                Dim output As String = proc.StandardOutput.ReadToEnd()
                Dim errors As String = proc.StandardError.ReadToEnd()
                proc.WaitForExit()

                If proc.ExitCode = 0 Then
                    Return OperationResult.Ok(output.Trim())
                End If

                Dim details As String = If(String.IsNullOrWhiteSpace(errors), output, errors).Trim()
                Return OperationResult.Fail($"schtasks exited with code {proc.ExitCode}. {details}")
            End Using

        Catch ex As Exception
            Return OperationResult.Fail("Task Scheduler error: " & ex.Message)
        End Try
    End Function

End Class
