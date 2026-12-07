Imports System
Imports System.IO
Imports System.Security.Cryptography

Public Class Aes256Cipher
    Inherits FileProcessorBase

    Private Const SaltSize As Integer = 16
    Private Const IvSize As Integer = 16
    Private Const KeySizeBytes As Integer = 32
    Private Const Iterations As Integer = 100000

    Public Overrides ReadOnly Property Name As String
        Get
            Return "AES-256 (CBC + PBKDF2)"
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
            Return ".aes"
        End Get
    End Property

    Protected Overrides Function EncodeBytes(data As Byte(), key As String) As Byte()
        Dim salt(SaltSize - 1) As Byte
        Dim iv(IvSize - 1) As Byte
        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(salt)
            rng.GetBytes(iv)
        End Using

        Dim derivedKey As Byte()
        Using kdf As New Rfc2898DeriveBytes(key, salt, Iterations)
            derivedKey = kdf.GetBytes(KeySizeBytes)
        End Using

        Using aesAlg As New RijndaelManaged()
            aesAlg.KeySize = 256
            aesAlg.BlockSize = 128
            aesAlg.Mode = CipherMode.CBC
            aesAlg.Padding = PaddingMode.PKCS7
            aesAlg.Key = derivedKey
            aesAlg.IV = iv

            Using ms As New MemoryStream()
                ms.Write(salt, 0, salt.Length)
                ms.Write(iv, 0, iv.Length)
                Using cs As New CryptoStream(ms, aesAlg.CreateEncryptor(), CryptoStreamMode.Write)
                    cs.Write(data, 0, data.Length)
                    cs.FlushFinalBlock()
                End Using
                Return ms.ToArray()
            End Using
        End Using
    End Function

    Protected Overrides Function DecodeBytes(data As Byte(), key As String) As Byte()
        If data.Length < SaltSize + IvSize Then
            Throw New InvalidOperationException("Некорректный формат зашифрованного файла AES.")
        End If

        Dim salt(SaltSize - 1) As Byte
        Dim iv(IvSize - 1) As Byte
        Array.Copy(data, 0, salt, 0, SaltSize)
        Array.Copy(data, SaltSize, iv, 0, IvSize)

        Dim derivedKey As Byte()
        Using kdf As New Rfc2898DeriveBytes(key, salt, Iterations)
            derivedKey = kdf.GetBytes(KeySizeBytes)
        End Using

        Using aesAlg As New RijndaelManaged()
            aesAlg.KeySize = 256
            aesAlg.BlockSize = 128
            aesAlg.Mode = CipherMode.CBC
            aesAlg.Padding = PaddingMode.PKCS7
            aesAlg.Key = derivedKey
            aesAlg.IV = iv

            Using ms As New MemoryStream()
                Using cs As New CryptoStream(ms, aesAlg.CreateDecryptor(), CryptoStreamMode.Write)
                    cs.Write(data, SaltSize + IvSize, data.Length - (SaltSize + IvSize))
                    cs.FlushFinalBlock()
                End Using
                Return ms.ToArray()
            End Using
        End Using
    End Function
End Class
