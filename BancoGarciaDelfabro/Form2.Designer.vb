<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        GroupBox1 = New GroupBox()
        BtnSalir = New Button()
        BtnCerrarCuenta = New Button()
        BtnExtraccion = New Button()
        BtnDeposito = New Button()
        TxtBxImporte = New TextBox()
        Label2 = New Label()
        GroupBox2 = New GroupBox()
        TxtBxSALDODISPONIBLE = New TextBox()
        Label1 = New Label()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.PowderBlue
        GroupBox1.Controls.Add(BtnSalir)
        GroupBox1.Controls.Add(BtnCerrarCuenta)
        GroupBox1.Controls.Add(BtnExtraccion)
        GroupBox1.Controls.Add(BtnDeposito)
        GroupBox1.Controls.Add(TxtBxImporte)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Location = New Point(48, 202)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(437, 370)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        ' 
        ' BtnSalir
        ' 
        BtnSalir.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        BtnSalir.Location = New Point(266, 268)
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Size = New Size(118, 67)
        BtnSalir.TabIndex = 6
        BtnSalir.Text = "Salir"
        BtnSalir.UseVisualStyleBackColor = True
        ' 
        ' BtnCerrarCuenta
        ' 
        BtnCerrarCuenta.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        BtnCerrarCuenta.Location = New Point(38, 268)
        BtnCerrarCuenta.Name = "BtnCerrarCuenta"
        BtnCerrarCuenta.Size = New Size(219, 67)
        BtnCerrarCuenta.TabIndex = 5
        BtnCerrarCuenta.Text = "Cerrar Cuenta"
        BtnCerrarCuenta.UseVisualStyleBackColor = True
        ' 
        ' BtnExtraccion
        ' 
        BtnExtraccion.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        BtnExtraccion.Location = New Point(217, 166)
        BtnExtraccion.Name = "BtnExtraccion"
        BtnExtraccion.Size = New Size(167, 67)
        BtnExtraccion.TabIndex = 4
        BtnExtraccion.Text = "Extraccion"
        BtnExtraccion.UseVisualStyleBackColor = True
        ' 
        ' BtnDeposito
        ' 
        BtnDeposito.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        BtnDeposito.Location = New Point(38, 166)
        BtnDeposito.Name = "BtnDeposito"
        BtnDeposito.Size = New Size(162, 67)
        BtnDeposito.TabIndex = 3
        BtnDeposito.Text = "Deposito"
        BtnDeposito.UseVisualStyleBackColor = True
        ' 
        ' TxtBxImporte
        ' 
        TxtBxImporte.Font = New Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtBxImporte.Location = New Point(75, 90)
        TxtBxImporte.Name = "TxtBxImporte"
        TxtBxImporte.Size = New Size(262, 46)
        TxtBxImporte.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 24F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(138, 42)
        Label2.Name = "Label2"
        Label2.Size = New Size(159, 45)
        Label2.TabIndex = 1
        Label2.Text = "Importe $"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.PowderBlue
        GroupBox2.Controls.Add(TxtBxSALDODISPONIBLE)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Location = New Point(48, 47)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(437, 128)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        ' 
        ' TxtBxSALDODISPONIBLE
        ' 
        TxtBxSALDODISPONIBLE.Enabled = False
        TxtBxSALDODISPONIBLE.Font = New Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtBxSALDODISPONIBLE.Location = New Point(206, 50)
        TxtBxSALDODISPONIBLE.Name = "TxtBxSALDODISPONIBLE"
        TxtBxSALDODISPONIBLE.Size = New Size(209, 46)
        TxtBxSALDODISPONIBLE.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 24F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(60, 49)
        Label1.Name = "Label1"
        Label1.Size = New Size(127, 45)
        Label1.TabIndex = 0
        Label1.Text = "Saldo $"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 19F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gainsboro
        ClientSize = New Size(530, 605)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Name = "Form2"
        Text = "Form2"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TxtBxSALDODISPONIBLE As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnDeposito As Button
    Friend WithEvents TxtBxImporte As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnSalir As Button
    Friend WithEvents BtnCerrarCuenta As Button
    Friend WithEvents BtnExtraccion As Button
End Class
