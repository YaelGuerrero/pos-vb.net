Imports System.Data
Imports Microsoft.Data.SqlClient
Imports POS.Application.Contracts
Imports POS.Domain.Models

Namespace Data
    Public Class SqlServerSalesRepository
        Implements ISalesRepository

        Private ReadOnly _connectionString As String

        Public Sub New(connectionString As String)
            _connectionString = connectionString
        End Sub

        Public Function CreateDraftSale(cashierId As Integer, folio As String, createdAt As DateTime) As Integer Implements ISalesRepository.CreateDraftSale
            Const sql As String = "
INSERT INTO Sales(Folio, Fecha, CashierId, Subtotal, Tax, Total, Estado)
VALUES (@Folio, @Fecha, @CashierId, 0, 0, 0, @Estado);
SELECT CAST(SCOPE_IDENTITY() AS INT);"

            Using connection = New SqlConnection(_connectionString)
                Using command = New SqlCommand(sql, connection)
                    command.Parameters.AddWithValue("@Folio", folio)
                    command.Parameters.AddWithValue("@Fecha", createdAt)
                    command.Parameters.AddWithValue("@CashierId", cashierId)
                    command.Parameters.AddWithValue("@Estado", CInt(SaleStatus.Borrador))

                    connection.Open()
                    Return CInt(command.ExecuteScalar())
                End Using
            End Using
        End Function

        Public Function GetSaleById(saleId As Integer) As Sale Implements ISalesRepository.GetSaleById
            Dim sale As Sale = Nothing

            Using connection = New SqlConnection(_connectionString)
                connection.Open()

                Using saleCommand = New SqlCommand("
SELECT Id, Folio, Fecha, CashierId, Subtotal, Tax, Total, Estado, AnuladaMotivo, AnuladaPor, AnuladaEn
FROM Sales
WHERE Id = @Id;", connection)
                    saleCommand.Parameters.AddWithValue("@Id", saleId)

                    Using reader = saleCommand.ExecuteReader()
                        If reader.Read() Then
                            sale = New Sale() With {
                                .Id = CInt(reader("Id")),
                                .Folio = CStr(reader("Folio")),
                                .Fecha = CDate(reader("Fecha")),
                                .CashierId = CInt(reader("CashierId")),
                                .Subtotal = CDec(reader("Subtotal")),
                                .Tax = CDec(reader("Tax")),
                                .Total = CDec(reader("Total")),
                                .Estado = CType(CInt(reader("Estado")), SaleStatus),
                                .AnuladaMotivo = If(reader("AnuladaMotivo") Is DBNull.Value, String.Empty, CStr(reader("AnuladaMotivo"))),
                                .AnuladaPor = If(reader("AnuladaPor") Is DBNull.Value, CType(Nothing, Integer?), CInt(reader("AnuladaPor"))),
                                .AnuladaEn = If(reader("AnuladaEn") Is DBNull.Value, CType(Nothing, DateTime?), CDate(reader("AnuladaEn")))
                            }
                        End If
                    End Using
                End Using

                If sale Is Nothing Then
                    Return Nothing
                End If

                Dim items As New List(Of SaleItem)()
                Using itemsCommand = New SqlCommand("
SELECT Id, SaleId, ProductId, Description, Qty, UnitPrice, Discount, LineTotal
FROM SaleItems
WHERE SaleId = @SaleId
ORDER BY Id;", connection)
                    itemsCommand.Parameters.AddWithValue("@SaleId", saleId)
                    Using reader = itemsCommand.ExecuteReader()
                        While reader.Read()
                            items.Add(New SaleItem() With {
                                .Id = CInt(reader("Id")),
                                .SaleId = CInt(reader("SaleId")),
                                .ProductId = CInt(reader("ProductId")),
                                .Description = CStr(reader("Description")),
                                .Qty = CDec(reader("Qty")),
                                .UnitPrice = CDec(reader("UnitPrice")),
                                .Discount = CDec(reader("Discount")),
                                .LineTotal = CDec(reader("LineTotal"))
                            })
                        End While
                    End Using
                End Using

                sale.ReplaceItems(items)
                sale.Estado = CType(CInt(sale.Estado), SaleStatus)
            End Using

            Return sale
        End Function

        Public Sub SaveSale(sale As Sale) Implements ISalesRepository.SaveSale
            Using connection = New SqlConnection(_connectionString)
                connection.Open()
                Using transaction = connection.BeginTransaction()
                    Using updateCommand = New SqlCommand("
UPDATE Sales
SET Subtotal = @Subtotal,
    Tax = @Tax,
    Total = @Total,
    Estado = @Estado,
    AnuladaMotivo = @AnuladaMotivo,
    AnuladaPor = @AnuladaPor,
    AnuladaEn = @AnuladaEn
WHERE Id = @Id;", connection, transaction)
                        updateCommand.Parameters.AddWithValue("@Subtotal", sale.Subtotal)
                        updateCommand.Parameters.AddWithValue("@Tax", sale.Tax)
                        updateCommand.Parameters.AddWithValue("@Total", sale.Total)
                        updateCommand.Parameters.AddWithValue("@Estado", CInt(sale.Estado))
                        updateCommand.Parameters.AddWithValue("@AnuladaMotivo", If(String.IsNullOrWhiteSpace(sale.AnuladaMotivo), CType(DBNull.Value, Object), sale.AnuladaMotivo))
                        updateCommand.Parameters.AddWithValue("@AnuladaPor", If(sale.AnuladaPor.HasValue, CType(sale.AnuladaPor.Value, Object), DBNull.Value))
                        updateCommand.Parameters.AddWithValue("@AnuladaEn", If(sale.AnuladaEn.HasValue, CType(sale.AnuladaEn.Value, Object), DBNull.Value))
                        updateCommand.Parameters.AddWithValue("@Id", sale.Id)
                        updateCommand.ExecuteNonQuery()
                    End Using

                    Using deleteItems = New SqlCommand("DELETE FROM SaleItems WHERE SaleId = @SaleId;", connection, transaction)
                        deleteItems.Parameters.AddWithValue("@SaleId", sale.Id)
                        deleteItems.ExecuteNonQuery()
                    End Using

                    For Each item In sale.Items
                        Using insertItem = New SqlCommand("
INSERT INTO SaleItems(SaleId, ProductId, Description, Qty, UnitPrice, Discount, LineTotal)
VALUES (@SaleId, @ProductId, @Description, @Qty, @UnitPrice, @Discount, @LineTotal);", connection, transaction)
                            insertItem.Parameters.AddWithValue("@SaleId", sale.Id)
                            insertItem.Parameters.AddWithValue("@ProductId", item.ProductId)
                            insertItem.Parameters.AddWithValue("@Description", item.Description)
                            insertItem.Parameters.AddWithValue("@Qty", item.Qty)
                            insertItem.Parameters.AddWithValue("@UnitPrice", item.UnitPrice)
                            insertItem.Parameters.AddWithValue("@Discount", item.Discount)
                            insertItem.Parameters.AddWithValue("@LineTotal", item.LineTotal)
                            insertItem.ExecuteNonQuery()
                        End Using
                    Next

                    transaction.Commit()
                End Using
            End Using
        End Sub

        Public Sub SavePayment(saleId As Integer, payment As PaymentDataDto) Implements ISalesRepository.SavePayment
            Using connection = New SqlConnection(_connectionString)
                Using command = New SqlCommand("
INSERT INTO Payments(SaleId, Method, Amount, Reference, PaidAt)
VALUES (@SaleId, @Method, @Amount, @Reference, @PaidAt);", connection)
                    command.Parameters.AddWithValue("@SaleId", saleId)
                    command.Parameters.AddWithValue("@Method", payment.Method)
                    command.Parameters.AddWithValue("@Amount", payment.Amount)
                    command.Parameters.AddWithValue("@Reference", If(String.IsNullOrWhiteSpace(payment.Reference), CType(DBNull.Value, Object), payment.Reference))
                    command.Parameters.AddWithValue("@PaidAt", DateTime.Now)

                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Function GetSalesList(filters As SalesFilterDto) As List(Of SaleListItemDto) Implements ISalesRepository.GetSalesList
            Dim result As New List(Of SaleListItemDto)()
            Dim sql As String = "
SELECT Id, Fecha, Folio, CashierId, Total, Estado
FROM Sales
WHERE (@DateFrom IS NULL OR Fecha >= @DateFrom)
  AND (@DateTo IS NULL OR Fecha < @DateToExclusive)
  AND (@Folio = '' OR Folio LIKE '%' + @Folio + '%')
  AND (@Status IS NULL OR Estado = @Status)
ORDER BY Fecha DESC;"

            Using connection = New SqlConnection(_connectionString)
                Using command = New SqlCommand(sql, connection)
                    command.Parameters.AddWithValue("@DateFrom", If(filters.DateFrom.HasValue, CType(filters.DateFrom.Value.Date, Object), DBNull.Value))
                    command.Parameters.AddWithValue("@DateTo", If(filters.DateTo.HasValue, CType(filters.DateTo.Value.Date, Object), DBNull.Value))
                    command.Parameters.AddWithValue("@DateToExclusive", If(filters.DateTo.HasValue, CType(filters.DateTo.Value.Date.AddDays(1), Object), DBNull.Value))
                    command.Parameters.AddWithValue("@Folio", If(filters.Folio, String.Empty))
                    command.Parameters.AddWithValue("@Status", If(filters.Status.HasValue, CType(CInt(filters.Status.Value), Object), DBNull.Value))

                    connection.Open()
                    Using reader = command.ExecuteReader()
                        While reader.Read()
                            result.Add(New SaleListItemDto() With {
                                .Id = CInt(reader("Id")),
                                .Fecha = CDate(reader("Fecha")),
                                .Folio = CStr(reader("Folio")),
                                .Cajero = CInt(reader("CashierId")),
                                .Total = CDec(reader("Total")),
                                .Estado = CType(CInt(reader("Estado")), SaleStatus)
                            })
                        End While
                    End Using
                End Using
            End Using

            Return result
        End Function
    End Class
End Namespace
