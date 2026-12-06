' Copyright (c) 2026 Mehdi Dimyadi (https://github.com/mehdimyadi)
' Licensed under the MIT License. See the LICENSE file in the project root.

Imports System.Management
Imports System.Threading

''' <summary>Keyboard backlight levels understood by the ASUS firmware (0x80 + level).</summary>
Friend Enum BacklightLevel As Integer
    Off = &H80
    Low = &H81
    Medium = &H82
    High = &H83
End Enum

''' <summary>
''' Talks to the ASUS ACPI WMI interface (ROOT\WMI, class AsusAtkWmi_WMNB)
''' to change the keyboard backlight. Contains no UI code.
''' </summary>
Friend NotInheritable Class AsusBacklight

    Private Const WmiNamespace As String = "\\.\ROOT\WMI"
    Private Const WmiClassName As String = "AsusAtkWmi_WMNB"
    Private Const MethodName As String = "DEVS"

    ' ASUS device ID of the keyboard backlight.
    Private Const KeyboardBacklightDeviceId As UInteger = &H50021UI

    ' The DEVS method returns 1 when the command was accepted.
    Private Const DevsSuccess As Integer = 1

    Private Sub New()
    End Sub

    ''' <summary>Sets the backlight level once.</summary>
    Public Shared Function SetLevel(level As BacklightLevel) As OperationResult
        Try
            Dim scope As New ManagementScope(WmiNamespace)
            scope.Connect()

            Using wmiClass As New ManagementClass(scope, New ManagementPath(WmiClassName), Nothing)
                Using instances As ManagementObjectCollection = wmiClass.GetInstances()
                    For Each instance As ManagementObject In instances
                        Using instance
                            If Convert.ToBoolean(instance("Active")) Then
                                Return InvokeDevs(instance, level)
                            End If
                        End Using
                    Next
                End Using
            End Using

            Return OperationResult.Fail(
                "No active ASUS WMI instance was found. " &
                "Make sure this is an ASUS laptop and the ASUS System Control Interface driver is installed.")

        Catch ex As UnauthorizedAccessException
            Return OperationResult.Fail("Access denied. Run the application as administrator.")
        Catch ex As Exception
            Return OperationResult.Fail("ASUS WMI error: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Sets the backlight level, retrying a few times. Useful at logon, when the
    ''' ASUS service may not be ready yet or may restore the previous level.
    ''' </summary>
    Public Shared Function SetLevelWithRetry(
            level As BacklightLevel,
            attempts As Integer,
            delayMilliseconds As Integer) As OperationResult

        Dim result As OperationResult = OperationResult.Fail("No attempt was made.")

        For attempt As Integer = 1 To attempts
            result = SetLevel(level)
            If result.Success Then Return result
            If attempt < attempts Then Thread.Sleep(delayMilliseconds)
        Next

        Return result
    End Function

    Private Shared Function InvokeDevs(instance As ManagementObject, level As BacklightLevel) As OperationResult
        Using inParams As ManagementBaseObject = instance.GetMethodParameters(MethodName)
            inParams("Device_ID") = KeyboardBacklightDeviceId
            inParams("Control_status") = CUInt(level)

            Using outParams As ManagementBaseObject = instance.InvokeMethod(MethodName, inParams, Nothing)
                If outParams Is Nothing Then
                    Return OperationResult.Fail("The DEVS call returned no data.")
                End If

                Dim raw As Object = outParams("result")
                If raw Is Nothing Then
                    Return OperationResult.Fail("The DEVS call returned no 'result' value.")
                End If

                Dim code As Integer = Convert.ToInt32(raw)
                If code <> DevsSuccess Then
                    Return OperationResult.Fail($"The ASUS firmware rejected the command (DEVS result = {code}).")
                End If

                Return OperationResult.Ok()
            End Using
        End Using
    End Function

End Class
