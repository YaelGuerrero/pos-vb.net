Imports POS.Application.Contracts
Imports POS.Application.Services
Imports POS.Domain.Models
Imports System.Linq
Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class SalesServiceTests
    <TestMethod>
    Public Sub CreateAndRecalculateTotals_Works()
        Dim repo = New InMemorySalesRepository()
        Dim service = New SalesService(repo, New FixedFolioGenerator("V-TEST-001"))

        Dim saleId = service.CreateDraftSale(10)
        service.AddOrUpdateSaleItem(saleId, 101, 2D, 50D, 0D)
        service.AddOrUpdateSaleItem(saleId, 202, 1D, 25D, 5D)

        Dim detail = service.GetSaleDetail(saleId)
        Assert.AreEqual(120D, detail.Subtotal)
        Assert.AreEqual(19.2D, detail.Tax)
        Assert.AreEqual(139.2D, detail.Total)
    End Sub

    <TestMethod>
    Public Sub EditAfterFinalize_Throws()
        Dim repo = New InMemorySalesRepository()
        Dim service = New SalesService(repo, New FixedFolioGenerator("V-TEST-002"))

        Dim saleId = service.CreateDraftSale(10)
        service.AddOrUpdateSaleItem(saleId, 101, 1D, 100D, 0D)
        service.FinalizeSale(saleId, New PaymentDataDto() With {.Method = "Efectivo", .Amount = 116D})

        Assert.ThrowsException(Of InvalidOperationException)(
            Sub() service.AddOrUpdateSaleItem(saleId, 101, 2D, 100D, 0D))
    End Sub

    <TestMethod>
    Public Sub VoidSale_ChangesStatusAndReason()
        Dim repo = New InMemorySalesRepository()
        Dim service = New SalesService(repo, New FixedFolioGenerator("V-TEST-003"))

        Dim saleId = service.CreateDraftSale(10)
        service.AddOrUpdateSaleItem(saleId, 101, 1D, 100D, 0D)
        service.FinalizeSale(saleId, New PaymentDataDto() With {.Method = "Efectivo", .Amount = 116D})
        service.VoidSale(saleId, "Error de captura", 99)

        Dim detail = service.GetSaleDetail(saleId)
        Assert.AreEqual(SaleStatus.Anulada, detail.Estado)
        Assert.AreEqual("Error de captura", detail.AnuladaMotivo)
    End Sub

    Private Class InMemorySalesRepository
        Implements ISalesRepository

        Private ReadOnly _storage As Dictionary(Of Integer, Sale) = New Dictionary(Of Integer, Sale)()
        Private _idCounter As Integer = 0

        Public Function CreateDraftSale(cashierId As Integer, folio As String, createdAt As DateTime) As Integer Implements ISalesRepository.CreateDraftSale
            _idCounter += 1
            Dim sale = New Sale() With {
                .Id = _idCounter,
                .CashierId = cashierId,
                .Folio = folio,
                .Fecha = createdAt,
                .Estado = SaleStatus.Borrador
            }
            _storage.Add(sale.Id, sale)
            Return sale.Id
        End Function

        Public Function GetSaleById(saleId As Integer) As Sale Implements ISalesRepository.GetSaleById
            If Not _storage.ContainsKey(saleId) Then
                Return Nothing
            End If

            Return CloneSale(_storage(saleId))
        End Function

        Public Sub SaveSale(sale As Sale) Implements ISalesRepository.SaveSale
            _storage(sale.Id) = CloneSale(sale)
        End Sub

        Public Sub SavePayment(saleId As Integer, payment As PaymentDataDto) Implements ISalesRepository.SavePayment
            ' No-op for tests.
        End Sub

        Public Function GetSalesList(filters As SalesFilterDto) As List(Of SaleListItemDto) Implements ISalesRepository.GetSalesList
            Return _storage.Values.Select(Function(s) New SaleListItemDto() With {
                .Id = s.Id,
                .Fecha = s.Fecha,
                .Folio = s.Folio,
                .Cajero = s.CashierId,
                .Total = s.Total,
                .Estado = s.Estado
            }).ToList()
        End Function

        Private Shared Function CloneSale(source As Sale) As Sale
            Dim clone = New Sale() With {
                .Id = source.Id,
                .Folio = source.Folio,
                .Fecha = source.Fecha,
                .CashierId = source.CashierId,
                .Subtotal = source.Subtotal,
                .Tax = source.Tax,
                .Total = source.Total,
                .Estado = source.Estado,
                .AnuladaMotivo = source.AnuladaMotivo,
                .AnuladaPor = source.AnuladaPor,
                .AnuladaEn = source.AnuladaEn
            }

            clone.ReplaceItems(source.Items.Select(Function(i) New SaleItem() With {
                .Id = i.Id,
                .SaleId = i.SaleId,
                .ProductId = i.ProductId,
                .Description = i.Description,
                .Qty = i.Qty,
                .UnitPrice = i.UnitPrice,
                .Discount = i.Discount,
                .LineTotal = i.LineTotal
            }))

            Return clone
        End Function
    End Class

    Private Class FixedFolioGenerator
        Implements IFolioGenerator

        Private ReadOnly _folio As String

        Public Sub New(folio As String)
            _folio = folio
        End Sub

        Public Function NextFolio() As String Implements IFolioGenerator.NextFolio
            Return _folio
        End Function
    End Class
End Class
