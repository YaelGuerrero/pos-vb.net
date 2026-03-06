Imports POS.Application.Contracts
Imports POS.Application.Services
Imports POS.Domain.Models

Public Class FrmVentas
    Inherits Form

    Private ReadOnly _service As SalesService
    Private _saleId As Integer

    Private ReadOnly _numCashier As NumericUpDown
    Private ReadOnly _lblSale As Label
    Private ReadOnly _numProduct As NumericUpDown
    Private ReadOnly _numQty As NumericUpDown
    Private ReadOnly _numPrice As NumericUpDown
    Private ReadOnly _numDiscount As NumericUpDown
    Private ReadOnly _grid As DataGridView
    Private ReadOnly _lblTotals As Label
    Private ReadOnly _btnFinalize As Button

    Public Sub New(service As SalesService, Optional saleId As Integer = 0)
        _service = service
        _saleId = saleId

        Text = "Venta"
        Width = 980
        Height = 620
        StartPosition = FormStartPosition.CenterParent
        PosTheme.StyleForm(Me)

        _lblSale = New Label() With {.Left = 20, .Top = 15, .Width = 400, .Height = 25, .Text = "Venta: (sin crear)"}
        PosTheme.StyleHeadline(_lblSale)

        Dim lblCashier = New Label() With {.Left = 20, .Top = 45, .Width = 70, .Text = "Cajero"}
        _numCashier = New NumericUpDown() With {.Left = 95, .Top = 43, .Width = 100, .Minimum = 1, .Maximum = 999999, .Value = 1}
        Dim btnCreateDraft = New Button() With {.Left = 210, .Top = 42, .Width = 140, .Text = "Crear borrador"}
        AddHandler btnCreateDraft.Click, AddressOf OnCreateDraft
        PosTheme.StyleSubtle(lblCashier)
        PosTheme.StyleInput(_numCashier)
        PosTheme.StyleButtonPrimary(btnCreateDraft)

        Dim lblProduct = New Label() With {.Left = 20, .Top = 90, .Width = 80, .Text = "Producto"}
        _numProduct = New NumericUpDown() With {.Left = 105, .Top = 88, .Width = 90, .Minimum = 1, .Maximum = 999999}
        PosTheme.StyleSubtle(lblProduct)
        PosTheme.StyleInput(_numProduct)

        Dim lblQty = New Label() With {.Left = 210, .Top = 90, .Width = 80, .Text = "Cantidad"}
        _numQty = New NumericUpDown() With {.Left = 280, .Top = 88, .Width = 90, .DecimalPlaces = 2, .Minimum = 1, .Maximum = 10000, .Value = 1}
        PosTheme.StyleSubtle(lblQty)
        PosTheme.StyleInput(_numQty)

        Dim lblPrice = New Label() With {.Left = 390, .Top = 90, .Width = 80, .Text = "Precio"}
        _numPrice = New NumericUpDown() With {.Left = 450, .Top = 88, .Width = 100, .DecimalPlaces = 2, .Maximum = 1000000}
        PosTheme.StyleSubtle(lblPrice)
        PosTheme.StyleInput(_numPrice)

        Dim lblDiscount = New Label() With {.Left = 565, .Top = 90, .Width = 80, .Text = "Descuento"}
        _numDiscount = New NumericUpDown() With {.Left = 640, .Top = 88, .Width = 100, .DecimalPlaces = 2, .Maximum = 1000000}
        PosTheme.StyleSubtle(lblDiscount)
        PosTheme.StyleInput(_numDiscount)

        Dim btnAdd = New Button() With {.Left = 760, .Top = 86, .Width = 170, .Text = "Agregar/Actualizar item"}
        AddHandler btnAdd.Click, AddressOf OnAddOrUpdateItem
        PosTheme.StyleButtonSecondary(btnAdd)

        _grid = New DataGridView() With {
            .Left = 20,
            .Top = 130,
            .Width = 910,
            .Height = 350,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoGenerateColumns = False
        }
        PosTheme.StyleGrid(_grid)
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Id", .DataPropertyName = "Id", .Width = 50})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Producto", .DataPropertyName = "ProductId", .Width = 90})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Descripcion", .DataPropertyName = "Description", .Width = 230})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Cantidad", .DataPropertyName = "Qty", .Width = 90})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "P. Unit", .DataPropertyName = "UnitPrice", .Width = 90})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Desc", .DataPropertyName = "Discount", .Width = 80})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Total", .DataPropertyName = "LineTotal", .Width = 100})

        Dim btnRemove = New Button() With {.Left = 20, .Top = 495, .Width = 120, .Text = "Quitar item"}
        AddHandler btnRemove.Click, AddressOf OnRemoveItem
        PosTheme.StyleButtonDanger(btnRemove)

        _btnFinalize = New Button() With {.Left = 150, .Top = 495, .Width = 120, .Text = "Cobrar venta"}
        AddHandler _btnFinalize.Click, AddressOf OnFinalize
        PosTheme.StyleButtonSuccess(_btnFinalize)

        Dim btnRefresh = New Button() With {.Left = 280, .Top = 495, .Width = 100, .Text = "Refrescar"}
        AddHandler btnRefresh.Click, Sub() LoadSale()
        PosTheme.StyleButtonSecondary(btnRefresh)

        Dim btnClose = New Button() With {.Left = 830, .Top = 495, .Width = 100, .Text = "Cerrar"}
        AddHandler btnClose.Click, Sub() Close()
        PosTheme.StyleButtonSecondary(btnClose)

        _lblTotals = New Label() With {.Left = 400, .Top = 500, .Width = 420, .Height = 25, .TextAlign = ContentAlignment.MiddleRight}
        PosTheme.StyleTotal(_lblTotals)

        Controls.AddRange({_lblSale, lblCashier, _numCashier, btnCreateDraft, lblProduct, _numProduct, lblQty, _numQty, lblPrice, _numPrice, lblDiscount, _numDiscount, btnAdd, _grid, btnRemove, _btnFinalize, btnRefresh, _lblTotals, btnClose})

        AddHandler Shown, AddressOf OnShownForm
    End Sub

    Private Sub OnShownForm(sender As Object, e As EventArgs)
        If _saleId > 0 Then
            LoadSale()
        Else
            UpdateSaleHeader(0, String.Empty, SaleStatus.Borrador)
        End If
    End Sub

    Private Sub OnCreateDraft(sender As Object, e As EventArgs)
        Try
            _saleId = _service.CreateDraftSale(CInt(_numCashier.Value))
            LoadSale()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub OnAddOrUpdateItem(sender As Object, e As EventArgs)
        If Not EnsureSaleCreated() Then
            Return
        End If

        Try
            _service.AddOrUpdateSaleItem(_saleId, CInt(_numProduct.Value), _numQty.Value, _numPrice.Value, _numDiscount.Value)
            LoadSale()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub OnRemoveItem(sender As Object, e As EventArgs)
        If Not EnsureSaleCreated() Then
            Return
        End If

        If _grid.SelectedRows.Count = 0 Then
            MessageBox.Show("Selecciona un item.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim itemId = CInt(_grid.SelectedRows(0).Cells(0).Value)
            _service.RemoveSaleItem(_saleId, itemId)
            LoadSale()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub OnFinalize(sender As Object, e As EventArgs)
        If Not EnsureSaleCreated() Then
            Return
        End If

        Try
            Dim detail = _service.GetSaleDetail(_saleId)
            Using frm = New FrmCobro(detail.Total)
                If frm.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                _service.FinalizeSale(_saleId, frm.PaymentResult)
            End Using

            LoadSale()
            MessageBox.Show("Venta cobrada correctamente.", "Venta", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function EnsureSaleCreated() As Boolean
        If _saleId > 0 Then
            Return True
        End If

        MessageBox.Show("Primero crea un borrador de venta.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Return False
    End Function

    Private Sub LoadSale()
        If _saleId <= 0 Then
            Return
        End If

        Dim detail = _service.GetSaleDetail(_saleId)
        _grid.DataSource = detail.Items
        _lblTotals.Text = $"Subtotal: {detail.Subtotal:C2}  IVA: {detail.Tax:C2}  Total: {detail.Total:C2}"
        UpdateSaleHeader(detail.Id, detail.Folio, detail.Estado)
    End Sub

    Private Sub UpdateSaleHeader(id As Integer, folio As String, status As SaleStatus)
        If id <= 0 Then
            _lblSale.Text = "Venta: (sin crear)"
            _btnFinalize.Enabled = False
            Return
        End If

        _lblSale.Text = $"Venta #{id} | Folio: {folio} | Estado: {status}"
        _btnFinalize.Enabled = (status = SaleStatus.Borrador)
    End Sub
End Class
