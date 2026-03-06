Imports POS.Application.Contracts

Public Class FrmCobro
    Inherits Form

    Private ReadOnly _txtMethod As TextBox
    Private ReadOnly _numAmount As NumericUpDown
    Private ReadOnly _txtReference As TextBox
    Private _paymentResult As PaymentDataDto

    Public ReadOnly Property PaymentResult As PaymentDataDto
        Get
            Return _paymentResult
        End Get
    End Property

    Public Sub New(defaultAmount As Decimal)
        Text = "Cobrar venta"
        Width = 380
        Height = 260
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        PosTheme.StyleForm(Me)

        Dim lblMethod = New Label() With {.Left = 20, .Top = 20, .Width = 120, .Text = "Metodo"}
        _txtMethod = New TextBox() With {.Left = 150, .Top = 18, .Width = 180, .Text = "Efectivo"}
        PosTheme.StyleSubtle(lblMethod)
        PosTheme.StyleInput(_txtMethod)

        Dim lblAmount = New Label() With {.Left = 20, .Top = 60, .Width = 120, .Text = "Monto"}
        _numAmount = New NumericUpDown() With {
            .Left = 150,
            .Top = 58,
            .Width = 180,
            .DecimalPlaces = 2,
            .Maximum = 1000000,
            .Value = If(defaultAmount > 0D, defaultAmount, 0D)
        }
        PosTheme.StyleSubtle(lblAmount)
        PosTheme.StyleInput(_numAmount)

        Dim lblReference = New Label() With {.Left = 20, .Top = 100, .Width = 120, .Text = "Referencia"}
        _txtReference = New TextBox() With {.Left = 150, .Top = 98, .Width = 180}
        PosTheme.StyleSubtle(lblReference)
        PosTheme.StyleInput(_txtReference)

        Dim btnConfirm = New Button() With {.Left = 150, .Top = 150, .Width = 85, .Text = "Cobrar"}
        Dim btnCancel = New Button() With {.Left = 245, .Top = 150, .Width = 85, .Text = "Cancelar"}
        PosTheme.StyleButtonSuccess(btnConfirm)
        PosTheme.StyleButtonSecondary(btnCancel)

        AddHandler btnConfirm.Click, AddressOf OnConfirm
        AddHandler btnCancel.Click, Sub() DialogResult = DialogResult.Cancel

        Controls.AddRange({lblMethod, _txtMethod, lblAmount, _numAmount, lblReference, _txtReference, btnConfirm, btnCancel})
    End Sub

    Private Sub OnConfirm(sender As Object, e As EventArgs)
        If _numAmount.Value <= 0D Then
            MessageBox.Show("El monto debe ser mayor a cero.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        _paymentResult = New PaymentDataDto() With {
            .Method = If(String.IsNullOrWhiteSpace(_txtMethod.Text), "Efectivo", _txtMethod.Text.Trim()),
            .Amount = _numAmount.Value,
            .Reference = _txtReference.Text.Trim()
        }

        DialogResult = DialogResult.OK
    End Sub
End Class
