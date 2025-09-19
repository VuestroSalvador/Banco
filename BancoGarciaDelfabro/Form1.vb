Public Class Form1
    Public cuenta1 As Cuenta = New Cuenta()
    Private Sub RdBtnCorriente_CheckedChanged(sender As Object, e As EventArgs) Handles RdBtnCorriente.CheckedChanged
        lbldescubierto.Visible = True
        TxtBxDescubierto.Visible = True
    End Sub

    Private Sub RdBtnAhorro_CheckedChanged(sender As Object, e As EventArgs) Handles RdBtnAhorro.CheckedChanged
        lbldescubierto.Visible = False
        TxtBxDescubierto.Visible = False
    End Sub

    Private Sub BtnAlta_Click(sender As Object, e As EventArgs) Handles BtnAlta.Click
        Dim tipocuenta As Char = "A"c
        Dim descubierto As Integer = 0


        If (RdBtnCorriente.Checked) Then
            tipocuenta = "C"c
            descubierto = Convert.ToInt32(TxtBxDescubierto.Text)

        End If

        cuenta1 = New Cuenta(
            TxtBxnombreyapellido.Text,
            TxtBxDireccion.Text,
            TxtBxDni.Text,
            TxtBxTelefono.Text,
            descubierto,
            0,
            tipocuenta
        )

        MsgBox(cuenta1.datos())
        Me.Hide()
        Dim frm2 As New Form2(cuenta1)
        frm2.Show()
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        End
    End Sub
End Class
