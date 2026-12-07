Imports System
Imports System.IO
Imports System.IO.Compression

Public Class DeflateCompressor
    Inherits FileProcessorBase

    Public Overrides ReadOnly Property Name As String
        Get
            Return "Deflate (Лемпель-Зив + Хаффман)"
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
            Return ".dfl"
        End Get
    End Property

    Protected Overrides Function EncodeBytes(data As Byte(), key As String) As Byte()
        Using ms As New MemoryStream()
            Using ds As New DeflateStream(ms, CompressionLevel.Optimal, True)
                ds.Write(data, 0, data.Length)
            End Using
            Return ms.ToArray()
        End Using
    End Function

    Protected Overrides Function DecodeBytes(data As Byte(), key As String) As Byte()
        Using inputMs As New MemoryStream(data)
            Using ds As New DeflateStream(inputMs, CompressionMode.Decompress)
                Using outMs As New MemoryStream()
                    ds.CopyTo(outMs)
                    Return outMs.ToArray()
                End Using
            End Using
        End Using
    End Function
End Class
