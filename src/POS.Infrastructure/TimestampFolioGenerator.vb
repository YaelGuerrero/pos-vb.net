Imports POS.Application.Contracts

Namespace Services
    Public Class TimestampFolioGenerator
        Implements IFolioGenerator

        Public Function NextFolio() As String Implements IFolioGenerator.NextFolio
            Return $"V-{DateTime.Now:yyyyMMddHHmmssfff}"
        End Function
    End Class
End Namespace
