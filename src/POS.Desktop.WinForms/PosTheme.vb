Imports System.Drawing
Imports POS.Domain.Models

Public NotInheritable Class PosTheme
    Public Shared ReadOnly ColorCanvas As Color = ColorTranslator.FromHtml("#F4F1E8")
    Public Shared ReadOnly ColorSurface As Color = ColorTranslator.FromHtml("#FFFCF5")
    Public Shared ReadOnly ColorBorder As Color = ColorTranslator.FromHtml("#D8D0C0")
    Public Shared ReadOnly ColorInk As Color = ColorTranslator.FromHtml("#1F1F1F")
    Public Shared ReadOnly ColorInkSoft As Color = ColorTranslator.FromHtml("#5B5B5B")
    Public Shared ReadOnly ColorPrimary As Color = ColorTranslator.FromHtml("#1F5E7A")
    Public Shared ReadOnly ColorSuccess As Color = ColorTranslator.FromHtml("#2E7D32")
    Public Shared ReadOnly ColorDanger As Color = ColorTranslator.FromHtml("#B3261E")
    Public Shared ReadOnly ColorWarning As Color = ColorTranslator.FromHtml("#8D6B1A")

    Private Sub New()
    End Sub

    Public Shared Sub StyleForm(form As Form)
        form.BackColor = ColorCanvas
        form.ForeColor = ColorInk
        form.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
    End Sub

    Public Shared Sub StyleHeadline(label As Label)
        label.ForeColor = ColorInk
        label.Font = New Font("Segoe UI Semibold", 11.5F, FontStyle.Bold)
    End Sub

    Public Shared Sub StyleSubtle(label As Label)
        label.ForeColor = ColorInkSoft
        label.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
    End Sub

    Public Shared Sub StyleTotal(label As Label)
        label.ForeColor = ColorPrimary
        label.Font = New Font("Consolas", 11.5F, FontStyle.Bold)
    End Sub

    Public Shared Sub StyleInput(control As Control)
        control.BackColor = Color.White
        control.ForeColor = ColorInk
        control.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
    End Sub

    Public Shared Sub StyleButtonPrimary(button As Button)
        StyleButtonBase(button, ColorPrimary, Color.White)
    End Sub

    Public Shared Sub StyleButtonSuccess(button As Button)
        StyleButtonBase(button, ColorSuccess, Color.White)
    End Sub

    Public Shared Sub StyleButtonDanger(button As Button)
        StyleButtonBase(button, ColorDanger, Color.White)
    End Sub

    Public Shared Sub StyleButtonSecondary(button As Button)
        StyleButtonBase(button, ColorSurface, ColorInk)
        button.FlatAppearance.BorderColor = ColorBorder
        button.FlatAppearance.BorderSize = 1
    End Sub

    Private Shared Sub StyleButtonBase(button As Button, back As Color, fore As Color)
        button.BackColor = back
        button.ForeColor = fore
        button.FlatStyle = FlatStyle.Flat
        button.FlatAppearance.BorderSize = 0
        button.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        button.Cursor = Cursors.Hand
    End Sub

    Public Shared Sub StyleGrid(grid As DataGridView)
        grid.BackgroundColor = ColorSurface
        grid.BorderStyle = BorderStyle.FixedSingle
        grid.GridColor = ColorBorder
        grid.EnableHeadersVisualStyles = False
        grid.RowHeadersVisible = False
        grid.MultiSelect = False
        grid.DefaultCellStyle.BackColor = ColorSurface
        grid.DefaultCellStyle.ForeColor = ColorInk
        grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DCEAF1")
        grid.DefaultCellStyle.SelectionForeColor = ColorInk
        grid.DefaultCellStyle.Font = New Font("Segoe UI", 9.2F, FontStyle.Regular)
        grid.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#E7E0D2")
        grid.ColumnHeadersDefaultCellStyle.ForeColor = ColorInk
        grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 9.2F, FontStyle.Bold)
        grid.ColumnHeadersHeight = 34
        grid.DefaultCellStyle.Padding = New Padding(4, 2, 4, 2)
        grid.RowTemplate.Height = 28
    End Sub

    Public Shared Sub ApplySaleStatusStyle(row As DataGridViewRow, status As SaleStatus)
        Select Case status
            Case SaleStatus.Cobrada
                row.DefaultCellStyle.ForeColor = ColorSuccess
            Case SaleStatus.Anulada
                row.DefaultCellStyle.ForeColor = ColorDanger
            Case Else
                row.DefaultCellStyle.ForeColor = ColorWarning
        End Select
    End Sub
End Class
