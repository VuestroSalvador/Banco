<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        GroupBox1 = New GroupBox()
        RdBtnAhorro = New RadioButton()
        RdBtnCorriente = New RadioButton()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        lbldescubierto = New Label()
        TxtBxnombreyapellido = New TextBox()
        TxtBxDireccion = New TextBox()
        TxtBxDni = New TextBox()
        TxtBxTelefono = New TextBox()
        TxtBxDescubierto = New TextBox()
        BtnAlta = New Button()
        BtnCancelar = New Button()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.PowderBlue
        GroupBox1.Controls.Add(RdBtnAhorro)
        GroupBox1.Controls.Add(RdBtnCorriente)
        GroupBox1.Location = New Point(0, 25)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(528, 71)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Tipo De Cuenta"
        ' 
        ' RdBtnAhorro
        ' 
        RdBtnAhorro.AutoSize = True
        RdBtnAhorro.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        RdBtnAhorro.Location = New Point(303, 25)
        RdBtnAhorro.Name = "RdBtnAhorro"
        RdBtnAhorro.Size = New Size(199, 34)
        RdBtnAhorro.TabIndex = 1
        RdBtnAhorro.TabStop = True
        RdBtnAhorro.Text = "Cuenta de Ahorro"
        RdBtnAhorro.UseVisualStyleBackColor = True
        ' 
        ' RdBtnCorriente
        ' 
        RdBtnCorriente.AutoSize = True
        RdBtnCorriente.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        RdBtnCorriente.Location = New Point(47, 25)
        RdBtnCorriente.Name = "RdBtnCorriente"
        RdBtnCorriente.Size = New Size(192, 34)
        RdBtnCorriente.TabIndex = 0
        RdBtnCorriente.TabStop = True
        RdBtnCorriente.Text = "Cuenta Corriente"
        RdBtnCorriente.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 140)
        Label1.Name = "Label1"
        Label1.Size = New Size(220, 32)
        Label1.TabIndex = 1
        Label1.Text = "Nombre Y Apellido"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(12, 194)
        Label2.Name = "Label2"
        Label2.Size = New Size(116, 32)
        Label2.TabIndex = 2
        Label2.Text = "Direccion"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(12, 258)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 32)
        Label3.TabIndex = 3
        Label3.Text = "DNI"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(12, 324)
        Label4.Name = "Label4"
        Label4.Size = New Size(113, 32)
        Label4.TabIndex = 4
        Label4.Text = "Telefono "
        ' 
        ' lbldescubierto
        ' 
        lbldescubierto.AutoSize = True
        lbldescubierto.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbldescubierto.Location = New Point(12, 395)
        lbldescubierto.Name = "lbldescubierto"
        lbldescubierto.Size = New Size(162, 32)
        lbldescubierto.TabIndex = 5
        lbldescubierto.Text = "Descubierto $"
        lbldescubierto.Visible = False
        ' 
        ' TxtBxnombreyapellido
        ' 
        TxtBxnombreyapellido.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtBxnombreyapellido.Location = New Point(238, 140)
        TxtBxnombreyapellido.Name = "TxtBxnombreyapellido"
        TxtBxnombreyapellido.Size = New Size(264, 35)
        TxtBxnombreyapellido.TabIndex = 6
        ' 
        ' TxtBxDireccion
        ' 
        TxtBxDireccion.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtBxDireccion.Location = New Point(238, 194)
        TxtBxDireccion.Name = "TxtBxDireccion"
        TxtBxDireccion.Size = New Size(264, 35)
        TxtBxDireccion.TabIndex = 7
        ' 
        ' TxtBxDni
        ' 
        TxtBxDni.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtBxDni.Location = New Point(238, 258)
        TxtBxDni.Name = "TxtBxDni"
        TxtBxDni.Size = New Size(264, 35)
        TxtBxDni.TabIndex = 8
        ' 
        ' TxtBxTelefono
        ' 
        TxtBxTelefono.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtBxTelefono.Location = New Point(238, 324)
        TxtBxTelefono.Name = "TxtBxTelefono"
        TxtBxTelefono.Size = New Size(264, 35)
        TxtBxTelefono.TabIndex = 9
        ' 
        ' TxtBxDescubierto
        ' 
        TxtBxDescubierto.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtBxDescubierto.Location = New Point(238, 392)
        TxtBxDescubierto.Name = "TxtBxDescubierto"
        TxtBxDescubierto.Size = New Size(264, 35)
        TxtBxDescubierto.TabIndex = 10
        TxtBxDescubierto.Visible = False
        ' 
        ' BtnAlta
        ' 
        BtnAlta.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        BtnAlta.Location = New Point(86, 497)
        BtnAlta.Name = "BtnAlta"
        BtnAlta.Size = New Size(153, 56)
        BtnAlta.TabIndex = 11
        BtnAlta.Text = "Alta"
        BtnAlta.UseVisualStyleBackColor = True
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        BtnCancelar.Location = New Point(266, 497)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(153, 56)
        BtnCancelar.TabIndex = 12
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 19F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Gainsboro
        ClientSize = New Size(529, 608)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnAlta)
        Controls.Add(TxtBxDescubierto)
        Controls.Add(TxtBxTelefono)
        Controls.Add(TxtBxDni)
        Controls.Add(TxtBxDireccion)
        Controls.Add(TxtBxnombreyapellido)
        Controls.Add(lbldescubierto)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RdBtnAhorro As RadioButton
    Friend WithEvents RdBtnCorriente As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lbldescubierto As Label
    Friend WithEvents TxtBxnombreyapellido As TextBox
    Friend WithEvents TxtBxDireccion As TextBox
    Friend WithEvents TxtBxDni As TextBox
    Friend WithEvents TxtBxTelefono As TextBox
    Friend WithEvents TxtBxDescubierto As TextBox
    Friend WithEvents BtnAlta As Button
    Friend WithEvents BtnCancelar As Button

End Class
