Imports POS.Application.Services

Public Class FrmDetalleVenta
    Inherits Form

    Private ReadOnly _service As SalesService
    Private ReadOnly _saleId As Integer
    Private ReadOnly _lblHeader As Label
    Private ReadOnly _grid As DataGridView
    Private ReadOnly _lblTotals As Label

    Public Sub New(service As SalesService, saleId As Integer)
        _service = service
        _saleId = saleId

        Text = $"Detalle de venta #{saleId}"
        Width = 760
        Height = 520
        StartPosition = FormStartPosition.CenterParent
        PosTheme.StyleForm(Me)

        _lblHeader = New Label() With {.Left = 20, .Top = 20, .Width = 700, .Height = 45}
        PosTheme.StyleHeadline(_lblHeader)
        _grid = New DataGridView() With {
            .Left = 20,
            .Top = 75,
            .Width = 700,
            .Height = 330,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoGenerateColumns = False
        }
        PosTheme.StyleGrid(_grid)

        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Id", .DataPropertyName = "Id", .Width = 50})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Producto", .DataPropertyName = "ProductId", .Width = 80})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Descripcion", .DataPropertyName = "Description", .Width = 220})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Cantidad", .DataPropertyName = "Qty", .Width = 80})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "P. Unit", .DataPropertyName = "UnitPrice", .Width = 80})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Desc", .DataPropertyName = "Discount", .Width = 70})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Total", .DataPropertyName = "LineTotal", .Width = 90})

        _lblTotals = New Label() With {.Left = 20, .Top = 420, .Width = 700, .Height = 35}
        PosTheme.StyleTotal(_lblTotals)
        Dim btnClose = New Button() With {.Left = 640, .Top = 450, .Width = 80, .Text = "Cerrar"}
        AddHandler btnClose.Click, Sub() Close()
        PosTheme.StyleButtonSecondary(btnClose)

        Controls.AddRange({_lblHeader, _grid, _lblTotals, btnClose})
        AddHandler Shown, AddressOf OnShownForm
    End Sub

    Private Sub OnShownForm(sender As Object, e As EventArgs)
        Try
            Dim detail = _service.GetSaleDetail(_saleId)
            _lblHeader.Text = $"Folio: {detail.Folio} | Fecha: {detail.Fecha:g} | Cajero: {detail.CashierId} | Estado: {detail.Estado}"
            _grid.DataSource = detail.Items
            _lblTotals.Text = $"Subtotal: {detail.Subtotal:C2}   IVA: {detail.Tax:C2}   Total: {detail.Total:C2}"
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
        End Try
    End Sub
End Class
