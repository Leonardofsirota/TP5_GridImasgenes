<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.pTop = New System.Windows.Forms.Panel()
        Me.txtFoto = New System.Windows.Forms.TextBox()
        Me.txtSaldo = New System.Windows.Forms.TextBox()
        Me.txtApellido = New System.Windows.Forms.TextBox()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.rdbMujer = New System.Windows.Forms.RadioButton()
        Me.rdbHombre = New System.Windows.Forms.RadioButton()
        Me.btnFoto = New System.Windows.Forms.Button()
        Me.LSaldo = New System.Windows.Forms.Label()
        Me.LSexo = New System.Windows.Forms.Label()
        Me.LFecha = New System.Windows.Forms.Label()
        Me.LApellido = New System.Windows.Forms.Label()
        Me.LNombre = New System.Windows.Forms.Label()
        Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.pbFoto = New System.Windows.Forms.PictureBox()
        Me.DDatos = New System.Windows.Forms.DataGridView()
        Me.ofdFoto = New System.Windows.Forms.OpenFileDialog()
        Me.pTop.SuspendLayout()
        CType(Me.pbFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DDatos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pTop
        '
        Me.pTop.BackgroundImage = Global.TP5_GridImagenes.My.Resources.Resources.images
        Me.pTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pTop.Controls.Add(Me.txtFoto)
        Me.pTop.Controls.Add(Me.txtSaldo)
        Me.pTop.Controls.Add(Me.txtApellido)
        Me.pTop.Controls.Add(Me.txtNombre)
        Me.pTop.Controls.Add(Me.rdbMujer)
        Me.pTop.Controls.Add(Me.rdbHombre)
        Me.pTop.Controls.Add(Me.btnFoto)
        Me.pTop.Controls.Add(Me.LSaldo)
        Me.pTop.Controls.Add(Me.LSexo)
        Me.pTop.Controls.Add(Me.LFecha)
        Me.pTop.Controls.Add(Me.LApellido)
        Me.pTop.Controls.Add(Me.LNombre)
        Me.pTop.Controls.Add(Me.dtpFecha)
        Me.pTop.Controls.Add(Me.btnGuardar)
        Me.pTop.Font = New System.Drawing.Font("Papyrus", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pTop.ForeColor = System.Drawing.Color.White
        Me.pTop.Location = New System.Drawing.Point(53, 12)
        Me.pTop.Name = "pTop"
        Me.pTop.Size = New System.Drawing.Size(370, 294)
        Me.pTop.TabIndex = 0
        '
        'txtFoto
        '
        Me.txtFoto.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtFoto.Font = New System.Drawing.Font("Play", 10.0!)
        Me.txtFoto.Location = New System.Drawing.Point(120, 194)
        Me.txtFoto.Name = "txtFoto"
        Me.txtFoto.Size = New System.Drawing.Size(214, 23)
        Me.txtFoto.TabIndex = 13
        '
        'txtSaldo
        '
        Me.txtSaldo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtSaldo.Font = New System.Drawing.Font("Play", 10.0!)
        Me.txtSaldo.Location = New System.Drawing.Point(120, 164)
        Me.txtSaldo.Name = "txtSaldo"
        Me.txtSaldo.Size = New System.Drawing.Size(214, 23)
        Me.txtSaldo.TabIndex = 12
        '
        'txtApellido
        '
        Me.txtApellido.Font = New System.Drawing.Font("Play", 10.0!)
        Me.txtApellido.Location = New System.Drawing.Point(120, 53)
        Me.txtApellido.Name = "txtApellido"
        Me.txtApellido.Size = New System.Drawing.Size(214, 23)
        Me.txtApellido.TabIndex = 11
        '
        'txtNombre
        '
        Me.txtNombre.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtNombre.Font = New System.Drawing.Font("Play", 10.0!)
        Me.txtNombre.Location = New System.Drawing.Point(120, 23)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(214, 23)
        Me.txtNombre.TabIndex = 10
        '
        'rdbMujer
        '
        Me.rdbMujer.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.rdbMujer.AutoSize = True
        Me.rdbMujer.BackColor = System.Drawing.Color.Transparent
        Me.rdbMujer.Font = New System.Drawing.Font("Papyrus", 12.0!)
        Me.rdbMujer.Location = New System.Drawing.Point(218, 121)
        Me.rdbMujer.Name = "rdbMujer"
        Me.rdbMujer.Size = New System.Drawing.Size(70, 29)
        Me.rdbMujer.TabIndex = 9
        Me.rdbMujer.TabStop = True
        Me.rdbMujer.Text = "Mujer"
        Me.rdbMujer.UseVisualStyleBackColor = False
        '
        'rdbHombre
        '
        Me.rdbHombre.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.rdbHombre.AutoSize = True
        Me.rdbHombre.BackColor = System.Drawing.Color.Transparent
        Me.rdbHombre.Font = New System.Drawing.Font("Papyrus", 12.0!)
        Me.rdbHombre.Location = New System.Drawing.Point(123, 121)
        Me.rdbHombre.Name = "rdbHombre"
        Me.rdbHombre.Size = New System.Drawing.Size(89, 29)
        Me.rdbHombre.TabIndex = 8
        Me.rdbHombre.TabStop = True
        Me.rdbHombre.Text = "Hombre"
        Me.rdbHombre.UseVisualStyleBackColor = False
        '
        'btnFoto
        '
        Me.btnFoto.BackColor = System.Drawing.SystemColors.Control
        Me.btnFoto.Font = New System.Drawing.Font("Play", 9.749999!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFoto.ForeColor = System.Drawing.Color.Black
        Me.btnFoto.Location = New System.Drawing.Point(24, 194)
        Me.btnFoto.Name = "btnFoto"
        Me.btnFoto.Size = New System.Drawing.Size(90, 24)
        Me.btnFoto.TabIndex = 7
        Me.btnFoto.Text = "Foto"
        Me.btnFoto.UseVisualStyleBackColor = False
        '
        'LSaldo
        '
        Me.LSaldo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LSaldo.AutoSize = True
        Me.LSaldo.BackColor = System.Drawing.Color.Transparent
        Me.LSaldo.Location = New System.Drawing.Point(18, 157)
        Me.LSaldo.Name = "LSaldo"
        Me.LSaldo.Size = New System.Drawing.Size(82, 34)
        Me.LSaldo.TabIndex = 6
        Me.LSaldo.Text = "Saldo:"
        '
        'LSexo
        '
        Me.LSexo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LSexo.AutoSize = True
        Me.LSexo.BackColor = System.Drawing.Color.Transparent
        Me.LSexo.Location = New System.Drawing.Point(18, 118)
        Me.LSexo.Name = "LSexo"
        Me.LSexo.Size = New System.Drawing.Size(74, 34)
        Me.LSexo.TabIndex = 5
        Me.LSexo.Text = "Sexo:"
        '
        'LFecha
        '
        Me.LFecha.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LFecha.AutoSize = True
        Me.LFecha.BackColor = System.Drawing.Color.Transparent
        Me.LFecha.Location = New System.Drawing.Point(18, 84)
        Me.LFecha.Name = "LFecha"
        Me.LFecha.Size = New System.Drawing.Size(194, 34)
        Me.LFecha.TabIndex = 4
        Me.LFecha.Text = "Fecha Nacimiento:"
        '
        'LApellido
        '
        Me.LApellido.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LApellido.AutoSize = True
        Me.LApellido.BackColor = System.Drawing.Color.Transparent
        Me.LApellido.Location = New System.Drawing.Point(18, 50)
        Me.LApellido.Name = "LApellido"
        Me.LApellido.Size = New System.Drawing.Size(104, 34)
        Me.LApellido.TabIndex = 3
        Me.LApellido.Text = "Apellido:"
        '
        'LNombre
        '
        Me.LNombre.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LNombre.AutoSize = True
        Me.LNombre.BackColor = System.Drawing.Color.Transparent
        Me.LNombre.Location = New System.Drawing.Point(18, 16)
        Me.LNombre.Name = "LNombre"
        Me.LNombre.Size = New System.Drawing.Size(96, 34)
        Me.LNombre.TabIndex = 2
        Me.LNombre.Text = "Nombre:"
        '
        'dtpFecha
        '
        Me.dtpFecha.Font = New System.Drawing.Font("Play", 9.749999!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFecha.Location = New System.Drawing.Point(218, 88)
        Me.dtpFecha.Name = "dtpFecha"
        Me.dtpFecha.Size = New System.Drawing.Size(116, 23)
        Me.dtpFecha.TabIndex = 1
        '
        'btnGuardar
        '
        Me.btnGuardar.AutoSize = True
        Me.btnGuardar.Font = New System.Drawing.Font("Play", 9.749999!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGuardar.ForeColor = System.Drawing.Color.Black
        Me.btnGuardar.Image = CType(resources.GetObject("btnGuardar.Image"), System.Drawing.Image)
        Me.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnGuardar.Location = New System.Drawing.Point(142, 240)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(91, 36)
        Me.btnGuardar.TabIndex = 0
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnGuardar.UseVisualStyleBackColor = True
        '
        'pbFoto
        '
        Me.pbFoto.BackColor = System.Drawing.SystemColors.ControlDark
        Me.pbFoto.BackgroundImage = Global.TP5_GridImagenes.My.Resources.Resources.avatar
        Me.pbFoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbFoto.Location = New System.Drawing.Point(454, 12)
        Me.pbFoto.Name = "pbFoto"
        Me.pbFoto.Size = New System.Drawing.Size(294, 294)
        Me.pbFoto.TabIndex = 1
        Me.pbFoto.TabStop = False
        '
        'DDatos
        '
        Me.DDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DDatos.Location = New System.Drawing.Point(12, 330)
        Me.DDatos.Name = "DDatos"
        Me.DDatos.Size = New System.Drawing.Size(776, 219)
        Me.DDatos.TabIndex = 2
        '
        'ofdFoto
        '
        Me.ofdFoto.FileName = "OpenFileDialog1"
        Me.ofdFoto.Filter = "Archivos de imagen|*.jpg;*.png;*.jpeg|Todos los archivos|*.*"
        Me.ofdFoto.Title = "Seleccione una imagen"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.TP5_GridImagenes.My.Resources.Resources.cuadros_negros
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(800, 561)
        Me.Controls.Add(Me.DDatos)
        Me.Controls.Add(Me.pbFoto)
        Me.Controls.Add(Me.pTop)
        Me.Name = "Form1"
        Me.Text = "Formulario con Grid"
        Me.pTop.ResumeLayout(False)
        Me.pTop.PerformLayout()
        CType(Me.pbFoto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DDatos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pTop As Panel
    Friend WithEvents btnGuardar As Button
    Friend WithEvents pbFoto As PictureBox
    Friend WithEvents dtpFecha As DateTimePicker
    Friend WithEvents DDatos As DataGridView
    Friend WithEvents LNombre As Label
    Friend WithEvents LSaldo As Label
    Friend WithEvents LSexo As Label
    Friend WithEvents LFecha As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents rdbMujer As RadioButton
    Friend WithEvents rdbHombre As RadioButton
    Friend WithEvents btnFoto As Button
    Friend WithEvents txtFoto As TextBox
    Friend WithEvents txtSaldo As TextBox
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents ofdFoto As OpenFileDialog
End Class
