Public Class Cuenta
    Private Shared contador As Integer = 1
    Private _id, _descubierto, _saldo As Integer
    Private _nombre, _direccion, _dni, _telefono As String
    Private _tipocuenta As Char



    Public ReadOnly Property id As Integer
        Get
            Return _id
        End Get
    End Property

    Public Property descubierto As Integer
        Get
            Return _descubierto
        End Get
        Set(value As Integer)
            If (Me._tipocuenta = "C") Then
                _descubierto = value
            Else
                _descubierto = 0
            End If
        End Set
    End Property

    Public ReadOnly Property saldo As Integer
        Get
            Return _saldo
        End Get
    End Property

    Public Property nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property

    Public Property direccion As String
        Get
            Return _direccion
        End Get
        Set(value As String)
            _direccion = value
        End Set
    End Property

    Public Property dni As String
        Get
            Return _dni
        End Get
        Set(value As String)
            _dni = value
        End Set
    End Property

    Public Property telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
        End Set
    End Property

    Public Property tipocuenta As Char
        Get
            Return _tipocuenta
        End Get
        Set(value As Char)
            If (value = "C" Or value = "A") Then
                _tipocuenta = value
            Else
                MsgBox("Tipo de cuenta no válido. Use 'C' para corriente o 'A' para ahorro.")
            End If
        End Set
    End Property

    Public Sub New()
        _id = contador
        contador += 1
    End Sub
    Public Sub New(nombre As String, direccion As String, dni As String, telefono As String, descubierto As Integer, saldo As Integer, tipocuenta As Char)
        _id = contador
        contador += 1
        Me.nombre = nombre
        Me.direccion = direccion
        Me.dni = dni
        Me.telefono = telefono
        Me.tipocuenta = tipocuenta
        Me.descubierto = descubierto
        _saldo = saldo

    End Sub

    Public Function datos()
        Return "Cliente: " & Me.nombre & " ID: " & _id & " - Direccion: " & Me.direccion & " -Telefono: " & Me.telefono & " -DNI: " & Me.dni & " -Tipo de cuenta: " & Me.tipocuenta
    End Function

    Public Function depositar(monto As Integer)
        If (monto > 0) Then
            _saldo = _saldo + monto
            MsgBox("Monto Depositado Con Exito.")
        Else
            MsgBox("El monto a depositar debe ser positivo.")
        End If
    End Function

    Public Function extraer(monto As Integer)
        If (Me.tipocuenta = "C") Then
            If (monto > _saldo + Me.descubierto) Then
                Return False
            Else
                _saldo = _saldo - monto
                Return True
            End If
        End If
        If (Me.tipocuenta = "A") Then
            If (monto > _saldo) Then
                Return False
            Else
                _saldo = _saldo - monto
                Return True
            End If
        End If
    End Function

    Public Function extraer()
        If (_saldo < 0) Then
            Return False
        Else

            _saldo = 0
            Return True
        End If
    End Function
End Class