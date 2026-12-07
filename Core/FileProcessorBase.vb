Imports System
Imports System.Diagnostics
Imports System.IO

Public Enum OperationMode
    Encode
    Decode
End Enum

Public Class ProcessingResult
    Public Property Success As Boolean
    Public Property AlgorithmName As String
    Public Property Mode As OperationMode
    Public Property InputPath As String
    Public Property OutputPath As String
    Public Property InputSize As Long
    Public Property OutputSize As Long
    Public Property ElapsedMs As Long
    Public Property Message As String

    Public ReadOnly Property RatioPercent As Double
        Get
            If InputSize = 0 Then Return 0
            Return Math.Round((1.0 - (CDbl(OutputSize) / CDbl(InputSize))) * 100.0, 2)
        End Get
    End Property
End Class

Public MustInherit Class FileProcessorBase
    Public MustOverride ReadOnly Property Name As String
    Public MustOverride ReadOnly Property Category As String
    Public MustOverride ReadOnly Property RequiresKey As Boolean
    Public MustOverride ReadOnly Property DefaultExtension As String

    Public Function Execute(inputPath As String, outputPath As String, mode As OperationMode, Optional key As String = "") As ProcessingResult
        Dim sw As Stopwatch = Stopwatch.StartNew()
        Dim res As New ProcessingResult With {
            .AlgorithmName = Me.Name,
            .Mode = mode,
            .InputPath = inputPath,
            .OutputPath = outputPath
        }

        Try
            If Not File.Exists(inputPath) Then
                Throw New FileNotFoundException("Исходный файл не найден.", inputPath)
            End If
            If RequiresKey AndAlso String.IsNullOrWhiteSpace(key) Then
                Throw New ArgumentException("Для выбранного алгоритма требуется ключ или пароль.")
            End If

            Dim rawBytes As Byte() = File.ReadAllBytes(inputPath)
            res.InputSize = rawBytes.LongLength

            Dim processed As Byte() = If(mode = OperationMode.Encode, EncodeBytes(rawBytes, key), DecodeBytes(rawBytes, key))
            File.WriteAllBytes(outputPath, processed)

            res.OutputSize = processed.LongLength
            res.Success = True
            res.Message = "Операция успешно завершена."
        Catch ex As Exception
            res.Success = False
            res.Message = ex.Message
        Finally
            sw.Stop()
            res.ElapsedMs = sw.ElapsedMilliseconds
        End Try

        Return res
    End Function

    Protected MustOverride Function EncodeBytes(data As Byte(), key As String) As Byte()
    Protected MustOverride Function DecodeBytes(data As Byte(), key As String) As Byte()
End Class
