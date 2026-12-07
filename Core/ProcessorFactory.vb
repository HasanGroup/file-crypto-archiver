Imports System.Collections.Generic

Public Class ProcessorFactory
    Public Shared Function GetAllProcessors() As List(Of FileProcessorBase)
        Return New List(Of FileProcessorBase) From {
            New DeflateCompressor(),
            New RleCompressor(),
            New Aes256Cipher(),
            New XorCipher()
        }
    End Function
End Class
