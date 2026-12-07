Imports System
Imports System.Collections.Generic

Public Class RleCompressor
    Inherits FileProcessorBase

    Public Overrides ReadOnly Property Name As String
        Get
            Return "RLE (Run-Length Encoding)"
        End Get
    End Property

    Public Overrides ReadOnly Property Category As String
        Get
            Return "Архивация"
        End Get
    End Property

    Public Overrides ReadOnly Property RequiresKey As Boolean
        Get
            Return False
        End Get
    End Property

    Public Overrides ReadOnly Property DefaultExtension As String
        Get
            Return ".rle"
        End Get
    End Property

    Protected Overrides Function EncodeBytes(data As Byte(), key As String) As Byte()
        If data.Length = 0 Then Return Array.Empty(Of Byte)()
        Dim output As New List(Of Byte)(data.Length)
        Dim i As Integer = 0

        While i < data.Length
            Dim current As Byte = data(i)
            Dim runLen As Integer = 1
            While (i + runLen < data.Length) AndAlso (data(i + runLen) = current) AndAlso (runLen < 255)
                runLen += 1
            End While
            output.Add(CByte(runLen))
            output.Add(current)
            i += runLen
        End While

        Return output.ToArray()
    End Function

    Protected Overrides Function DecodeBytes(data As Byte(), key As String) As Byte()
        If data.Length Mod 2 <> 0 Then
            Throw New InvalidOperationException("Повреждённый RLE-архив: нечётная длина потока.")
        End If
        Dim output As New List(Of Byte)(data.Length * 2)
        For i As Integer = 0 To data.Length - 1 Step 2
            Dim count As Integer = data(i)
            Dim value As Byte = data(i + 1)
            For j As Integer = 1 To count
                output.Add(value)
            Next
        Next
        Return output.ToArray()
    End Function
End Class
