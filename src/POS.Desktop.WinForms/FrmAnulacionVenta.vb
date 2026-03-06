Public Class FrmAnulacionVenta
    Inherits Form

    Private ReadOnly _txtReason As TextBox
    Private ReadOnly _numUserId As NumericUpDown
    Private _reason As String
    Private _userId As Integer

    Public ReadOnly Property ReasonResult As String
        Get
            Return _reason
        End Get
    End Property

    Public ReadOnly Property UserIdResult As Integer
        Get
            Return _userId
        End Get
    End Property

    Public Sub New()
        Text = "Anular venta"
        Width = 420
        Height = 260
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        PosTheme.StyleForm(Me)

        Dim lblReason = New Label() With {.Left = 20, .Top = 20, .Width = 130, .Text = "Motivo"}
        _txtReason = New TextBox() With {.Left = 20, .Top = 45, .Width = 360, .Height = 80, .Multiline = True}
        PosTheme.StyleSubtle(lblReason)
        PosTheme.StyleInput(_txtReason)

        Dim lblUser = New Label() With {.Left = 20, .Top = 140, .Width = 130, .Text = "Usuario ID"}
        _numUserId = New NumericUpDown() With {.Left = 160, .Top = 138, .Width = 100, .Minimum = 1, .Maximum = 999999, .Value = 1}
        PosTheme.StyleSubtle(lblUser)
        PosTheme.StyleInput(_numUserId)

        Dim btnConfirm = New Button() With {.Left = 205, .Top = 180, .Width = 85, .Text = "Anular"}
        Dim btnCancel = New Button() With {.Left = 295, .Top = 180, .Width = 85, .Text = "Cancelar"}
        PosTheme.StyleButtonDanger(btnConfirm)
        PosTheme.StyleButtonSecondary(btnCancel)

        AddHandler btnConfirm.Click, AddressOf OnConfirm
        AddHandler btnCancel.Click, Sub() DialogResult = DialogResult.Cancel

        Controls.AddRange({lblReason, _txtReason, lblUser, _numUserId, btnConfirm, btnCancel})
    End Sub

    Private Sub OnConfirm(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(_txtReason.Text) Then
            MessageBox.Show("Debes capturar el motivo.", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        _reason = _txtReason.Text.Trim()
        _userId = CInt(_numUserId.Value)
        DialogResult = DialogResult.OK
    End Sub
End Class
