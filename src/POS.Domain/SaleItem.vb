Namespace Models
    Public Class SaleItem
        Public Property Id As Integer
        Public Property SaleId As Integer
        Public Property ProductId As Integer
        Public Property Description As String
        Public Property Qty As Decimal
        Public Property UnitPrice As Decimal
        Public Property Discount As Decimal
        Public Property LineTotal As Decimal

        Public Sub New()
            Description = String.Empty
        End Sub

        Public Sub Recalculate()
            If Qty <= 0D Then
                Throw New InvalidOperationException("La cantidad debe ser mayor a cero.")
            End If

            If UnitPrice < 0D Then
                Throw New InvalidOperationException("El precio unitario no puede ser negativo.")
            End If

            If Discount < 0D Then
                Throw New InvalidOperationException("El descuento no puede ser negativo.")
            End If

            LineTotal = (Qty * UnitPrice) - Discount
            If LineTotal < 0D Then
                Throw New InvalidOperationException("El total de la linea no puede ser negativo.")
            End If
        End Sub
    End Class
End Namespace
