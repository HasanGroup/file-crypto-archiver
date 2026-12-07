Imports System
Imports System.Text

Public Class XorCipher
    Inherits FileProcessorBase

    Public Overrides ReadOnly Property Name As String
        Get
            Return "XOR-гаммирование с ключом"
        End Get
    End Property

    Public Overrides ReadOnly Property Category As String
        Get
            Return "Шифрование"
        End Get
    End Property

    Public Overrides ReadOnly Property RequiresKey As Boolean
        Get
            Return True
        End Get
    End Property

    Public Overrides ReadOnly Property DefaultExtension As String
        Get
            Return ".xor"
        End Get
    End Property

    Protected Overrides Function EncodeBytes(data As Byte(), key As String) As Byte()
        Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(key)
        Dim result(data.Length - 1) As Byte
        For i As Integer = 0 To data.Length - 1
            result(i) = data(i) Xor keyBytes(i Mod keyBytes.Length)
        Next
        Return result
    End Function

    Protected Overrides Function DecodeBytes(data As Byte(), key As String) As Byte()
        Return EncodeBytes(data, key)
    End Function
End Class
