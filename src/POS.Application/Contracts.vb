Imports POS.Domain.Models

Namespace Contracts
    Public Class PaymentDataDto
        Public Property Method As String
        Public Property Amount As Decimal
        Public Property Reference As String

        Public Sub New()
            Method = "Efectivo"
            Reference = String.Empty
        End Sub
    End Class

    Public Class SalesFilterDto
        Public Property DateFrom As DateTime?
        Public Property DateTo As DateTime?
        Public Property Folio As String
        Public Property Status As SaleStatus?

        Public Sub New()
            Folio = String.Empty
        End Sub
    End Class

    Public Class SaleListItemDto
        Public Property Id As Integer
        Public Property Fecha As DateTime
        Public Property Folio As String
        Public Property Cajero As Integer
        Public Property Total As Decimal
        Public Property Estado As SaleStatus

        Public Sub New()
            Folio = String.Empty
        End Sub
    End Class

    Public Class SaleDetailDto
        Public Property Id As Integer
        Public Property Fecha As DateTime
        Public Property Folio As String
        Public Property CashierId As Integer
        Public Property Subtotal As Decimal
        Public Property Tax As Decimal
        Public Property Total As Decimal
        Public Property Estado As SaleStatus
        Public Property AnuladaMotivo As String
        Public Property Items As List(Of SaleDetailItemDto)

        Public Sub New()
            AnuladaMotivo = String.Empty
            Items = New List(Of SaleDetailItemDto)()
        End Sub
    End Class

    Public Class SaleDetailItemDto
        Public Property Id As Integer
        Public Property ProductId As Integer
        Public Property Description As String
        Public Property Qty As Decimal
        Public Property UnitPrice As Decimal
        Public Property Discount As Decimal
        Public Property LineTotal As Decimal

        Public Sub New()
            Description = String.Empty
        End Sub
    End Class

    Public Interface ISalesRepository
        Function CreateDraftSale(cashierId As Integer, folio As String, createdAt As DateTime) As Integer
        Function GetSaleById(saleId As Integer) As Sale
        Sub SaveSale(sale As Sale)
        Sub SavePayment(saleId As Integer, payment As PaymentDataDto)
        Function GetSalesList(filters As SalesFilterDto) As List(Of SaleListItemDto)
    End Interface

    Public Interface IFolioGenerator
        Function NextFolio() As String
    End Interface
End Namespace
