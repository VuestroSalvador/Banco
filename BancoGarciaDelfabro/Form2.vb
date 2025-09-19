Public Class Form2
    Private cuenta1 As Cuenta
    Public Sub New(cuenta As Cuenta)
        InitializeComponent()
        cuenta1 = cuenta
        TxtBxSALDODISPONIBLE.Text = cuenta1.saldo
    End Sub
    Private Sub BtnDeposito_Click(sender As Object, e As EventArgs) Handles BtnDeposito.Click
        cuenta1.depositar(Convert.ToInt32(TxtBxImporte.Text))
        TxtBxSALDODISPONIBLE.Text = cuenta1.saldo
    End Sub

    Private Sub BtnExtraccion_Click(sender As Object, e As EventArgs) Handles BtnExtraccion.Click
        If (cuenta1.extraer(Convert.ToInt32(TxtBxImporte.Text)) = False) Then
            MsgBox("No posee saldo suficiente para realizar la extraccion.")
        Else
            MsgBox("Extraccion realizada con exito.")
        End If
        TxtBxSALDODISPONIBLE.Text = cuenta1.saldo
    End Sub

    Private Sub BtnCerrarCuenta_Click(sender As Object, e As EventArgs) Handles BtnCerrarCuenta.Click
        If (cuenta1.extraer() = False) Then
            MsgBox("No puede cerrar la cuenta si posee saldo negativo.")
        Else
            MsgBox("Cuenta cerrada con exito.")
            Me.Hide()
            Form1.Show()
        End If

    End Sub

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        End
    End Sub
End Class