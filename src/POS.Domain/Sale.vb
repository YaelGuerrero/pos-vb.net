Imports System.Linq

Namespace Models
    Public Class Sale
        Private ReadOnly _items As List(Of SaleItem)

        Public Property Id As Integer
        Public Property Folio As String
        Public Property Fecha As DateTime
        Public Property CashierId As Integer
        Public Property Subtotal As Decimal
        Public Property Tax As Decimal
        Public Property Total As Decimal
        Public Property Estado As SaleStatus
        Public Property AnuladaMotivo As String
        Public Property AnuladaPor As Integer?
        Public Property AnuladaEn As DateTime?

        Public ReadOnly Property Items As IReadOnlyCollection(Of SaleItem)
            Get
                Return _items.AsReadOnly()
            End Get
        End Property

        Public Sub New()
            _items = New List(Of SaleItem)()
            Folio = String.Empty
            AnuladaMotivo = String.Empty
            Fecha = DateTime.Now
            Estado = SaleStatus.Borrador
        End Sub

        Public Sub ReplaceItems(items As IEnumerable(Of SaleItem))
            _items.Clear()
            _items.AddRange(items)
            RecalculateTotals()
        End Sub

        Public Sub AddOrUpdateItem(productId As Integer, description As String, qty As Decimal, unitPrice As Decimal, discount As Decimal)
            EnsureDraft()

            If productId <= 0 Then
                Throw New InvalidOperationException("El producto es obligatorio.")
            End If

            Dim existing = _items.FirstOrDefault(Function(i) i.ProductId = productId)
            If existing Is Nothing Then
                existing = New SaleItem() With {
                    .ProductId = productId,
                    .Description = If(String.IsNullOrWhiteSpace(description), $"Producto {productId}", description)
                }
                _items.Add(existing)
            End If

            existing.Qty = qty
            existing.UnitPrice = unitPrice
            existing.Discount = discount
            existing.Recalculate()
            RecalculateTotals()
        End Sub

        Public Sub RemoveItem(saleItemId As Integer)
            EnsureDraft()

            Dim removed = _items.RemoveAll(Function(i) i.Id = saleItemId)
            If removed = 0 Then
                Throw New InvalidOperationException("No se encontro el item a eliminar.")
            End If

            RecalculateTotals()
        End Sub

        Public Sub RemoveItemByProduct(productId As Integer)
            EnsureDraft()
            _items.RemoveAll(Function(i) i.ProductId = productId)
            RecalculateTotals()
        End Sub

        Public Sub FinalizeSale()
            EnsureDraft()

            If _items.Count = 0 Then
                Throw New InvalidOperationException("No se puede cobrar una venta sin items.")
            End If

            RecalculateTotals()
            If Total <= 0D Then
                Throw New InvalidOperationException("No se puede cobrar una venta con total menor o igual a cero.")
            End If

            Estado = SaleStatus.Cobrada
        End Sub

        Public Sub VoidSale(reason As String, userId As Integer)
            If Estado = SaleStatus.Anulada Then
                Throw New InvalidOperationException("La venta ya esta anulada.")
            End If

            If String.IsNullOrWhiteSpace(reason) Then
                Throw New InvalidOperationException("Debe indicar el motivo de anulacion.")
            End If

            Estado = SaleStatus.Anulada
            AnuladaMotivo = reason.Trim()
            AnuladaPor = userId
            AnuladaEn = DateTime.Now
        End Sub

        Public Sub RecalculateTotals()
            For Each item In _items
                item.Recalculate()
            Next

            Subtotal = _items.Sum(Function(i) i.LineTotal)
            Tax = Math.Round(Subtotal * 0.16D, 2, MidpointRounding.AwayFromZero)
            Total = Subtotal + Tax
        End Sub

        Public Sub EnsureDraft()
            If Estado <> SaleStatus.Borrador Then
                Throw New InvalidOperationException("Solo se pueden editar ventas en estado Borrador.")
            End If
        End Sub
    End Class
End Namespace
