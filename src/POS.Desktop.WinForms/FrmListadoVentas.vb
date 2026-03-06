Imports POS.Application.Contracts
Imports POS.Application.Services
Imports POS.Domain.Models

Public Class FrmListadoVentas
    Inherits Form

    Private ReadOnly _service As SalesService
    Private ReadOnly _grid As DataGridView
    Private ReadOnly _dtFrom As DateTimePicker
    Private ReadOnly _dtTo As DateTimePicker
    Private ReadOnly _txtFolio As TextBox
    Private ReadOnly _cmbStatus As ComboBox

    Public Sub New(service As SalesService)
        _service = service

        Text = "Listado de ventas"
        Width = 900
        Height = 620
        StartPosition = FormStartPosition.CenterScreen
        PosTheme.StyleForm(Me)

        Dim lblFrom = New Label() With {.Left = 20, .Top = 20, .Width = 80, .Text = "Fecha desde"}
        _dtFrom = New DateTimePicker() With {.Left = 95, .Top = 16, .Width = 130, .Format = DateTimePickerFormat.Short, .ShowCheckBox = True, .Checked = False}
        PosTheme.StyleSubtle(lblFrom)
        PosTheme.StyleInput(_dtFrom)

        Dim lblTo = New Label() With {.Left = 240, .Top = 20, .Width = 80, .Text = "Fecha hasta"}
        _dtTo = New DateTimePicker() With {.Left = 315, .Top = 16, .Width = 130, .Format = DateTimePickerFormat.Short, .ShowCheckBox = True, .Checked = False}
        PosTheme.StyleSubtle(lblTo)
        PosTheme.StyleInput(_dtTo)

        Dim lblFolio = New Label() With {.Left = 460, .Top = 20, .Width = 45, .Text = "Folio"}
        _txtFolio = New TextBox() With {.Left = 505, .Top = 16, .Width = 110}
        PosTheme.StyleSubtle(lblFolio)
        PosTheme.StyleInput(_txtFolio)

        Dim lblStatus = New Label() With {.Left = 630, .Top = 20, .Width = 50, .Text = "Estado"}
        _cmbStatus = New ComboBox() With {.Left = 680, .Top = 16, .Width = 110, .DropDownStyle = ComboBoxStyle.DropDownList}
        _cmbStatus.Items.AddRange(New Object() {"Todos", "Borrador", "Cobrada", "Anulada"})
        _cmbStatus.SelectedIndex = 0
        PosTheme.StyleSubtle(lblStatus)
        PosTheme.StyleInput(_cmbStatus)

        Dim btnSearch = New Button() With {.Left = 800, .Top = 15, .Width = 75, .Text = "Buscar"}
        AddHandler btnSearch.Click, Sub() LoadSales()
        PosTheme.StyleButtonPrimary(btnSearch)

        _grid = New DataGridView() With {
            .Left = 20,
            .Top = 55,
            .Width = 855,
            .Height = 450,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoGenerateColumns = False
        }
        PosTheme.StyleGrid(_grid)
        AddHandler _grid.RowPrePaint, AddressOf OnGridRowPrePaint

        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Id", .DataPropertyName = "Id", .Width = 60})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Fecha", .DataPropertyName = "Fecha", .Width = 170})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Folio", .DataPropertyName = "Folio", .Width = 180})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Cajero", .DataPropertyName = "Cajero", .Width = 90})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Total", .DataPropertyName = "Total", .Width = 120})
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = "Estado", .DataPropertyName = "Estado", .Width = 120})

        Dim btnNew = New Button() With {.Left = 20, .Top = 520, .Width = 100, .Text = "Nueva venta"}
        AddHandler btnNew.Click, AddressOf OnNewSale
        PosTheme.StyleButtonPrimary(btnNew)

        Dim btnEdit = New Button() With {.Left = 130, .Top = 520, .Width = 110, .Text = "Editar borrador"}
        AddHandler btnEdit.Click, AddressOf OnEditDraft
        PosTheme.StyleButtonSecondary(btnEdit)

        Dim btnDetail = New Button() With {.Left = 250, .Top = 520, .Width = 100, .Text = "Ver detalle"}
        AddHandler btnDetail.Click, AddressOf OnViewDetail
        PosTheme.StyleButtonSecondary(btnDetail)

        Dim btnVoid = New Button() With {.Left = 360, .Top = 520, .Width = 100, .Text = "Anular"}
        AddHandler btnVoid.Click, AddressOf OnVoidSale
        PosTheme.StyleButtonDanger(btnVoid)

        Controls.AddRange({lblFrom, _dtFrom, lblTo, _dtTo, lblFolio, _txtFolio, lblStatus, _cmbStatus, btnSearch, _grid, btnNew, btnEdit, btnDetail, btnVoid})
        AddHandler Shown, Sub() LoadSales()
    End Sub

    Private Sub OnGridRowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs)
        If e.RowIndex < 0 OrElse e.RowIndex >= _grid.Rows.Count Then
            Return
        End If

        Dim rawStatus = _grid.Rows(e.RowIndex).Cells(5).Value
        If rawStatus Is Nothing Then
            Return
        End If

        Dim status As SaleStatus
        If [Enum].TryParse(rawStatus.ToString(), True, status) Then
            PosTheme.ApplySaleStatusStyle(_grid.Rows(e.RowIndex), status)
        End If
    End Sub

    Private Sub OnNewSale(sender As Object, e As EventArgs)
        Using frm = New FrmVentas(_service)
            frm.ShowDialog(Me)
        End Using

        LoadSales()
    End Sub

    Private Sub OnEditDraft(sender As Object, e As EventArgs)
        Dim selected = GetSelectedSaleId()
        If Not selected.HasValue Then
            Return
        End If

        Dim statusText = CStr(_grid.SelectedRows(0).Cells(5).Value)
        If Not String.Equals(statusText, SaleStatus.Borrador.ToString(), StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Solo puedes editar ventas en Borrador.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using frm = New FrmVentas(_service, selected.Value)
            frm.ShowDialog(Me)
        End Using

        LoadSales()
    End Sub

    Private Sub OnViewDetail(sender As Object, e As EventArgs)
        Dim selected = GetSelectedSaleId()
        If Not selected.HasValue Then
            Return
        End If

        Using frm = New FrmDetalleVenta(_service, selected.Value)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub OnVoidSale(sender As Object, e As EventArgs)
        Dim selected = GetSelectedSaleId()
        If Not selected.HasValue Then
            Return
        End If

        Dim statusText = CStr(_grid.SelectedRows(0).Cells(5).Value)
        If String.Equals(statusText, SaleStatus.Anulada.ToString(), StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("La venta ya esta anulada.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using frm = New FrmAnulacionVenta()
            If frm.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            Try
                _service.VoidSale(selected.Value, frm.ReasonResult, frm.UserIdResult)
                LoadSales()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Function GetSelectedSaleId() As Integer?
        If _grid.SelectedRows.Count = 0 Then
            MessageBox.Show("Selecciona una venta.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If

        Return CInt(_grid.SelectedRows(0).Cells(0).Value)
    End Function

    Private Sub LoadSales()
        Dim filter = New SalesFilterDto() With {
            .DateFrom = If(_dtFrom.Checked, _dtFrom.Value.Date, CType(Nothing, DateTime?)),
            .DateTo = If(_dtTo.Checked, _dtTo.Value.Date, CType(Nothing, DateTime?)),
            .Folio = _txtFolio.Text.Trim(),
            .Status = ParseStatus()
        }

        Try
            _grid.DataSource = _service.GetSalesList(filter)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ParseStatus() As SaleStatus?
        Select Case _cmbStatus.SelectedIndex
            Case 1
                Return SaleStatus.Borrador
            Case 2
                Return SaleStatus.Cobrada
            Case 3
                Return SaleStatus.Anulada
            Case Else
                Return Nothing
        End Select
    End Function
End Class
