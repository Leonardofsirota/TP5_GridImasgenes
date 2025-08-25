Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar DataGridView
        With DDatos
            .Columns.Clear()

            ' Columna Nombre
            .Columns.Add("Nombre", "Nombre")
            .Columns.Add("Apellido", "Apellido")
            .Columns.Add("Fecha", "Fecha Nac.")
            .Columns.Add("Sexo", "Sexo")
            .Columns.Add("Saldo", "Saldo")

            ' Columna Foto
            Dim colFoto As New DataGridViewImageColumn()
            colFoto.Name = "Foto"
            colFoto.HeaderText = "Foto"
            colFoto.ImageLayout = DataGridViewImageCellLayout.Zoom
            .Columns.Add(colFoto)

            ' Botón Eliminar
            Dim colBtn As New DataGridViewButtonColumn()
            colBtn.Name = "Eliminar"
            colBtn.HeaderText = "Acción"
            colBtn.Text = "Eliminar"
            colBtn.UseColumnTextForButtonValue = True
            .Columns.Add(colBtn)
        End With
    End Sub
    Private Sub btnFoto_Click(sender As Object, e As EventArgs) Handles btnFoto.Click
        ' Abrir cuadro de diálogo
        If ofdFoto.ShowDialog() = DialogResult.OK Then
            ' Obtener ruta seleccionada
            Dim rutaSeleccionada As String = ofdFoto.FileName

            ' Nombre del archivo sin ruta
            Dim nombreArchivo As String = System.IO.Path.GetFileName(rutaSeleccionada)

            ' Carpeta destino en bin\Debug\Fotos
            Dim carpetaDestino As String = System.IO.Path.Combine(Application.StartupPath, "Fotos")

            ' Si no existe la carpeta, la creamos
            If Not System.IO.Directory.Exists(carpetaDestino) Then
                System.IO.Directory.CreateDirectory(carpetaDestino)
            End If

            ' Ruta final donde copiaremos la foto
            Dim rutaDestino As String = System.IO.Path.Combine(carpetaDestino, nombreArchivo)

            ' Copiar archivo seleccionado a la carpeta Fotos (sobrescribir si ya existe)
            System.IO.File.Copy(rutaSeleccionada, rutaDestino, True)

            ' Mostrar el nombre del archivo en el TextBox
            txtFoto.Text = rutaDestino

            ' Mostrar la imagen en el PictureBox
            pbFoto.Image = Image.FromFile(rutaDestino)
            pbFoto.SizeMode = PictureBoxSizeMode.StretchImage
        End If
    End Sub

    Private Sub txtNombre_Leave(sender As Object, e As EventArgs) Handles txtNombre.Leave
        txtNombre.Text = FormatearTexto(txtNombre.Text)
    End Sub

    Private Sub txtApellido_Leave(sender As Object, e As EventArgs) Handles txtApellido.Leave
        txtApellido.Text = FormatearTexto(txtApellido.Text)
    End Sub

    Private Function FormatearTexto(valor As String) As String
        valor = System.Text.RegularExpressions.Regex.Replace(valor, "\s+", " ")
        valor = valor.Trim()
        If String.IsNullOrEmpty(valor) Then
            Return String.Empty
        End If

        ' Primera letra en mayúscula, resto en minúscula
        Dim primera As String = valor.Substring(0, 1).ToUpper()
        Dim resto As String = ""
        If valor.Length > 1 Then
            resto = valor.Substring(1).ToLower()
        End If

        Return primera & resto
    End Function

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        ' Tomar datos
        Dim nombre As String = txtNombre.Text.Trim()
        Dim apellido As String = txtApellido.Text.Trim()
        Dim fechaNac As String = dtpFecha.Value.ToShortDateString()
        Dim sexo As String = If(rdbHombre.Checked, "Hombre", "Mujer")
        Dim saldo As Decimal

        If Not Decimal.TryParse(txtSaldo.Text, saldo) Then
            MessageBox.Show("Ingrese un saldo válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Imagen del PictureBox
        Dim img As Image = pbFoto.Image
        If img Is Nothing Then
            MessageBox.Show("Debe seleccionar una foto antes de guardar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Agregar fila al DataGridView
        Dim index As Integer = DDatos.Rows.Add(nombre, apellido, fechaNac, sexo, saldo, img)

        ' Poner el botón eliminar (el texto ya está definido en la columna)
        ' No es necesario asignar valor porque UseColumnTextForButtonValue = True

        ' Colorear fila si saldo < 50
        If saldo < 50 Then
            DDatos.Rows(index).DefaultCellStyle.BackColor = Color.Red
        End If

        ' Limpiar controles
        txtNombre.Clear()
        txtApellido.Clear()
        txtSaldo.Clear()
        rdbHombre.Checked = False
        rdbMujer.Checked = False
        pbFoto.Image = Nothing
        txtFoto.Clear()
    End Sub

    Private Sub DDatos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DDatos.CellContentClick
        If e.RowIndex >= 0 AndAlso DDatos.Columns(e.ColumnIndex).Name = "Eliminar" Then
            Dim nombre As String = DDatos.Rows(e.RowIndex).Cells("Nombre").Value.ToString()
            Dim apellido As String = DDatos.Rows(e.RowIndex).Cells("Apellido").Value.ToString()

            Dim resp = MessageBox.Show($"¿Está seguro de eliminar al cliente {nombre} {apellido}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            If resp = DialogResult.Yes Then
                DDatos.Rows.RemoveAt(e.RowIndex)
            End If
        End If
    End Sub

    Private Sub DDatos_SelectionChanged(sender As Object, e As EventArgs) Handles DDatos.SelectionChanged
        If DDatos.CurrentRow IsNot Nothing AndAlso Not DDatos.CurrentRow.IsNewRow Then
            txtNombre.Text = DDatos.CurrentRow.Cells("Nombre").Value.ToString()
            txtApellido.Text = DDatos.CurrentRow.Cells("Apellido").Value.ToString()
            dtpFecha.Value = DateTime.Parse(DDatos.CurrentRow.Cells("Fecha").Value.ToString())
            txtSaldo.Text = DDatos.CurrentRow.Cells("Saldo").Value.ToString()

            ' Sexo
            Dim sexo As String = DDatos.CurrentRow.Cells("Sexo").Value.ToString()
            If sexo = "Hombre" Then
                rdbHombre.Checked = True
            Else
                rdbMujer.Checked = True
            End If

            ' Foto
            Dim img As Image = TryCast(DDatos.CurrentRow.Cells("Foto").Value, Image)
            If img IsNot Nothing Then
                pbFoto.Image = img
            End If
        End If
    End Sub
End Class
