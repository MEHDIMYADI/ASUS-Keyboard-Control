' Copyright (c) 2026 Mehdi Dimyadi (https://github.com/mehdimyadi)
' Licensed under the MIT License. See the LICENSE file in the project root.

''' <summary>
''' Outcome of an operation together with a human-readable message.
''' Lets the backend report errors without showing any UI itself.
''' </summary>
Friend NotInheritable Class OperationResult

    Public ReadOnly Property Success As Boolean
    Public ReadOnly Property Message As String

    Private Sub New(isSuccess As Boolean, text As String)
        Success = isSuccess
        Message = text
    End Sub

    Public Shared Function Ok(Optional text As String = "") As OperationResult
        Return New OperationResult(True, text)
    End Function

    Public Shared Function Fail(text As String) As OperationResult
        Return New OperationResult(False, text)
    End Function

End Class
