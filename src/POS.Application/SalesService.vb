Imports POS.Application.Contracts
Imports POS.Domain.Models

Namespace Services
    Public Class SalesService
        Private ReadOnly _salesRepository As ISalesRepository
        Private ReadOnly _folioGenerator As IFolioGenerator

        Public Sub New(salesRepository As ISalesRepository, folioGenerator As IFolioGenerator)
            _salesRepository = salesRepository
            _folioGenerator = folioGenerator
        End Sub

        Public Function CreateDraftSale(cashierId As Integer) As Integer
            If cashierId <= 0 Then
                Throw New InvalidOperationException("El cajero es obligatorio.")
            End If

            Dim folio = _folioGenerator.NextFolio()
            Return _salesRepository.CreateDraftSale(cashierId, folio, DateTime.Now)
        End Function

        Public Sub AddOrUpdateSaleItem(saleId As Integer, productId As Integer, qty As Decimal, unitPrice As Decimal, discount As Decimal)
            Dim sale = GetExistingSale(saleId)
            sale.AddOrUpdateItem(productId, $"Producto {productId}", qty, unitPrice, discount)
            _salesRepository.SaveSale(sale)
        End Sub

        Public Sub RemoveSaleItem(saleId As Integer, saleItemId As Integer)
            Dim sale = GetExistingSale(saleId)
            sale.RemoveItem(saleItemId)
            _salesRepository.SaveSale(sale)
        End Sub

        Public Sub FinalizeSale(saleId As Integer, paymentData As PaymentDataDto)
            If paymentData Is Nothing Then
                Throw New InvalidOperationException("Los datos de pago son obligatorios.")
            End If

            Dim sale = GetExistingSale(saleId)
            sale.FinalizeSale()

            If paymentData.Amount <= 0D Then
                Throw New InvalidOperationException("El monto de pago debe ser mayor a cero.")
            End If

            _salesRepository.SaveSale(sale)
            _salesRepository.SavePayment(saleId, paymentData)
        End Sub

        Public Sub VoidSale(saleId As Integer, reason As String, userId As Integer)
            If userId <= 0 Then
                Throw New InvalidOperationException("El usuario de anulacion es obligatorio.")
            End If

            Dim sale = GetExistingSale(saleId)
            sale.VoidSale(reason, userId)
            _salesRepository.SaveSale(sale)
        End Sub

        Public Function GetSalesList(filters As SalesFilterDto) As List(Of SaleListItemDto)
            Return _salesRepository.GetSalesList(If(filters, New SalesFilterDto()))
        End Function

        Public Function GetSaleDetail(saleId As Integer) As SaleDetailDto
            Dim sale = GetExistingSale(saleId)
            Dim dto = New SaleDetailDto() With {
                .Id = sale.Id,
                .Fecha = sale.Fecha,
                .Folio = sale.Folio,
                .CashierId = sale.CashierId,
                .Subtotal = sale.Subtotal,
                .Tax = sale.Tax,
                .Total = sale.Total,
                .Estado = sale.Estado,
                .AnuladaMotivo = sale.AnuladaMotivo
            }

            For Each item In sale.Items
                dto.Items.Add(New SaleDetailItemDto() With {
                    .Id = item.Id,
                    .ProductId = item.ProductId,
                    .Description = item.Description,
                    .Qty = item.Qty,
                    .UnitPrice = item.UnitPrice,
                    .Discount = item.Discount,
                    .LineTotal = item.LineTotal
                })
            Next

            Return dto
        End Function

        Private Function GetExistingSale(saleId As Integer) As Sale
            If saleId <= 0 Then
                Throw New InvalidOperationException("El id de venta es invalido.")
            End If

            Dim sale = _salesRepository.GetSaleById(saleId)
            If sale Is Nothing Then
                Throw New InvalidOperationException("No se encontro la venta.")
            End If

            Return sale
        End Function
    End Class
End Namespace
