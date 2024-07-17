Imports VB = Microsoft.VisualBasic
Imports System.IO
Imports System.Diagnostics
Imports System.Threading
Imports System.Globalization

Public Class Form1

    Dim idproceso As Integer = 0

    Public Function GetSettingItem(ByVal File As String, ByVal Identifier As String) As String
        Dim S As New IO.StreamReader(File) : Dim Result As String = ""
        Do While (S.Peek <> -1)
            Dim Line As String = S.ReadLine
            If Line.ToLower.StartsWith(Identifier.ToLower & "=") Then
                Result = Line.Substring(Identifier.Length + 1)
            End If
        Loop
        Return Result
    End Function

    Public Sub WriteSettingItem(ByVal File As String, ByVal Periodo As String, ByVal Activacion As String)
        Dim rutaArchivo As String = File

        Dim lineas As String() = {"[Tiempo]", "#      Periodo: Es un valor que especifica cada cuánto se ejecutará el graficador (en minutos).
", "#   Activacion: Es un parámetro que mientras cambie antes de que se cumpla el minuto el programa Graficador se mantiene activo.", "", "Periodo=" + Periodo, "Activacion=" + Activacion}

        Using escritor As StreamWriter = New StreamWriter(rutaArchivo)
            For Each linea As String In lineas
                escritor.WriteLine(linea)
            Next
        End Using

    End Sub

    Private Function Sincronizar()
        Dim cad
        Dim FechaAct As Date
        FechaAct = DateTime.Now.ToLongDateString()
        TextBox5.Text = DateTime.Now.ToString("hh:mm:ss")
        Dim Fecha = Format(FechaAct, "dd/MM/yyyy")
        '----------------------

        'D Setea Fecha y Hora
        '!<TYPE><ADDR>D<00yymmdd00hhmmss><CS><CR>
        cad = "!" + TextBox17.Text + "D" + "00" + Mid(Fecha, 9, 2) + Mid(Fecha, 4, 2) + Mid(Fecha, 1, 2) + "00" + Mid(TextBox5.Text, 1, 2) + Mid(TextBox5.Text, 4, 2) + Mid(TextBox5.Text, 7, 2)
        Dim Suma = CheckSum(Mid(cad, 2, Len(cad)))
        cad = "!" + TextBox17.Text + "D" + "00" + Mid(Fecha, 9, 2) + Mid(Fecha, 4, 2) + Mid(Fecha, 1, 2) + "00" + Mid(TextBox5.Text, 1, 2) + Mid(TextBox5.Text, 4, 2) + Mid(TextBox5.Text, 7, 2) + Suma
        Enviar(cad)
        Return 0
    End Function

    Private Function CheckSum(cadena As String) As String
        Dim charValue As Char
        Dim asciiValue As String
        Dim caracter As String
        Dim valfin = 0
        Dim a
        For a = 1 To Len(cadena)
            caracter = Mid(cadena, a, 1)
            charValue = CChar(caracter)
            asciiValue = Convert.ToByte(charValue)
            valfin += asciiValue
        Next a

        CheckSum = Mid(Hex(valfin), Len(Hex(valfin)) - 1, 2)
        'MsgBox(CheckSum)
    End Function

    Private Function NormNumerica(cadena As String) As String
        On Error GoTo a
        Dim cad2 = cadena
        cad2 = cad2.Replace(".", ",")

        If Mid(cad2, 1, 1) = "," Then
            cad2 = "0" + cad2
        End If

        Dim nume1 = CDbl(cad2)
        nume1 = Math.Round(nume1, 2)

        Dim cad1 = Mid(Str(nume1), 2, Len(Str(nume1)))
        cad1 = cad1.Replace(".", ",")

        If CDbl(cad1) > 99.99 Then
            cad1 = "99,99"
        End If

        If CDbl(cad1) < 0.01 Then
            cad1 = "00,01"
        End If

        If Len(cad1) = 0 Then
            cad1 = "01,00"
        End If
        If Len(cad1) = 1 Then
            cad1 = "0" + cad1 + ",00"
        End If
        If Len(cad1) = 2 Then
            cad1 = cad1 + ",00"
        End If
        If Len(cad1) = 3 Then
            If Mid(cad1, 2, 1) = "," Then
                cad1 = "0" + cad1 + "0"
            End If
        End If
        If Len(cad1) = 4 Then
            If Mid(cad1, 2, 1) = "," Then
                cad1 = "0" + cad1
            End If
            If Mid(cad1, 3, 1) = "," Then
                cad1 = cad1 + "0"
            End If
        End If
        If Len(cad1) >= 5 Then
            If Mid(cad1, 2, 1) = "," Then
                cad1 = "0" + Mid(cad1, 1, 4)
            End If
            If Mid(cad1, 3, 1) = "," Then
                cad1 = Mid(cad1, 1, 5)
            End If
        End If
        cad2 = cad1
        nume1 = CDbl(cad2)
        NormNumerica = cad2
        Exit Function
a:
        NormNumerica = "01,00"
        Exit Function
    End Function
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer2.Enabled = False
        'Dim bytes(13) As Byte

        'Dim bytes() As Byte = {&H21, &H54, &H31, &H36, &H31, &H39, &H31, &H35, &H32, &H31, &H37, &H32, &H35, &HD}
        'Dim bytes() As Byte = {&H21, &H54, &H31, &H36, &H31, &H39, &H33, &H31, &H42, &H44, &H42, &H35, &H31, &HD}
        '21 54 31 36 31 39 33 31 42 44 42 35 31 0d

        'Dim bytes(14) As Byte
        'bytes(1) = &H21
        'bytes(2) = &H54
        'bytes(3) = &H31
        'bytes(4) = &H36
        'bytes(5) = &H31
        'bytes(6) = &H39
        'bytes(7) = &H33
        'bytes(8) = &H31
        'bytes(9) = &H42
        'bytes(10) = &H44
        'bytes(11) = &H42
        'bytes(12) = &H35
        'bytes(13) = &H31
        'bytes(14) = &HD

        'Dim str As String = TextBox1.Text
        'Dim byteArray() As Byte
        'byteArray = System.Text.ASCIIEncoding.ASCII.GetBytes(str)
        'Dim bytes(byteArray.Length + 1) As Byte
        'For i As Integer = 0 To byteArray.Length - 1
        'Dim cad = byteArray(i).ToString("x")
        'Dim cad2 = Convert.ToInt32(cad, 16)
        'bytes(i + 1) = cad2
        'Next
        'bytes(byteArray.Length + 1) = &HD
        'SerialPort1.Write(bytes, 0, bytes.Length)
        'TextBox1.Text = ""

        Dim cad
        Dim Suma
        cad = "!" + TextBox17.Text + TextBox1.Text
        Suma = CheckSum(Mid(cad, 2, Len(cad)))
        cad = "!" + TextBox17.Text + TextBox1.Text + Suma
        Enviar(cad)
    End Sub

    Private Sub ScanPort_Click(sender As Object, e As EventArgs) Handles ScanPort.Click
        CPort.Items.Clear()
        Dim port As Array
        Dim j As Integer

        port = IO.Ports.SerialPort.GetPortNames()
        CPort.Items.AddRange(port)
        j = CPort.Items.Count
        j = j - j
        Try
            CPort.SelectedIndex = j
        Catch ex As Exception
            Dim final As DialogResult
            final = MessageBox.Show("Puerto no detectado", "", MessageBoxButtons.OK)
            CPort.Text = ""
            CPort.Items.Clear()
            Call Form1_Load(Me, e)
        End Try

        Connect.Enabled = True
        Connect.BringToFront()
        CPort.DroppedDown = True

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        Me.CenterToParent()
        Connect.Enabled = False
        Connect.BringToFront()
        Disconnect.Enabled = False
        Disconnect.SendToBack()
        BaudRate.Items.Clear()
        BaudRate.Items.Add("1200")
        BaudRate.Items.Add("2400")
        BaudRate.Items.Add("4800")
        BaudRate.Items.Add("9600")
        BaudRate.Items.Add("19200")
        BaudRate.Items.Add("38400")
        BaudRate.Items.Add("57600")
        BaudRate.Items.Add("115200")
        BaudRate.SelectedItem = "9600"
        TextBox17.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Modelo")

        Dim Modo = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "MDI")

        If Modo <> "basico" And Modo <> "abanzado" Then
            Modo = "basico"
        End If

        If Modo = "basico" Then
            Button19.Text = "Avanzado >>>"
            Basico()
        End If

        If Modo = "avanzado" Then
            Button19.Text = "<<< Básico"
            Avanzado()
        End If

        TextBox54.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "DN")
        TextBox72.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "TDL")
        TextBox70.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "TDG")
        TextBox73.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "TDR")
        TextBox77.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "SDE")

        TextBox82.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "SalidaDatos")
        TextBox83.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "SalidaImagenes")
        TextBox84.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "PythonScript")

        If Mid(TextBox82.Text, 1, 1) = "\" Then
            TextBox82.Text = Application.StartupPath + TextBox82.Text
        End If

        If Mid(TextBox83.Text, 1, 1) = "\" Then
            TextBox83.Text = Application.StartupPath + TextBox83.Text
        End If

        If Mid(TextBox84.Text, 1, 1) = "\" Then
            TextBox84.Text = Application.StartupPath + TextBox84.Text
        End If

        TextBox78.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Graficar")
        TextBox79.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "GPDH")
        TextBox80.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "PAG")
        TextBox81.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "DAG")

        TextBox93.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Unidades")
        TextBox94.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "FDFecha")
        TextBox95.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "FDHora")
        TextBox96.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "EEFH")

        Dim separador As String = TextBox96.Text
        If separador.Substring(0, 2) = "//" Then
            TextBox96.Text = Mid(TextBox96.Text, 3, Len(TextBox96.Text))
        End If
        If separador.Substring(separador.Length - 2) = "//" Then
            TextBox96.Text = Mid(TextBox96.Text, 1, Len(TextBox96.Text) - 2)
        End If

        Dim horaActual As DateTime = DateTime.Now

        'Redondea la hora actual al intervalo de 15 minutos más cercano
        Dim horaRedondeada As DateTime = RedondearHora(horaActual, TimeSpan.FromMinutes(Val(TextBox114.Text)))

        TextBox113.Text = horaRedondeada.ToString("hh:mm:ss")
    End Sub

    Private Sub Connect_Click(sender As Object, e As EventArgs) Handles Connect.Click
        On Error GoTo a
        Connect.Enabled = False
        Connect.SendToBack()
        SerialPort1.BaudRate = BaudRate.SelectedItem
        SerialPort1.PortName = CPort.SelectedItem
        SerialPort1.Open()
        Timer1.Start()
        Disconnect.Enabled = True
        Label25.Visible = False
        Label25.Text = "CONECTADO"
        Label25.ForeColor = Color.Lime
        Label25.Visible = True
        Disconnect.BringToFront()

        Label24.Visible = False
        Label24.Text = "ACCEDIENDO A CONFIGURACIÓN"
        Label24.ForeColor = Color.Orange
        Label24.Visible = True

        TextBox34.Text = "0" 'Evita que se abra el panel de configuración cuando termina de actualizar los datos
        GroupBox3.Visible = True
        TextBox39.Text = "0"
        Timer4.Interval = Val(TextBox77.Text)
        Timer4.Enabled = True

        Timer5.Enabled = False
        Panel6.Visible = False
        Panel5.Visible = False
        TextBox36.Text = "0"
        TextBox38.Text = "0"
        TextBox76.Text = "0"
        Panel4.Visible = False
        Panel4.Width = 0
        Exit Sub
a:
        Label25.Visible = False
        Label25.Text = "ERROR DE CONEXIÓN"
        Label25.ForeColor = Color.Red
        Label25.Visible = True
        Connect.Enabled = True
        Disconnect.Enabled = False
        Connect.Visible = True
        Disconnect.Visible = False
        Exit Sub
    End Sub

    Private Function Desconectar()
        Disconnect.Enabled = False
        Disconnect.SendToBack()
        Timer1.Stop()
        SerialPort1.Close()
        Label25.Visible = False
        Label25.Text = "DESCONECTADO"
        Label25.ForeColor = Color.Red
        Label25.Visible = True
        Connect.Enabled = True
        Connect.BringToFront()

        Timer1.Stop()
        Timer2.Stop()
        Timer3.Stop()
        Timer4.Stop()
        Timer5.Stop()
        Timer7.Stop()
        Timer8.Stop()
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = False
        Button18.Enabled = False
        Button5.Enabled = False
        Button17.Enabled = False
        Button7.Enabled = False
        Button8.Enabled = False
        Button14.Enabled = False
        Button15.Enabled = False

        Panel1.Visible = False

        GroupBox3.Visible = False
        TextBox34.Text = "0"

        TextBox7.Text = ""
        TextBox2.Text = ""
        TextBox18.Text = ""
        TextBox27.Text = ""
        TextBox53.Text = ""
        TextBox52.Text = ""
        TextBox51.Text = ""
        TextBox50.Text = ""

        TextBox9.Text = ""
        TextBox10.Text = ""
        TextBox11.Text = ""
        TextBox12.Text = ""
        TextBox13.Text = ""
        TextBox14.Text = ""
        TextBox15.Text = ""
        TextBox16.Text = ""
        TextBox19.Text = ""
        TextBox20.Text = ""
        TextBox21.Text = ""
        TextBox22.Text = ""
        TextBox23.Text = ""
        TextBox24.Text = ""
        TextBox25.Text = ""
        TextBox26.Text = ""
        TextBox1.Text = ""
        TextBox67.Text = ""
        TextBox68.Text = ""

        TextBox56.Text = "0"
        TextBox57.Text = "0"
        TextBox58.Text = "0"
        TextBox59.Text = "0"
        TextBox60.Text = "0"
        TextBox61.Text = "0"
        TextBox62.Text = "0"
        TextBox63.Text = "0"
        TextBox64.Text = "0"

        TextBox4.Text = "60"

        Label47.ForeColor = Color.White
        Label48.ForeColor = Color.White
        Label49.ForeColor = Color.White
        Label50.ForeColor = Color.White
        Label51.ForeColor = Color.White
        Label52.ForeColor = Color.White
        Label53.ForeColor = Color.White
        Label54.ForeColor = Color.White

        Label24.Text = "DETENIDO"
        Label24.ForeColor = Color.Red

        RadioButton3.Checked = True
        RadioButton4.Checked = False
        RichTextBox1.Text = ""
        Return 0
    End Function

    Private Sub Disconnect_Click(sender As Object, e As EventArgs) Handles Disconnect.Click
        Desconectar()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        'Timer de Lectura de Datos
        'On Error Resume Next
        RichTextBox1.Text = RichTextBox1.Text + SerialPort1.ReadExisting().ToString
        If RichTextBox1.Lines.Length = 1 Then
            TextBox7.Text = RichTextBox1.Lines(RichTextBox1.Lines.Length - 1)
        End If
        If RichTextBox1.Lines.Length > 1 Then
            TextBox7.Text = RichTextBox1.Lines(RichTextBox1.Lines.Length - 2)
        End If

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If RadioButton5.Checked = False Then
            Timer2.Enabled = False
            TextBox36.Text = "0" 'Avance de la barra de progreso, sensado y guardado
            TextBox76.Text = "0"
            TextBox38.Text = "0" 'Progreso
            If Checkbox1.Checked = False Then
                TextBox39.Text = "1" 'Envío Iniciar Online sin PDH
            End If
            If Checkbox1.Checked = True Then
                TextBox39.Text = "8" 'Envío Iniciar Online con PDH
            End If

            Dim horaActual As DateTime = DateTime.Now
            TextBox116.Text = horaActual.ToString()

            TextBox32.Text = "0"
            Timer4.Interval = Val(TextBox77.Text)
            Timer4.Enabled = True
        End If
        If RadioButton5.Checked = True Then
            MsgBox("No es posible iniciar (En Línea), con una frecuencia de muestreo en segundos. Por favor configure el muestreo en minutos u horas")
        End If
    End Sub

    Private Sub Progreso()
        'Progreso de la barra de estado - Incremento
        Dim timeporeinicio = Val(TextBox73.Text)

        If Checkbox1.Checked = False Then
            Panel4.Visible = True
            Dim Maximo = Panel2.Width - 4
            If RadioButton5.Checked = True And RadioButton1.Checked = False And RadioButton2.Checked = False Then
                'Segundos
                Dim cad = Str(Maximo / Val(TextBox33.Text))
                TextBox38.Text = Mid(cad, 2, Len(cad))
            End If
            If RadioButton1.Checked = True And RadioButton2.Checked = False And RadioButton5.Checked = False Then
                'Minutos
                Dim cad = Str(Maximo / (Val(TextBox33.Text) * 60))
                TextBox38.Text = Mid(cad, 2, Len(cad))
            End If
            If RadioButton2.Checked = True And RadioButton1.Checked = False And RadioButton5.Checked = False Then
                'Horas
                Dim cad = Str(Maximo / (Val(TextBox33.Text) * 60 * 60))
                TextBox38.Text = Mid(cad, 2, Len(cad))
            End If
        End If

        If Checkbox1.Checked = True Then
            Panel4.Visible = True
            Dim Maximo = Panel2.Width - 4
            'minutos
            Dim cad = Str(Maximo / (Val(TextBox35.Text) * 60))
            TextBox38.Text = Mid(cad, 2, Len(cad))
            Panel6.Width = ((Val(TextBox35.Text) - timeporeinicio) * Panel5.Width) / Val(TextBox35.Text)
            Panel5.Visible = True
            Panel6.Visible = True
        End If
    End Sub

    Private Sub Progreso2()
        Dim Maximo = Panel14.Width - 4
        'minutos
        Dim cad = Str(Maximo / (Val(TextBox86.Text) * 60))
        TextBox89.Text = Mid(cad, 2, Len(cad))
    End Sub

    Private Sub Enviar(dato As String)
        Try
            Dim str As String = dato
            Dim byteArray() As Byte
            byteArray = System.Text.ASCIIEncoding.ASCII.GetBytes(str)
            Dim bytes(byteArray.Length + 1) As Byte
            For i As Integer = 0 To byteArray.Length - 1
                Dim cad = byteArray(i).ToString("x")
                Dim cad2 = Convert.ToInt32(cad, 16)
                bytes(i + 1) = cad2
            Next
            bytes(byteArray.Length + 1) = &HD
            SerialPort1.Write(bytes, 0, bytes.Length)
        Catch
            Desconectar()
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Timer2.Enabled = False
        If TextBox55.Text = "0" Then
            Timer5.Enabled = False
            TextBox36.Text = "0"
            TextBox76.Text = "0"
            TextBox38.Text = "0"
            Panel4.Visible = False
            Panel6.Visible = False
            Panel5.Visible = False
            TextBox39.Text = "3" 'Detener
            TextBox32.Text = "0"
            Timer4.Interval = Val(TextBox77.Text)
            Timer4.Enabled = True
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Timer2.Enabled = False
        TextBox39.Text = "2" 'Envío Iniciar Offline
        TextBox32.Text = "0"
        Timer4.Interval = Val(TextBox77.Text)
        Timer4.Enabled = True
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        Dim lines() As String = RichTextBox1.Text.Split(vbLf)
        Dim startIndex As Integer = 0
        For i As Integer = 0 To lines.Length - 1
            RichTextBox1.Select(startIndex, lines(i).Length)

            If lines(i).StartsWith("!") Then
                RichTextBox1.SelectionColor = Color.Green
                RichTextBox1.SelectionFont = New Font(RichTextBox1.SelectionFont, FontStyle.Bold)

            ElseIf lines(i).StartsWith(":") Then
                RichTextBox1.SelectionColor = Color.DodgerBlue
                RichTextBox1.SelectionFont = New Font(RichTextBox1.SelectionFont, FontStyle.Bold)
            Else

                RichTextBox1.SelectionColor = Color.Black
            End If
            startIndex += lines(i).Length + vbLf.Length

        Next
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        TextBox71.Text = TextBox71.Text + 1
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        'Timer de Reloj del Programa
        TextBox5.Text = DateTime.Now.ToString("hh:mm:ss")
        TextBox8.Text = DateTime.Now.ToString("hh:mm:ss")
        TextBox6.Text = DateTime.Now.ToLongDateString()
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        TextBox71.Text = "0"
        If Val(TextBox4.Text) > 0 Then
            Timer2.Interval = 1000
            Timer2.Enabled = True
        End If
    End Sub

    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged
        If TextBox7.Text = "" Then
            Limpiar()
        End If

        If Len(TextBox7.Text) = 77 Then
            If Mid(TextBox7.Text, 1, 6) = ":" + TextBox17.Text Then
                If Mid(TextBox7.Text, 7, 1) = "1" Then
                    TextBox18.Text = Mid(TextBox7.Text, 8, 4)
                    Dim cad = Mid(TextBox7.Text, 12, 64)
                    'Dato de Partículas
                    If TextBox30.Text = "0" Then
                        CodT10(cad)
                    End If
                    'Datos de Config
                    If TextBox30.Text = "1" Then
                        CodT11(cad)
                    End If
                    'Datos de Config 2
                    If TextBox30.Text = "2" Then
                        CodT12(cad)
                    End If
                End If
            End If
        End If

        If Len(TextBox7.Text) = 45 Then
            If Mid(TextBox7.Text, 1, 6) = ":" + TextBox17.Text Then
                If Mid(TextBox7.Text, 7, 1) = "3" Then
                    TextBox18.Text = Mid(TextBox7.Text, 8, 4)
                    Dim cad = Mid(TextBox7.Text, 12, 32)
                    'Datos de Config 3
                    If TextBox30.Text = "3" Then
                        CodT13(cad)
                    End If
                End If
            End If
        End If

        If Len(TextBox7.Text) = 45 Then
            If Mid(TextBox7.Text, 1, 6) = ":" + TextBox17.Text Then
                If Mid(TextBox7.Text, 7, 1) = "F" Then
                    TextBox18.Text = Mid(TextBox7.Text, 8, 4)
                    Dim cad = Mid(TextBox7.Text, 8, 36)
                    'Estado Actual
                    If TextBox30.Text = "0" Then
                        CodT14(cad)
                    End If
                End If
            End If
        End If

        If Len(TextBox7.Text) = 25 Then
            If Mid(TextBox7.Text, 1, 6) = ":" + TextBox17.Text Then
                If Mid(TextBox7.Text, 7, 1) = "E" Then
                    Dim cad = Mid(TextBox7.Text, 8, 16)
                    'Estado Actual de Fecha y Hora del Equipo
                    CodT15(cad)
                End If
            End If
        End If
    End Sub

    Private Sub CodT10(cadena As String)
        'Respuesta de Entrada de Datos
        'Código !T16190017825

        Dim A(31) As String
        Dim j As Integer
        Dim T1, Indice
        j = 0
        For i = 1 To Len(cadena) Step 2
            A(j) = Mid(cadena, i, 2)
            j += 1
        Next


        '***** ÚLTIMO *****
        'Total de Partículas
        Indice = 0
        If Val(A(Indice)) = 0 Then
            TextBox9.Text = "0"
            TextBox97.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox9.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox97.Text = TextBox9.Text
        End If

        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox9.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox97.Text = TextBox9.Text
        End If
        '-------------------

        'Partículas PM10
        Indice = 2
        If Val(A(Indice)) = 0 Then
            TextBox10.Text = "0"
            TextBox98.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox10.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox98.Text = TextBox10.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox10.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox98.Text = TextBox10.Text
        End If
        '-------------------

        'Partículas PM2.5
        Indice = 4
        If Val(A(Indice)) = 0 Then
            TextBox11.Text = "0"
            TextBox99.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox11.Text = Str(CInt("&H" & A(Indice + 1)) / 100)
            TextBox99.Text = TextBox11.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox11.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 100)
            TextBox99.Text = TextBox11.Text
        End If
        '-------------------

        'Partículas PM1
        Indice = 6
        If Val(A(Indice)) = 0 Then
            TextBox12.Text = "0"
            TextBox100.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox12.Text = Str(CInt("&H" & A(Indice + 1)) / 100)
            TextBox100.Text = TextBox12.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox12.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 100)
            TextBox100.Text = TextBox12.Text
        End If
        '-------------------

        'Temperatura
        Indice = 8
        If Val(A(Indice)) = 0 Then
            TextBox13.Text = "0"
            TextBox101.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox13.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox101.Text = TextBox13.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox13.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox101.Text = TextBox13.Text
        End If
        '-------------------

        'Humedad
        Indice = 10
        If Val(A(Indice)) = 0 Then
            TextBox14.Text = "0"
            TextBox102.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox14.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox102.Text = TextBox14.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox14.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox102.Text = TextBox14.Text
        End If
        '-------------------

        'Velocidad del Viento
        Indice = 12
        If Val(A(Indice)) = 0 Then
            TextBox15.Text = "0"
            TextBox103.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox15.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox103.Text = TextBox15.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox15.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox103.Text = TextBox15.Text
        End If
        '-------------------

        'Dirección del Viento
        Indice = 14
        If Val(A(Indice)) = 0 Then
            TextBox16.Text = "0"
            TextBox104.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox16.Text = Str(CInt("&H" & A(Indice + 1)))
            TextBox104.Text = TextBox16.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox16.Text = Str(CInt("&H" & T1 + A(Indice + 1)))
            TextBox104.Text = TextBox16.Text
        End If
        '-------------------
        '*******************

        '***** PROMEDIO *****
        'Total de Partículas
        Indice = 16
        If Val(A(Indice)) = 0 Then
            TextBox19.Text = "0"
            TextBox105.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox19.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox105.Text = TextBox19.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox19.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox105.Text = TextBox19.Text
        End If
        '-------------------

        'Partículas PM10
        Indice = 18
        If Val(A(Indice)) = 0 Then
            TextBox20.Text = "0"
            TextBox106.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox20.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox106.Text = TextBox20.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox20.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox106.Text = TextBox20.Text
        End If
        '-------------------

        'Partículas PM2.5
        Indice = 20
        If Val(A(Indice)) = 0 Then
            TextBox21.Text = "0"
            TextBox107.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox21.Text = Str(CInt("&H" & A(Indice + 1)) / 100)
            TextBox107.Text = TextBox21.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox21.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 100)
            TextBox107.Text = TextBox21.Text
        End If
        '-------------------

        'Partículas PM1
        Indice = 22
        If Val(A(Indice)) = 0 Then
            TextBox22.Text = "0"
            TextBox108.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox22.Text = Str(CInt("&H" & A(Indice + 1)) / 100)
            TextBox108.Text = TextBox22.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox22.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 100)
            TextBox108.Text = TextBox22.Text
        End If
        '-------------------

        'Temperatura
        Indice = 24
        If Val(A(Indice)) = 0 Then
            TextBox23.Text = "0"
            TextBox109.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox23.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox109.Text = TextBox23.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox23.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox109.Text = TextBox23.Text
        End If
        '-------------------

        'Humedad
        Indice = 26
        If Val(A(Indice)) = 0 Then
            TextBox24.Text = "0"
            TextBox110.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox24.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox110.Text = TextBox24.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox24.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox110.Text = TextBox24.Text
        End If
        '-------------------

        'Velocidad del Viento
        Indice = 28
        If Val(A(Indice)) = 0 Then
            TextBox25.Text = "0"
            TextBox111.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox25.Text = Str(CInt("&H" & A(Indice + 1)) / 10)
            TextBox111.Text = TextBox25.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox25.Text = Str(CInt("&H" & T1 + A(Indice + 1)) / 10)
            TextBox111.Text = TextBox25.Text
        End If
        '-------------------

        'Dirección del Viento
        Indice = 30
        If Val(A(Indice)) = 0 Then
            TextBox26.Text = "0"
            TextBox112.Text = "0"
        End If
        If Val(A(Indice)) = 1 Then
            TextBox26.Text = Str(CInt("&H" & A(Indice + 1)))
            TextBox112.Text = TextBox26.Text
        End If
        If CInt("&H" & A(Indice)) > 1 Then
            T1 = Hex(CInt("&H" & A(Indice)) - 1)
            If Len(T1) = 1 Then
                T1 = "0" + T1
            End If
            TextBox26.Text = Str(CInt("&H" & T1 + A(Indice + 1)))
            TextBox112.Text = TextBox26.Text
        End If
        '-------------------

        '*******************
        'Unidades
        TextBox9.Text += " ug/m^3"
        TextBox10.Text += " ug/m^3"
        TextBox11.Text += " ug/m^3"
        TextBox12.Text += " ug/m^3"
        TextBox13.Text += " °C"
        TextBox14.Text += " % RH"
        TextBox15.Text += " Mts/Seg"
        TextBox16.Text += " Grados"

        TextBox19.Text += " ug/m^3"
        TextBox20.Text += " ug/m^3"
        TextBox21.Text += " ug/m^3"
        TextBox22.Text += " ug/m^3"
        TextBox23.Text += " °C"
        TextBox24.Text += " % RH"
        TextBox25.Text += " Mts/Seg"
        TextBox26.Text += " Grados"
        '-------------------

        TextBox9.Text = Mid(TextBox9.Text, 2, Len(TextBox9.Text))
        TextBox10.Text = Mid(TextBox10.Text, 2, Len(TextBox10.Text))
        TextBox11.Text = Mid(TextBox11.Text, 2, Len(TextBox11.Text))
        TextBox12.Text = Mid(TextBox12.Text, 2, Len(TextBox12.Text))
        TextBox13.Text = Mid(TextBox13.Text, 2, Len(TextBox13.Text))
        TextBox14.Text = Mid(TextBox14.Text, 2, Len(TextBox14.Text))
        TextBox15.Text = Mid(TextBox15.Text, 2, Len(TextBox15.Text))
        TextBox16.Text = Mid(TextBox16.Text, 2, Len(TextBox16.Text))
        TextBox19.Text = Mid(TextBox19.Text, 2, Len(TextBox19.Text))
        TextBox20.Text = Mid(TextBox20.Text, 2, Len(TextBox20.Text))
        TextBox21.Text = Mid(TextBox21.Text, 2, Len(TextBox21.Text))
        TextBox22.Text = Mid(TextBox22.Text, 2, Len(TextBox22.Text))
        TextBox23.Text = Mid(TextBox23.Text, 2, Len(TextBox23.Text))
        TextBox24.Text = Mid(TextBox24.Text, 2, Len(TextBox24.Text))
        TextBox25.Text = Mid(TextBox25.Text, 2, Len(TextBox25.Text))
        TextBox26.Text = Mid(TextBox26.Text, 2, Len(TextBox26.Text))

        TextBox97.Text = Mid(TextBox97.Text, 2, Len(TextBox97.Text))
        TextBox98.Text = Mid(TextBox98.Text, 2, Len(TextBox98.Text))
        TextBox99.Text = Mid(TextBox99.Text, 2, Len(TextBox99.Text))
        TextBox100.Text = Mid(TextBox100.Text, 2, Len(TextBox100.Text))
        TextBox101.Text = Mid(TextBox101.Text, 2, Len(TextBox101.Text))
        TextBox102.Text = Mid(TextBox102.Text, 2, Len(TextBox102.Text))
        TextBox103.Text = Mid(TextBox103.Text, 2, Len(TextBox103.Text))
        TextBox104.Text = Mid(TextBox104.Text, 2, Len(TextBox104.Text))
        TextBox105.Text = Mid(TextBox105.Text, 2, Len(TextBox105.Text))
        TextBox106.Text = Mid(TextBox106.Text, 2, Len(TextBox106.Text))
        TextBox107.Text = Mid(TextBox107.Text, 2, Len(TextBox107.Text))
        TextBox108.Text = Mid(TextBox108.Text, 2, Len(TextBox108.Text))
        TextBox109.Text = Mid(TextBox109.Text, 2, Len(TextBox109.Text))
        TextBox110.Text = Mid(TextBox110.Text, 2, Len(TextBox110.Text))
        TextBox111.Text = Mid(TextBox111.Text, 2, Len(TextBox111.Text))
        TextBox112.Text = Mid(TextBox112.Text, 2, Len(TextBox112.Text))

        TextBox29.Text = TextBox29.Text + 1

        'Chr(CInt("&H" & cad))
    End Sub

    Private Sub CodT11(cadena As String)
        'Respuesta de Configuración y Estado
        'Código !T1619101A028
        Dim B(31) As String
        Dim j As Integer
        Dim T1, Indice
        j = 0
        For i = 1 To Len(cadena) Step 2
            B(j) = Mid(cadena, i, 2)
            j += 1
        Next

        'Tiempo de Muestreo - Segundos o Minutos
        Indice = 2
        If B(Indice) = 58 Then
            'Segundos
            RadioButton5.Checked = True 'Segundos
            RadioButton1.Checked = False 'Minutos
            RadioButton2.Checked = False 'Horas
            'Label31.Text = "Tiempo de Muestreo (Seg.)"
            'TextBox4.Text = TextBox31.Text
        End If
        If B(Indice) = 50 Then
            'Minutos
            RadioButton1.Checked = True
            RadioButton2.Checked = False
            RadioButton5.Checked = False
            'Label31.Text = "Tiempo de Muestreo (Min.)"
            'TextBox4.Text = Mid(Str(Val(TextBox31.Text) * 60), 2, Len(Str(Val(TextBox31.Text) * 60)))
        End If
        '-------------------

        'Tiempo de Muestreo
        Indice = 11
        'TextBox31.Text = Str(CInt("&H" & B(Indice)))
        TextBox33.Text = Str(CInt("&H" & B(Indice)))

        If TextBox33.Text > 0 Then
            TextBox114.Text = TextBox33.Text 'Inicio sincronizado según tiempo de muestreo
        End If
        '-------------------

        'Medidas
        Indice = 1
        If B(Indice) = "00" Then
            CheckBox2.Checked = False
            CheckBox3.Checked = False
            CheckBox4.Checked = False
            CheckBox5.Checked = False
            CheckBox6.Checked = False
            CheckBox7.Checked = False
            CheckBox8.Checked = False
            CheckBox9.Checked = False
        End If
        Dim cadbaja = Mid(B(Indice), 2, Len(B(Indice))) 'Controla total, pm10, pm2.5, pm1 de 0 a F
        Dim cadbajabin = Hex2Bin(cadbaja)
        'Partículas Totales
        If Mid(cadbajabin, 4, 1) = "1" Then
            CheckBox2.Checked = True
        Else
            CheckBox2.Checked = False
        End If
        'Partículas PM10
        If Mid(cadbajabin, 3, 1) = "1" Then
            CheckBox3.Checked = True
        Else
            CheckBox3.Checked = False
        End If
        'Partículas PM2.5
        If Mid(cadbajabin, 2, 1) = "1" Then
            CheckBox4.Checked = True
        Else
            CheckBox4.Checked = False
        End If
        'Partículas PM1
        If Mid(cadbajabin, 1, 1) = "1" Then
            CheckBox5.Checked = True
        Else
            CheckBox5.Checked = False
        End If
        Dim cadalta = Mid(B(Indice), 1, Len(B(Indice))) 'Controla temp, hum, winspeed, windir de 0 a F
        Dim cadaltabin = Hex2Bin(cadalta)
        'Temperatura
        If Mid(cadaltabin, 4, 1) = "1" Then
            CheckBox6.Checked = True
        Else
            CheckBox6.Checked = False
        End If
        'Humedad
        If Mid(cadaltabin, 3, 1) = "1" Then
            CheckBox7.Checked = True
        Else
            CheckBox7.Checked = False
        End If
        'Velocidad del Viento
        If Mid(cadaltabin, 2, 1) = "1" Then
            CheckBox8.Checked = True
        Else
            CheckBox8.Checked = False
        End If
        'Dirección del Viento
        If Mid(cadaltabin, 1, 1) = "1" Then
            CheckBox9.Checked = True
        Else
            CheckBox9.Checked = False
        End If
        '-------------------

        'Configuración
        Indice = 0
        If B(Indice) = "00" Then
            CheckBox10.Checked = False
            CheckBox11.Checked = False
            CheckBox12.Checked = False
            CheckBox13.Checked = False
            CheckBox14.Checked = False
            CheckBox15.Checked = False
            CheckBox16.Checked = False
            CheckBox17.Checked = False
        End If
        Dim cadbaja2 = Mid(B(Indice), 2, Len(B(Indice))) 'Controla Microgramos del 1 al 4 de 0 a F
        Dim cadbajabin2 = Hex2Bin(cadbaja2)
        'Microgramos 1
        If Mid(cadbajabin2, 4, 1) = "1" Then
            CheckBox10.Checked = True
        Else
            CheckBox10.Checked = False
        End If
        'Microgramos 2
        If Mid(cadbajabin2, 3, 1) = "1" Then
            CheckBox11.Checked = True
        Else
            CheckBox11.Checked = False
        End If
        'Microgramos 3
        If Mid(cadbajabin2, 2, 1) = "1" Then
            CheckBox12.Checked = True
        Else
            CheckBox12.Checked = False
        End If
        'Microgramos 4
        If Mid(cadbajabin2, 1, 1) = "1" Then
            CheckBox13.Checked = True
        Else
            CheckBox13.Checked = False
        End If
        Dim cadalta2 = Mid(B(Indice), 1, Len(B(Indice))) 'Controla HabAlarm, HabCal, NuevaMuestra, AutoRestart de 0 a F
        Dim cadaltabin2 = Hex2Bin(cadalta2)
        'Habilitar Alarmas
        If Mid(cadaltabin2, 4, 1) = "1" Then
            CheckBox14.Checked = True
        Else
            CheckBox14.Checked = False
        End If
        'Habilitar Calentadores
        If Mid(cadaltabin2, 3, 1) = "1" Then
            CheckBox15.Checked = True
        Else
            CheckBox15.Checked = False
        End If
        'Nueva Muestra Diaria
        If Mid(cadaltabin2, 2, 1) = "1" Then
            CheckBox16.Checked = True
        Else
            CheckBox16.Checked = False
        End If
        'Auto Reinicio
        If Mid(cadaltabin2, 1, 1) = "1" Then
            CheckBox17.Checked = True
        Else
            CheckBox17.Checked = False
        End If
        '-------------------

    End Sub

    Private Sub CodT12(cadena As String)
        'Respuesta de Configuración y Estado
        'Código !T16191018827
    End Sub

    Private Sub CodT13(cadena As String)
        'Respuesta de Configuración y Estado
        'Código !T1619301C02C
        Dim B(31) As String
        Dim j As Integer
        j = 0
        For i = 1 To Len(cadena)
            B(j) = Mid(cadena, i, 1)
            j += 1
        Next

        'Factor de Calibración de Masa
        TextBox40.Text = B(16) + B(17) + "," + B(18) + B(19) ' Partículas Totales
        TextBox41.Text = B(20) + B(21) + "," + B(22) + B(23) ' Partículas PM10
        TextBox42.Text = B(24) + B(25) + "," + B(26) + B(27) ' Partículas PM2.5
        TextBox43.Text = B(28) + B(29) + "," + B(30) + B(31) ' Partículas PM1
        '-------------------
    End Sub

    Private Sub CodT15(cadena As String)
        'Respuesta de Fecha y Hora del Equipo
        'Código !T1619EXX
        'Código :T1386E00240228110940092A
        Dim B(15) As String
        Dim j As Integer
        j = 0
        For i = 1 To Len(cadena)
            B(j) = Mid(cadena, i, 1)
            j += 1
        Next

        'Fecha
        TextBox67.Text = B(6) + B(7) + "/" + B(4) + B(5) + "/" + B(2) + B(3)
        'Hora
        TextBox68.Text = B(10) + B(11) + ":" + B(12) + B(13) + ":" + B(14) + B(15)
    End Sub

    Public Function Hex2Bin(ByVal dwHex As String) As String
        dwHex = CStr(dwHex)
        Dim sTemp As String
        For I = 1 To Len(dwHex)
            sTemp = Mid(dwHex, I, 1)
            Select Case sTemp
                Case "0" : Hex2Bin = Hex2Bin & "0000"
                Case "1" : Hex2Bin = Hex2Bin & "0001"
                Case "2" : Hex2Bin = Hex2Bin & "0010"
                Case "3" : Hex2Bin = Hex2Bin & "0011"
                Case "4" : Hex2Bin = Hex2Bin & "0100"
                Case "5" : Hex2Bin = Hex2Bin & "0101"
                Case "6" : Hex2Bin = Hex2Bin & "0110"
                Case "7" : Hex2Bin = Hex2Bin & "0111"
                Case "8" : Hex2Bin = Hex2Bin & "1000"
                Case "9" : Hex2Bin = Hex2Bin & "1001"
                Case "A" : Hex2Bin = Hex2Bin & "1010"
                Case "B" : Hex2Bin = Hex2Bin & "1011"
                Case "C" : Hex2Bin = Hex2Bin & "1100"
                Case "D" : Hex2Bin = Hex2Bin & "1101"
                Case "E" : Hex2Bin = Hex2Bin & "1110"
                Case "F" : Hex2Bin = Hex2Bin & "1111"
            End Select
        Next I
    End Function

    Private Sub CodT14(cadena As String)
        'Respuesta de Estado Actual
        'Código !T1619F6B

        'Habilito el timer7 para que titilen los errores
        Timer7.Interval = 500
        Timer7.Enabled = True

        Dim B(17) As String
        Dim j As Integer
        j = 0
        For i = 1 To Len(cadena) Step 2
            B(j) = Mid(cadena, i, 2)
            j += 1
        Next

        TextBox51.Text = CInt("&H" + B(0) + B(1))
        TextBox50.Text = Str(CInt("&H" + B(2) + B(3))) + " Min. // " + Str(Math.Round(CInt("&H" + B(2) + B(3)) / 60, 2)) + " Horas // " + Str(Math.Round(CInt("&H" + B(2) + B(3)) / 60 / 24, 2)) + " Días"
        'B(0) + B(1) es RunNum
        'B(2) es W5 Filter Usage Time (16 bit)
        'B(3) es W4 Filter Usage Time (16 bit)
        'B(4) es W3 Last memory Address Used (16 bit)
        'B(5) es W2 Last memory Address Used (16 bit)
        'B(6) es W1 Batery Voltage (8 bit)
        'B(7) es W0 Case Temperature (8 bit)
        'B(8) es EB2 Errors Byts Flags (8 bit)
        'B(9) es EB1 Errors Byts Flags (8 bit)
        'B(10) es CB4 Control Byts (8 bit)
        'B(11) es CB3 Control Byts (8 bit)
        'B(12) es CB2 Control Byts (8 bit)
        'B(13) es CB1 Control Byts (8 bit)
        'B(14) es F4 Flags Byts (8 bit)
        'B(15) es F3 Flags Byts (8 bit)
        'B(16) es F2 Flags Byts (8 bit)
        'B(17) es F1 Flags Byts (8 bit)

        'EB1 Bits Descriptions
        'EB1.0 // 1=Flow Rate Error
        'EB1.1 // 1=Memory Full
        'EB1.2 // 1=Photometer Error
        'EB1.3 // 1=Low Battery
        'EB1.4 // 1=Over Temperature
        'EB1.5 // 1=Memory Error
        'EB1.6 // 1=Need Servicing
        'EB1.7 // 1=Sampling Paused (Low Battery, Too Hot, etc.)

        Dim EB1 = Hex2Bin(B(9))
        If Mid(EB1, 8, 1) = "1" Then
            Label47.ForeColor = Color.Red
            TextBox56.Text = "1"
        Else
            Label47.ForeColor = Color.White
            TextBox56.Text = "0"
        End If

        If Mid(EB1, 7, 1) = "1" Then
            Label48.ForeColor = Color.Red
            TextBox57.Text = "1"
        Else
            Label48.ForeColor = Color.White
            TextBox57.Text = "0"
        End If

        If Mid(EB1, 6, 1) = "1" Then
            Label49.ForeColor = Color.Red
            TextBox58.Text = "1"
        Else
            Label49.ForeColor = Color.White
            TextBox58.Text = "0"
        End If

        If Mid(EB1, 5, 1) = "1" Then
            Label50.ForeColor = Color.Red
            TextBox59.Text = "1"
        Else
            Label50.ForeColor = Color.White
            TextBox59.Text = "0"
        End If

        If Mid(EB1, 4, 1) = "1" Then
            Label51.ForeColor = Color.Red
            TextBox60.Text = "1"
        Else
            Label51.ForeColor = Color.White
            TextBox60.Text = "0"
        End If

        If Mid(EB1, 3, 1) = "1" Then
            Label52.ForeColor = Color.Red
            TextBox61.Text = "1"
        Else
            Label52.ForeColor = Color.White
            TextBox61.Text = "0"
        End If

        If Mid(EB1, 2, 1) = "1" Then
            Label53.ForeColor = Color.Red
            TextBox62.Text = "1"
        Else
            Label53.ForeColor = Color.White
            TextBox62.Text = "0"
        End If

        If Mid(EB1, 1, 1) = "1" Then
            Label54.ForeColor = Color.Red
            TextBox63.Text = "1"
        Else
            Label54.ForeColor = Color.White
            TextBox63.Text = "0"
        End If

        'Deshabilito el timer7 que hace titilar los labels si no hay errores
        If TextBox56.Text = "0" And TextBox57.Text = "0" And TextBox58.Text = "0" And TextBox59.Text = "0" Then
            If TextBox60.Text = "0" And TextBox61.Text = "0" And TextBox62.Text = "0" And TextBox63.Text = "0" Then
                Timer7.Enabled = False
            End If
        End If

        'Temperatura de Caja
        Dim TempCaja = CInt("&H" & B(7))
        Dim DifTemp
        'Para 9E Hex = 158 Dec corresponde 30°C
        DifTemp = TempCaja - 158
        TextBox53.Text = Str(30 + DifTemp) + "°C"

        'Voltaje de Alimentación
        Dim VoltAlim = CInt("&H" & B(6))
        Dim DifVolts
        'Para 78 Hex = 120 Dec corresponde 7.06V
        DifVolts = (VoltAlim - 120) * 0.05
        TextBox52.Text = Str(7.06 + DifVolts) + " V"


    End Sub

    Private Sub Limpiar()
        TextBox9.Text = "" 'Partículas Totales Último
        TextBox10.Text = "" 'Partículas PM10 Último
        TextBox11.Text = "" 'Partículas PM2.5 Último
        TextBox12.Text = "" 'Partículas PM1 Último
        TextBox13.Text = "" 'Temperatura Último
        TextBox14.Text = "" 'Humedad Último
        TextBox15.Text = "" 'Velocidad del Viento Último
        TextBox16.Text = "" 'Dirección del Viento Último

        TextBox19.Text = "" 'Partículas Totales Promedio
        TextBox20.Text = "" 'Partículas PM10 Promedio
        TextBox21.Text = "" 'Partículas PM2.5 Promedio
        TextBox22.Text = "" 'Partículas PM1 Promedio
        TextBox23.Text = "" 'Temperatura Promedio
        TextBox24.Text = "" 'Humedad Promedio
        TextBox25.Text = "" 'Velocidad del Viento Promedio
        TextBox26.Text = "" 'Dirección del Viento Promedio

        TextBox27.Text = "" 'Tiempo de Inicio
        TextBox18.Text = "" 'Banco de Memoria
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        TextBox28.Text = "1"
        Label24.Text = "EN ESPERA DE EJECUCIÓN (EN LÍNEA)"
        Label24.ForeColor = Color.Orange
        Label24.Visible = True
        Button2.Enabled = False
        Button3.Enabled = False
        Button5.Enabled = False
        Button17.Enabled = False
        Button7.Enabled = False
        Button4.Enabled = True
        Button18.Enabled = True

        'Redondea la hora actual al intervalo de N minutos más cercano
        Dim horaActual As DateTime = DateTime.Now
        Dim horaRedondeada As DateTime = RedondearHora(horaActual, TimeSpan.FromMinutes(Val(TextBox114.Text)))
        TextBox116.Text = horaRedondeada.ToString()
    End Sub

    Function RedondearHora(ByVal hora As DateTime, ByVal intervalo As TimeSpan) As DateTime
        ' Si los segundos son mayores a cero, sumamos 1 minuto para redondear hacia arriba
        If hora.Second > 0 Then
            hora = hora.AddMinutes(1)
        End If

        ' Calculamos los minutos restantes en la hora actual
        Dim minutosRestantes As Integer = hora.Minute Mod intervalo.Minutes

        ' Calculamos los minutos a agregar para redondear hacia arriba
        Dim minutosAagregar As Integer = If(minutosRestantes > 0, intervalo.Minutes - minutosRestantes, 0)

        ' Construimos una nueva hora con los minutos redondeados y mantenemos los segundos intactos
        Dim horaRedondeada As DateTime = hora.AddMinutes(minutosAagregar).AddSeconds(-hora.Second)

        Return horaRedondeada
    End Function

    Private Sub TextBox8_TextChanged(sender As Object, e As EventArgs) Handles TextBox8.TextChanged
        Try
            If TimeValue(TextBox113.Text) = TimeValue(TextBox8.Text) Then
                If TextBox28.Text = "1" Then
                    TextBox39.Text = "1" 'Envío Iniciar Online
                    Timer4.Interval = Val(TextBox77.Text)
                    Timer4.Enabled = True
                    TextBox28.Text = "3"
                End If
                If TextBox28.Text = "2" Then
                    TextBox39.Text = "2" 'Envío Iniciar Offline
                    Timer4.Interval = Val(TextBox77.Text)
                    Timer4.Enabled = True
                    TextBox28.Text = "3"
                End If
            End If

            If TextBox28.Text <> "3" And TextBox28.Text <> "2" And TextBox28.Text <> "1" Then
                'Obtiene la hora actual
                Dim horaActual As DateTime = DateTime.Now

                'Redondea la hora actual al intervalo de 15 minutos más cercano
                Dim horaRedondeada As DateTime = RedondearHora(horaActual, TimeSpan.FromMinutes(Val(TextBox114.Text)))

                TextBox113.Text = horaRedondeada.ToString("hh:mm:ss")
            End If
        Catch
        End Try
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        TextBox28.Text = "2"
        Label24.Text = "EN ESPERA DE EJECUCIÓN (FUERA DE LÍNEA)"
        Label24.ForeColor = Color.Orange
        Label24.Visible = True
        Button2.Enabled = False
        Button3.Enabled = False
        Button5.Enabled = False
        Button17.Enabled = False
        Button7.Enabled = False
        Button4.Enabled = True
        Button18.Enabled = True
    End Sub

    Private Sub TextBox29_TextChanged(sender As Object, e As EventArgs) Handles TextBox29.TextChanged
        '  If Val(TextBox29.Text) > 0 Then
        '  TextBox39.Text = "4" 'Envío Pausar
        '  Timer4.Interval = Val(TextBox77.Text)
        '  Timer4.Enabled = True
        '  End If
    End Sub

    Private Sub Timer4_Tick(sender As Object, e As EventArgs) Handles Timer4.Tick
        'Timer de envío de datos de configuración
        TextBox32.Text = TextBox32.Text + 1
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If Label24.Text = "DETENIDO" Then
            Label24.Visible = False
            Label24.Text = "ACCEDIENDO A CONFIGURACIÓN"
            Label24.ForeColor = Color.Orange
            Label24.Visible = True

            TextBox2.Text = ""

            Limpiar()
            TextBox55.Text = "1"
            Button1.Enabled = False
            Button2.Enabled = False
            Button3.Enabled = False
            Button4.Enabled = False
            Button18.Enabled = False
            Button5.Enabled = False
            Button17.Enabled = False
            Button7.Enabled = False
            Button8.Enabled = False
            Button14.Enabled = False
            Button15.Enabled = False

            TextBox28.Text = "" 'Anula inicio automático

            TextBox34.Text = "1" 'Abre el panel de configuración cuando termina de recuperar los datos
            GroupBox3.Visible = True
            TextBox39.Text = "0"
            Timer4.Interval = Val(TextBox77.Text)
            Timer4.Enabled = True
        Else
            Timer2.Enabled = False
            Timer4.Enabled = False
            Timer5.Enabled = False
            TextBox36.Text = "0"
            TextBox76.Text = "0"
            TextBox38.Text = "0"
            Panel6.Visible = False
            Panel5.Visible = False
            TextBox28.Text = "" 'Anula inicio automático
            TextBox39.Text = ""
            TextBox32.Text = "0"
            TextBox30.Text = "0"
            TextBox2.Text = ""

            Label24.Visible = False
            Label24.Text = "ACCEDIENDO A CONFIGURACIÓN"
            Label24.ForeColor = Color.Orange
            Label24.Visible = True
            Limpiar()
            TextBox55.Text = "1"
            Button1.Enabled = False
            Button2.Enabled = False
            Button3.Enabled = False
            Button4.Enabled = False
            Button18.Enabled = False
            Button5.Enabled = False
            Button17.Enabled = False
            Button7.Enabled = False
            Button8.Enabled = False
            Button14.Enabled = False
            Button15.Enabled = False

            TextBox28.Text = "" 'Anula inicio automático

            TextBox34.Text = "1" 'Abre el panel de configuración cuando termina de recuperar los datos
            GroupBox3.Visible = True
            TextBox39.Text = "0"
            Timer4.Interval = Val(TextBox77.Text)
            Timer4.Enabled = True
        End If

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim SumaC As String
        Dim ab = 0

        If Checkbox1.Checked = True Then
            TextBox33.Text = "1"
            RadioButton1.Checked = True
            RadioButton2.Checked = False
            RadioButton5.Checked = False
            If Val(TextBox35.Text) < 1 Then
                TextBox35.Text = "1"
                MsgBox("El Período de almacenamiento de datos debe ser igual o superior a 1 minuto.")
                ab = 1
            End If
        End If

        If Val(TextBox33.Text) < 1 Then
            TextBox33.Text = "1"
            MsgBox("El Tiempo de Muestreo de datos debe ser igual o superior a 1 minuto.")
            ab = 1
        End If

        If ab = 0 Then
            TextBox40.Text = NormNumerica(TextBox40.Text)
            TextBox41.Text = NormNumerica(TextBox41.Text)
            TextBox42.Text = NormNumerica(TextBox42.Text)
            TextBox43.Text = NormNumerica(TextBox43.Text)

            Dim cad
            Dim FechaAct As Date
            FechaAct = DateTime.Now.ToLongDateString()
            TextBox5.Text = DateTime.Now.ToString("hh:mm:ss")
            Dim Fecha = Format(FechaAct, "dd/MM/yyyy")
            cad = "!" + TextBox17.Text + "D" + "00" + Mid(Fecha, 9, 2) + Mid(Fecha, 4, 2) + Mid(Fecha, 1, 2) + "00" + Mid(TextBox5.Text, 1, 2) + Mid(TextBox5.Text, 4, 2) + Mid(TextBox5.Text, 7, 2)
            Dim Suma = CheckSum(Mid(cad, 2, Len(cad)))
            TextBox44.Text = cad + Suma
            'SumaC = CheckSum(TextBox17.Text + "D0023060100131448")
            'TextBox44.Text = "!" + TextBox17.Text + "D0023060100131448" + SumaC

            'TextBox45.Text = "!" + TextBox17.Text + "201B0TNT1619          Remote Control BE"
            SumaC = CheckSum(TextBox17.Text + "201B0TN" + TextBox17.Text + "          Remote Control ")
            TextBox45.Text = "!" + TextBox17.Text + "201B0TN" + TextBox17.Text + "          Remote Control " + SumaC

            'Factor de Calibración de Masa
            Dim C1 = Mid(TextBox40.Text, 1, 2) + Mid(TextBox40.Text, 4, 2)
            Dim C2 = Mid(TextBox41.Text, 1, 2) + Mid(TextBox41.Text, 4, 2)
            Dim C3 = Mid(TextBox42.Text, 1, 2) + Mid(TextBox42.Text, 4, 2)
            Dim C4 = Mid(TextBox43.Text, 1, 2) + Mid(TextBox43.Text, 4, 2)
            SumaC = CheckSum(TextBox17.Text + "201C00100010001000100" + C1 + C2 + C3 + C4)
            TextBox46.Text = "!" + TextBox17.Text + "201C00100010001000100" + C1 + C2 + C3 + C4 + SumaC
            '----------------

            'Medidas y Configuración
            Dim Valor1D As Integer
            Dim Valor2D As Integer
            Dim Valor1H As String
            Dim Valor2H As String
            Dim Valor3D As Integer
            Dim Valor4D As Integer
            Dim Valor3H As String
            Dim Valor4H As String

            Valor1D = 0
            Valor1H = ""
            Valor2D = 0
            Valor2H = ""
            Valor3D = 0
            Valor3H = ""
            Valor4D = 0
            Valor4H = ""

            'Medidas
            If CheckBox2.Checked = True Then
                Valor1D += 1
            End If
            If CheckBox3.Checked = True Then
                Valor1D += 2
            End If
            If CheckBox4.Checked = True Then
                Valor1D += 4
            End If
            If CheckBox5.Checked = True Then
                Valor1D += 8
            End If
            If CheckBox6.Checked = True Then
                Valor2D += 1
            End If
            If CheckBox7.Checked = True Then
                Valor2D += 2
            End If
            If CheckBox8.Checked = True Then
                Valor2D += 4
            End If
            If CheckBox9.Checked = True Then
                Valor2D += 8
            End If

            '---------
            'Configuración
            If CheckBox10.Checked = True Then
                Valor3D += 1
            End If
            If CheckBox11.Checked = True Then
                Valor3D += 2
            End If
            If CheckBox12.Checked = True Then
                Valor3D += 4
            End If
            If CheckBox13.Checked = True Then
                Valor3D += 8
            End If

            If CheckBox14.Checked = True Then
                Valor4D += 1
            End If
            If CheckBox15.Checked = True Then
                Valor4D += 2
            End If
            If CheckBox16.Checked = True Then
                Valor4D += 4
            End If
            If CheckBox17.Checked = True Then
                Valor4D += 8
            End If
            '---------

            Valor1H = Hex(Valor1D)
            Valor2H = Hex(Valor2D)
            Valor3H = Hex(Valor3D)
            Valor4H = Hex(Valor4D)

            If Valor1D = 0 Then
                Valor1H = "0"
            End If
            If Valor2D = 0 Then
                Valor2H = "0"
            End If
            If Valor3D = 0 Then
                Valor3H = "0"
            End If
            If Valor4D = 0 Then
                Valor4H = "0"
            End If

            SumaC = CheckSum(TextBox17.Text + "801A0" + Valor4H + Valor3H + Valor2H + Valor1H)
            TextBox47.Text = "!" + TextBox17.Text + "801A0" + Valor4H + Valor3H + Valor2H + Valor1H + SumaC
            '----------------

            'Tiempo de Muestreo
            Dim ValorTiempo
            'Segundo, Minutos u Horas

            If RadioButton5.Checked = True And RadioButton1.Checked = False And RadioButton2.Checked = False Then
                'Segundos 80F
                SumaC = CheckSum(TextBox17.Text + "801A1580F")
                TextBox48.Text = "!" + TextBox17.Text + "801A1580F" + SumaC
                ValorTiempo = Val(TextBox33.Text)
            End If

            If RadioButton1.Checked = True And RadioButton2.Checked = False And RadioButton5.Checked = False Then
                'Minutos 00F
                SumaC = CheckSum(TextBox17.Text + "801A1500F")
                TextBox48.Text = "!" + TextBox17.Text + "801A1500F" + SumaC
                ValorTiempo = Val(TextBox33.Text)
            End If

            If RadioButton2.Checked = True And RadioButton1.Checked = False And RadioButton5.Checked = False Then
                'Minutos (como Horas) 00F
                SumaC = CheckSum(TextBox17.Text + "801A1500F")
                TextBox48.Text = "!" + TextBox17.Text + "801A1500F" + SumaC
                ValorTiempo = Val(TextBox33.Text) * 60
            End If
            '----------------

            If TextBox33.Text > 0 Then
                TextBox114.Text = TextBox33.Text 'Inicio sincronizado según tiempo de muestreo
            End If

            'Valor de Tiempo
            If ValorTiempo <= 15 Then
                    SumaC = CheckSum(TextBox17.Text + "801A5010" + Hex(ValorTiempo))
                    TextBox49.Text = "!" + TextBox17.Text + "801A5010" + Hex(ValorTiempo) + SumaC
                End If
                If ValorTiempo > 15 Then
                    SumaC = CheckSum(TextBox17.Text + "801A501" + Hex(ValorTiempo))
                    TextBox49.Text = "!" + TextBox17.Text + "801A501" + Hex(ValorTiempo) + SumaC
                End If
                '----------------

                Panel1.Visible = False

                Label24.Visible = False
                Label24.Text = "DETENIDO"
                Label24.ForeColor = Color.Red
                Label24.Visible = True

                TextBox36.Text = "0"
                TextBox76.Text = "0"
                TextBox38.Text = "0"
                TextBox39.Text = "6" 'Envío Configuración
                Timer4.Interval = Val(TextBox77.Text)
                Timer4.Enabled = True
            End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If Checkbox1.Checked = True Then
            RadioButton1.Checked = True
            RadioButton2.Checked = False
            RadioButton5.Checked = False
            TextBox33.Text = "1"
            If Val(TextBox35.Text) < 30 Then
                TextBox35.Text = "30"
            End If
        End If

        TextBox40.Text = NormNumerica(TextBox40.Text)
        TextBox41.Text = NormNumerica(TextBox41.Text)
        TextBox42.Text = NormNumerica(TextBox42.Text)
        TextBox43.Text = NormNumerica(TextBox43.Text)

        Panel1.Visible = False
        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = True
        Button4.Enabled = True
        Button18.Enabled = True
        Button5.Enabled = True
        Button17.Enabled = True
        Button7.Enabled = True
        Button8.Enabled = True
        Button14.Enabled = True
        Button15.Enabled = True

        Label24.Visible = False
        Label24.Text = "DETENIDO"
        Label24.ForeColor = Color.Red
        Label24.Visible = True
        TextBox55.Text = "0"
    End Sub

    Private Sub TextBox32_TextChanged(sender As Object, e As EventArgs) Handles TextBox32.TextChanged
        'Ojo si uso el timer4 para automatizar código se debe usar TextBox32.Text = "0"

        Dim SumaC As String
        If TextBox39.Text = "0" Then
            If Val(TextBox32.Text) > 0 Then
                'A este text lo actualiza el timer4 que se activa al conectar al equipo
                If Val(TextBox32.Text) <= 33 Then
                    'Lee la configuración
                    Dim VectorCodigos(34) As String
                    SumaC = CheckSum(TextBox17.Text + "6")
                    VectorCodigos(0) = "!" + TextBox17.Text + "6" + SumaC
                    VectorCodigos(1) = "!" + TextBox17.Text + "6" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "F")
                    VectorCodigos(2) = "!" + TextBox17.Text + "F" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0000")
                    VectorCodigos(3) = "!" + TextBox17.Text + "a0000" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0040")
                    VectorCodigos(4) = "!" + TextBox17.Text + "a0040" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0080")
                    VectorCodigos(5) = "!" + TextBox17.Text + "a0080" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a00C0")
                    VectorCodigos(6) = "!" + TextBox17.Text + "a00C0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0100")
                    VectorCodigos(7) = "!" + TextBox17.Text + "a0100" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0140")
                    VectorCodigos(8) = "!" + TextBox17.Text + "a0140" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0180")
                    VectorCodigos(9) = "!" + TextBox17.Text + "a0180" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a01C0")
                    VectorCodigos(10) = "!" + TextBox17.Text + "a01C0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0200")
                    VectorCodigos(11) = "!" + TextBox17.Text + "a0200" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0240")
                    VectorCodigos(12) = "!" + TextBox17.Text + "a0240" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0280")
                    VectorCodigos(13) = "!" + TextBox17.Text + "a0280" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a02C0")
                    VectorCodigos(14) = "!" + TextBox17.Text + "a02C0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0300")
                    VectorCodigos(15) = "!" + TextBox17.Text + "a0300" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0340")
                    VectorCodigos(16) = "!" + TextBox17.Text + "a0340" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0380")
                    VectorCodigos(17) = "!" + TextBox17.Text + "a0380" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a03C0")
                    VectorCodigos(18) = "!" + TextBox17.Text + "a03C0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0400")
                    VectorCodigos(19) = "!" + TextBox17.Text + "a0400" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0440")
                    VectorCodigos(20) = "!" + TextBox17.Text + "a0440" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0480")
                    VectorCodigos(21) = "!" + TextBox17.Text + "a0480" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a04C0")
                    VectorCodigos(22) = "!" + TextBox17.Text + "a04C0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "a0500")
                    VectorCodigos(23) = "!" + TextBox17.Text + "a0500" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "F")
                    VectorCodigos(24) = "!" + TextBox17.Text + "F" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "301B0")
                    VectorCodigos(25) = "!" + TextBox17.Text + "301B0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "301C0")
                    VectorCodigos(26) = "!" + TextBox17.Text + "301C0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "101A0")
                    VectorCodigos(27) = "!" + TextBox17.Text + "101A0" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "10188")
                    VectorCodigos(28) = "!" + TextBox17.Text + "10188" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "E")
                    VectorCodigos(29) = "!" + TextBox17.Text + "E" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "F")
                    VectorCodigos(30) = "!" + TextBox17.Text + "F" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "6")
                    VectorCodigos(31) = "!" + TextBox17.Text + "6" + SumaC
                    VectorCodigos(32) = "!" + TextBox17.Text + "6" + SumaC
                    SumaC = CheckSum(TextBox17.Text + "F")
                    VectorCodigos(33) = "!" + TextBox17.Text + "F" + SumaC

                    If TextBox32.Text = "28" Then
                        TextBox30.Text = "1" 'Cambia la decodificación de la respuesta de código tipo 1
                        'Envía el código VectorCodigos(27) = "!" + TextBox17.Text + "101A028"
                    End If

                    If TextBox32.Text = "29" Then
                        TextBox30.Text = "2" 'Cambia la decodificación de la respuesta de código tipo 1
                        'Envía el código VectorCodigos(28) = "!" + TextBox17.Text + "1018827"
                    End If

                    If TextBox32.Text = "27" Then
                        TextBox30.Text = "3" 'Cambia la decodificación de la respuesta de código tipo 1
                        'Envía el código VectorCodigos(28) = "!" + TextBox17.Text + "301C02C"
                    End If

                    RichTextBox1.Text = RichTextBox1.Text + VectorCodigos(Val(TextBox32.Text) - 1) + vbCrLf
                    Enviar(VectorCodigos(Val(TextBox32.Text) - 1))
                End If

                If Val(TextBox32.Text) = 34 Then
                    RichTextBox1.Text = ""
                    Timer4.Enabled = False
                    TextBox30.Text = "0" 'Cambia la decodificación de la respuesta de código tipo 1 a recepción de datos de partículas
                    GroupBox3.Visible = False
                    Label24.Visible = False
                    Label24.Text = "DETENIDO"
                    Label24.ForeColor = Color.Red
                    Label24.Visible = True
                    Button1.Enabled = True
                    Button2.Enabled = True
                    Button3.Enabled = True
                    Button4.Enabled = False
                    Button18.Enabled = False
                    Button5.Enabled = True
                    Button17.Enabled = True
                    Button7.Enabled = True
                    Button8.Enabled = True
                    Button14.Enabled = True
                    Button15.Enabled = True
                    If TextBox34.Text = "1" Then
                        Panel1.Visible = True
                        Button1.Enabled = False
                        Button2.Enabled = False
                        Button3.Enabled = False
                        Button4.Enabled = False
                        Button18.Enabled = False
                        Button5.Enabled = False
                        Button17.Enabled = False
                        Button7.Enabled = False
                        Button8.Enabled = False
                        Button14.Enabled = False
                        Button15.Enabled = False
                    End If
                    TextBox39.Text = ""
                    TextBox32.Text = "0"
                    TextBox30.Text = "0"
                    SumaC = CheckSum(TextBox17.Text + "F")
                    TextBox2.Text = "!" + TextBox17.Text + "F" + SumaC
                End If
            End If
        End If

        If TextBox39.Text = "1" And Val(TextBox32.Text) > 0 Then
            'Iniciar Online
            Dim Codigo0001(4) As String
            SumaC = CheckSum(TextBox17.Text + "6")
            Codigo0001(0) = "!" + TextBox17.Text + "6" + SumaC
            SumaC = CheckSum(TextBox17.Text + "4")
            Codigo0001(1) = "!" + TextBox17.Text + "4" + SumaC
            Codigo0001(2) = "!" + TextBox17.Text + "4" + SumaC
            SumaC = CheckSum(TextBox17.Text + "00178")
            Codigo0001(3) = "!" + TextBox17.Text + "00178" + SumaC

            If Val(TextBox32.Text) = 1 Then
                If Checkbox1.Checked = False Then
                    Limpiar()
                End If
                TextBox27.Text = DateTime.Today.ToString("dd/MM/yyyy") + " - " + DateTime.Now.ToString("hh:mm:ss")
                Progreso()
                Label24.Visible = False
                Label24.Text = "EJECUTANDO (EN LÍNEA)"
                Label24.ForeColor = Color.Lime
                Label24.Visible = True
                Button2.Enabled = False
                Button3.Enabled = False
                Button5.Enabled = False
                Button17.Enabled = False
                Button7.Enabled = False
                Button4.Enabled = True
                Button18.Enabled = True
            End If

            RichTextBox1.Text = RichTextBox1.Text + Codigo0001(Val(TextBox32.Text) - 1) + vbCrLf
            Enviar(Codigo0001(Val(TextBox32.Text) - 1))

            'No está activada la protección de hard
            If Val(TextBox32.Text) = 4 Then
                If Checkbox1.Checked = False Then
                    TextBox2.Text = Codigo0001(3)
                    If RadioButton5.Checked = True And RadioButton1.Checked = False And RadioButton2.Checked = False Then
                        TextBox69.Text = Val(TextBox33.Text)
                    End If
                    If RadioButton1.Checked = True And RadioButton2.Checked = False And RadioButton5.Checked = False Then
                        TextBox69.Text = Val(TextBox33.Text) * 60
                    End If
                    If RadioButton2.Checked = True And RadioButton1.Checked = False And RadioButton5.Checked = False Then
                        TextBox69.Text = Val(TextBox33.Text) * 60 * 60
                    End If
                End If
                '--------------------------------------------------

                'Está activada la protección de hard
                If Checkbox1.Checked = True Then
                    TextBox2.Text = Codigo0001(3)
                    TextBox69.Text = 60
                End If
                '--------------------------------------------------

                Timer5.Interval = 1000
                Timer5.Enabled = True
                Timer4.Enabled = False
                TextBox32.Text = "0"
            End If
        End If

        If TextBox39.Text = "2" And Val(TextBox32.Text) > 0 Then
            'Iniciar Offline
            Dim Codigo0002(4) As String
            SumaC = CheckSum(TextBox17.Text + "6")
            Codigo0002(0) = "!" + TextBox17.Text + "6" + SumaC
            SumaC = CheckSum(TextBox17.Text + "4")
            Codigo0002(1) = "!" + TextBox17.Text + "4" + SumaC
            SumaC = CheckSum(TextBox17.Text + "F")
            Codigo0002(2) = "!" + TextBox17.Text + "F" + SumaC
            Codigo0002(3) = "!" + TextBox17.Text + "F" + SumaC
            If Val(TextBox32.Text) = 1 Then
                Limpiar()
                Label24.Visible = False
                Label24.Text = "EJECUTANDO (FUERA DE LÍNEA)"
                Label24.ForeColor = Color.Lime
                Label24.Visible = True
                Button2.Enabled = False
                Button3.Enabled = False
                Button5.Enabled = False
                Button17.Enabled = False
                Button7.Enabled = False
                Button4.Enabled = True
                Button18.Enabled = True
            End If
            RichTextBox1.Text = RichTextBox1.Text + Codigo0002(Val(TextBox32.Text) - 1) + vbCrLf
            Enviar(Codigo0002(Val(TextBox32.Text) - 1))
            If Val(TextBox32.Text) = 4 Then
                TextBox2.Text = Codigo0002(3)
                Timer4.Enabled = False
                TextBox39.Text = ""
                TextBox32.Text = "0"
                TextBox2.Text = ""
            End If
        End If

        If TextBox39.Text = "3" And Val(TextBox32.Text) > 0 Then
            'Detener
            Dim Codigo0003(3) As String
            SumaC = CheckSum(TextBox17.Text + "6")
            Codigo0003(0) = "!" + TextBox17.Text + "6" + SumaC
            Codigo0003(1) = "!" + TextBox17.Text + "6" + SumaC
            SumaC = CheckSum(TextBox17.Text + "F")
            Codigo0003(2) = "!" + TextBox17.Text + "F" + SumaC
            If Val(TextBox32.Text) = 1 Then
                Label24.Visible = False
                Label24.Text = "DETENIDO"
                Label24.ForeColor = Color.Red
                Label24.Visible = True
                Limpiar()
                Button2.Enabled = True
                Button3.Enabled = True
                Button5.Enabled = True
                Button17.Enabled = True
                Button7.Enabled = True
                Button4.Enabled = False
                Button18.Enabled = False
                TextBox28.Text = "" 'Anula inicio automático
            End If
            RichTextBox1.Text = RichTextBox1.Text + Codigo0003(Val(TextBox32.Text) - 1) + vbCrLf
            Enviar(Codigo0003(Val(TextBox32.Text) - 1))
            If Val(TextBox32.Text) = 3 Then
                TextBox2.Text = Codigo0003(2)
                Timer4.Enabled = False
                TextBox39.Text = ""
                TextBox32.Text = "0"
            End If
            TextBox30.Text = "0"
        End If

        If TextBox39.Text = "4" And Val(TextBox32.Text) > 0 Then
            'Pausar
            Dim Codigo0004(3) As String
            SumaC = CheckSum(TextBox17.Text + "6")
            Codigo0004(0) = "!" + TextBox17.Text + "6" + SumaC
            Codigo0004(1) = "!" + TextBox17.Text + "6" + SumaC
            SumaC = CheckSum(TextBox17.Text + "F")
            Codigo0004(2) = "!" + TextBox17.Text + "F" + SumaC
            If Val(TextBox32.Text) = 1 Then
                Label24.Visible = False
                Label24.Text = "PAUSADO - EN ESPERA (SISTEMA EN LÍNEA)"
                Label24.ForeColor = Color.Orange
                Label24.Visible = True
                'Limpiar()
                Button2.Enabled = False
                Button3.Enabled = False
                Button5.Enabled = False
                Button17.Enabled = False
                Button7.Enabled = False
                Button4.Enabled = True
                Button18.Enabled = True
            End If
            RichTextBox1.Text = RichTextBox1.Text + Codigo0004(Val(TextBox32.Text) - 1) + vbCrLf
            Enviar(Codigo0004(Val(TextBox32.Text) - 1))
            If Val(TextBox32.Text) = 3 Then
                TextBox2.Text = Codigo0004(2)
                Timer4.Enabled = False
                TextBox39.Text = ""
                TextBox32.Text = "0"
            End If
        End If

        If TextBox39.Text = "6" And Val(TextBox32.Text) > 0 Then
            'Envío Configuración
            Dim Codigo0006(10) As String
            SumaC = CheckSum(TextBox17.Text + "F")
            Codigo0006(0) = "!" + TextBox17.Text + "F" + SumaC
            SumaC = CheckSum(TextBox17.Text + "6")
            Codigo0006(1) = "!" + TextBox17.Text + "6" + SumaC
            Codigo0006(2) = TextBox44.Text
            Codigo0006(3) = TextBox45.Text
            Codigo0006(4) = TextBox46.Text
            Codigo0006(5) = TextBox47.Text
            Codigo0006(6) = TextBox48.Text
            Codigo0006(7) = TextBox49.Text
            SumaC = CheckSum(TextBox17.Text + "B")
            Codigo0006(8) = "!" + TextBox17.Text + "B" + SumaC
            SumaC = CheckSum(TextBox17.Text + "F")
            Codigo0006(9) = "!" + TextBox17.Text + "F" + SumaC
            If Val(TextBox32.Text) = 1 Then
                Label24.Visible = False
                Label24.Text = "CARGANDO CONFIGURACIÓN"
                Label24.ForeColor = Color.Orange
                Label24.Visible = True
            End If
            RichTextBox1.Text = RichTextBox1.Text + Codigo0006(Val(TextBox32.Text) - 1) + vbCrLf
            Enviar(Codigo0006(Val(TextBox32.Text) - 1))

            If Val(TextBox32.Text) = 10 Then
                Label24.Visible = False
                Label24.Text = "DETENIDO"
                Label24.ForeColor = Color.Red
                Label24.Visible = True
                Limpiar()
                Button1.Enabled = True
                Button2.Enabled = True
                Button3.Enabled = True
                Button4.Enabled = False
                Button18.Enabled = False
                Button5.Enabled = True
                Button17.Enabled = True
                Button7.Enabled = True
                Button8.Enabled = True
                Button14.Enabled = True
                Button15.Enabled = True
                TextBox28.Text = "" 'Anula inicio automático
                TextBox2.Text = Codigo0006(9)
                Timer4.Enabled = False
                TextBox39.Text = ""
                TextBox32.Text = "0"
                TextBox30.Text = "0"
                SumaC = CheckSum(TextBox17.Text + "F")
                TextBox2.Text = "!" + TextBox17.Text + "F" + SumaC
            End If
            TextBox55.Text = "0"
        End If

        If TextBox39.Text = "7" And Val(TextBox32.Text) > 0 Then
            'Iniciar Online (Código Continuo - Reenvío)
            Dim Codigo0007(4) As String
            SumaC = CheckSum(TextBox17.Text + "6")
            Codigo0007(0) = "!" + TextBox17.Text + "6" + SumaC
            SumaC = CheckSum(TextBox17.Text + "4")
            Codigo0007(1) = "!" + TextBox17.Text + "4" + SumaC
            Codigo0007(2) = "!" + TextBox17.Text + "4" + SumaC
            SumaC = CheckSum(TextBox17.Text + "00178")
            Codigo0007(3) = "!" + TextBox17.Text + "00178" + SumaC
            TextBox27.Text = DateTime.Today.ToString("dd/MM/yyyy") + " - " + DateTime.Now.ToString("hh:mm:ss")
            Progreso()
            If TextBox32.Text = "4" Then
                RichTextBox1.Text = RichTextBox1.Text + Codigo0007(Val(TextBox32.Text) - 1) + vbCrLf
                Enviar(Codigo0007(Val(TextBox32.Text) - 1))
                TextBox39.Text = ""
                TextBox32.Text = "0"
                Timer4.Enabled = False
            End If
        End If

        If TextBox39.Text = "8" And Val(TextBox32.Text) > 0 Then
            'Iniciar Online
            Dim Codigo0008(3) As String
            SumaC = CheckSum(TextBox17.Text + "6")
            Codigo0008(0) = "!" + TextBox17.Text + "6" + SumaC
            Codigo0008(1) = "!" + TextBox17.Text + "6" + SumaC
            SumaC = CheckSum(TextBox17.Text + "F")
            Codigo0008(2) = "!" + TextBox17.Text + "F" + SumaC
            If Val(TextBox32.Text) = 1 Then
                Limpiar()
                TextBox27.Text = DateTime.Today.ToString("dd/MM/yyyy") + " - " + DateTime.Now.ToString("hh:mm:ss")
                Progreso()
                Label24.Visible = False
                Label24.Text = "PAUSADO - EN ESPERA (SISTEMA EN LÍNEA)"
                Label24.ForeColor = Color.Orange
                Label24.Visible = True
                'Limpiar()
                Button2.Enabled = False
                Button3.Enabled = False
                Button5.Enabled = False
                Button17.Enabled = False
                Button7.Enabled = False
                Button4.Enabled = True
                Button18.Enabled = True
            End If

            RichTextBox1.Text = RichTextBox1.Text + Codigo0008(Val(TextBox32.Text) - 1) + vbCrLf
            Enviar(Codigo0008(Val(TextBox32.Text) - 1))

            If Val(TextBox32.Text) = 3 Then
                'Está activada la protección de hard
                If Checkbox1.Checked = True Then
                    TextBox2.Text = ""
                    TextBox69.Text = 60
                End If
                '------------------------------------
                TextBox2.Text = Codigo0008(2)
                Timer5.Interval = 1000
                Timer5.Enabled = True
                Timer4.Enabled = False
                TextBox39.Text = ""
                TextBox32.Text = "0"
            End If
        End If

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles Checkbox1.CheckedChanged
        If Checkbox1.Checked = True Then
            TextBox33.Text = "1"
            RadioButton1.Checked = True
            RadioButton2.Checked = False
            RadioButton5.Checked = False
            If Val(TextBox35.Text) < 1 Then
                TextBox35.Text = "1"
                MsgBox("El Período de almacenamiento de datos debe ser igual o superior a 1 minuto.")
                Checkbox1.Checked = True
            End If
        End If
    End Sub

    Private Sub TextBox33_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox33.KeyPress
        '97 - 122 = Ascii codes for simple letters
        '65 - 90  = Ascii codes for capital letters
        '48 - 57  = Ascii codes for numbers

        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub TextBox33_TextChanged(sender As Object, e As EventArgs) Handles TextBox33.TextChanged
        Dim cad = Str(Math.Round(Val(TextBox33.Text), 0))
        TextBox33.Text = Mid(cad, 2, Len(cad))
        If Val(TextBox33.Text <> 1) Or RadioButton1.Checked = False Then
            Checkbox1.Checked = False
        End If
    End Sub

    Private Sub TextBox35_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox35.KeyPress
        '97 - 122 = Ascii codes for simple letters
        '65 - 90  = Ascii codes for capital letters
        '48 - 57  = Ascii codes for numbers

        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub Timer5_Tick(sender As Object, e As EventArgs) Handles Timer5.Tick
        TextBox36.Text += 1 'Actualiza el progreso de la barra y guardado
    End Sub

    Private Sub Guardar(HoraioReal As String, FechaReal As String, TituloFecha As String, TituloHora As String)
        'Unidades
        Dim abu
        abu = 0
        If LCase(TextBox93.Text) = "true" Or LCase(TextBox93.Text) = "false" Then
            abu = 0
        Else
            abu = 1
        End If

        If abu = 1 Then
            TextBox93.Text = "false"
        End If
        '---------

        Dim Mo = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Modelo")

        Dim Car = ";"
        Car = (GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "CCSV"))
        Car = Mid(Car, 2, Len(Car) - 2)

        Dim Sep = ","
        Sep = (GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "SEPD"))
        Sep = Mid(Sep, 2, Len(Sep) - 2)

        If Sep = Car Then
            Car = ";"
            Sep = ","
        End If

        If Len(Car) < 1 Then
            Car = ";"
        End If
        If Len(Car) > 4 Then
            Car = ";"
        End If

        'CSV
        Dim Tit = "true"
        Tit = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Leyenda"))

        Dim Ti = "diario"
        Ti = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Tipo"))

        'Leyenda
        Dim LUnid = "true"
        LUnid = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LUnidades"))

        Dim LPT = "Particulas Totales"
        LPT = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LPT")

        Dim LPM10 = "Particulas PM10"
        LPM10 = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LPM10")

        Dim LPM25 = "Particulas PM2.5"
        LPM25 = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LPM25")

        Dim LPM1 = "Particulas PM1"
        LPM1 = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LPM1")

        Dim LTemp = "Temperatura"
        LTemp = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LTEMP")

        Dim LHU = "Humedad"
        LHU = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LHU")

        Dim LVV = "Velocidad del Viento"
        LVV = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LVV")

        Dim LDV = "Direccion del Viento"
        LDV = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LDV")

        Dim LP_PT = "Prom. Particulas Totales"
        LP_PT = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_PT")

        Dim LP_PM10 = "Prom. Particulas PM10"
        LP_PM10 = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_PM10")

        Dim LP_PM25 = "Prom. Particulas PM2.5"
        LP_PM25 = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_PM25")

        Dim LP_PM1 = "Prom. Particulas PM1"
        LP_PM1 = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_PM1")

        Dim LP_Temp = "Prom. Temperatura"
        LP_Temp = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_TEMP")

        Dim LP_HU = "Prom. Humedad"
        LP_HU = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_HU")

        Dim LP_VV = "Prom. Velocidad del Viento"
        LP_VV = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_VV")

        Dim LP_DV = "Prom. Direccion del Viento"
        LP_DV = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LP_DV")

        'Dia y Hora
        Dim Di = "false"
        Di = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Dia"))

        Dim Ho = "true"
        Ho = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Hora"))

        'Instantaneas
        Dim PT = "true"
        PT = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "PT"))

        Dim PM10 = "true"
        PM10 = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "PM10"))

        Dim PM25 = "true"
        PM25 = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "PM25"))

        Dim PM1 = "true"
        PM1 = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "PM1"))

        Dim Temp = "false"
        Temp = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "TEMP"))

        Dim HU = "false"
        HU = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "HU"))

        Dim VV = "false"
        VV = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "VV"))

        Dim DV = "false"
        DV = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "DV"))

        'Promedio
        Dim P_PT = "true"
        P_PT = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_PT"))

        Dim P_PM10 = "true"
        P_PM10 = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_PM10"))

        Dim P_PM25 = "true"
        P_PM25 = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_PM25"))

        Dim P_PM1 = "true"
        P_PM1 = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_PM1"))

        Dim P_Temp = "false"
        P_Temp = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_TEMP"))

        Dim P_HU = "false"
        P_HU = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_HU"))

        Dim P_VV = "false"
        P_VV = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_VV"))

        Dim P_DV = "false"
        P_DV = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "P_DV"))

        Dim Fecha = FechaReal
        '----------------------

        Dim FechaD, Nombre
        Nombre = ""
        FechaD = ""

        If Ti = "diario" Then
            FechaD = Fecha
            Dim fecha2 As DateTime = DateTime.ParseExact(FechaReal, TextBox94.Text, CultureInfo.InvariantCulture)
            Nombre = fecha2.ToString("dd-MM-yyyy")
        End If

        If Ti = "mensual" Then
            FechaD = Fecha
            Dim fecha2 As DateTime = DateTime.ParseExact(FechaReal, TextBox94.Text, CultureInfo.InvariantCulture)
            Nombre = fecha2.ToString("MM-yyyy")
        End If

        Nombre += "-Datos-" + Mo + ".csv"

        Dim fname As String = TextBox82.Text + "\" + Nombre

        Dim cad = ""
        Dim Titulo = ""

        'Medida Instantánea
        'Partículas Totales
        If PT = "true" Then 'Si está habilitado
            If CheckBox2.Checked = True Then
                If TextBox54.Text = "2" And TextBox9.Text = "" Then
                    TextBox9.Text = "0.00"
                    TextBox97.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox9.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox97.Text + Car
                End If
                If CheckBox10.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LPT + " (um/m^3)" + Car
                    Else
                        Titulo += LPT + Car
                    End If
                End If
                If CheckBox10.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LPT + " (mg/m^3)" + Car
                    Else
                        Titulo += LPT + Car
                    End If
                End If
            End If
        End If

        'Partículas PM10
        If PM10 = "true" Then 'Si está habilitado
            If CheckBox3.Checked = True Then
                If TextBox54.Text = "2" And TextBox10.Text = "" Then
                    TextBox10.Text = "0.00"
                    TextBox98.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox10.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox98.Text + Car
                End If
                If CheckBox11.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LPM10 + " (um/m^3)" + Car
                    Else
                        Titulo += LPM10 + Car
                    End If
                End If
                If CheckBox11.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LPM10 + " (mg/m^3)" + Car
                    Else
                        Titulo += LPM10 + Car
                    End If
                End If
            End If
        End If

        'Partículas PM2.5
        If PM25 = "true" Then 'Si está habilitado
            If CheckBox4.Checked = True Then
                If TextBox54.Text = "2" And TextBox11.Text = "" Then
                    TextBox11.Text = "0.00"
                    TextBox99.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox11.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox99.Text + Car
                End If
                If CheckBox12.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LPM25 + " (um/m^3)" + Car
                    Else
                        Titulo += LPM25 + Car
                    End If
                End If
                If CheckBox12.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LPM25 + " (mg/m^3)" + Car
                    Else
                        Titulo += LPM25 + Car
                    End If
                End If
            End If
        End If

        'Partículas PM1
        If PM1 = "true" Then 'Si está habilitado
            If CheckBox5.Checked = True Then
                If TextBox54.Text = "2" And TextBox12.Text = "" Then
                    TextBox12.Text = "0.00"
                    TextBox100.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox12.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox100.Text + Car
                End If
                If CheckBox13.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LPM1 + " (um/m^3)" + Car
                    Else
                        Titulo += LPM1 + Car
                    End If
                End If
                If CheckBox13.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LPM1 + " (mg/m^3)" + Car
                    Else
                        Titulo += LPM1 + Car
                    End If
                End If
            End If
        End If

        'Temperatura
        If Temp = "true" Then 'Si está habilitado
            If CheckBox6.Checked = True Then
                If TextBox54.Text = "2" And TextBox13.Text = "" Then
                    TextBox13.Text = "0.00"
                    TextBox101.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox13.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox101.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LTemp + " (°C)" + Car
                Else
                    Titulo += LTemp + Car
                End If
            End If
        End If

        'Humedad
        If HU = "true" Then 'Si está habilitado
            If CheckBox7.Checked = True Then
                If TextBox54.Text = "2" And TextBox14.Text = "" Then
                    TextBox14.Text = "0.00"
                    TextBox102.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox14.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox102.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LHU + " (%)" + Car
                Else
                    Titulo += LHU + Car
                End If
            End If
        End If

        'Velocidad del Viento
        If VV = "true" Then 'Si está habilitado
            If CheckBox8.Checked = True Then
                If TextBox54.Text = "2" And TextBox15.Text = "" Then
                    TextBox15.Text = "0.00"
                    TextBox103.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox15.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox103.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LVV + " (km/h)" + Car
                Else
                    Titulo += LVV + Car
                End If
            End If
        End If

        'Dirección del Viento
        If DV = "true" Then 'Si está habilitado
            If CheckBox9.Checked = True Then
                If TextBox54.Text = "2" And TextBox16.Text = "" Then
                    TextBox16.Text = "0.00"
                    TextBox104.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox16.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox104.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LDV + " (Grados)" + Car
                Else
                    Titulo += LDV + Car
                End If
            End If
        End If
        '------------------------------------------------------------------

        'Medidas Promedios
        'Prom. Partículas Totales
        If P_PT = "true" Then 'Si está habilitado
            If CheckBox2.Checked = True Then
                If TextBox54.Text = "2" And TextBox19.Text = "" Then
                    TextBox19.Text = "0.00"
                    TextBox105.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox19.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox105.Text + Car
                End If
                If CheckBox10.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LP_PT + " (um/m^3)" + Car
                    Else
                        Titulo += LP_PT + Car
                    End If
                End If
                If CheckBox10.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LP_PT + " (mg/m^3)" + Car
                    Else
                        Titulo += LP_PT + Car
                    End If
                End If
            End If
        End If

        'Prom. Partículas PM10
        If P_PM10 = "true" Then 'Si está habilitado
            If CheckBox3.Checked = True Then
                If TextBox54.Text = "2" And TextBox20.Text = "" Then
                    TextBox20.Text = "0.00"
                    TextBox106.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox20.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox106.Text + Car
                End If
                If CheckBox11.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LP_PM10 + " (um/m^3)" + Car
                    Else
                        Titulo += LP_PM10 + Car
                    End If
                End If
                If CheckBox11.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LP_PM10 + " (mg/m^3)" + Car
                    Else
                        Titulo += LP_PM10 + Car
                    End If
                End If
            End If
        End If

        'Prom. Partículas PM2.5
        If P_PM25 = "true" Then 'Si está habilitado
            If CheckBox4.Checked = True Then
                If TextBox54.Text = "2" And TextBox21.Text = "" Then
                    TextBox21.Text = "0.00"
                    TextBox107.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox21.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox107.Text + Car
                End If
                If CheckBox12.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LP_PM25 + " (um/m^3)" + Car
                    Else
                        Titulo += LP_PM25 + Car
                    End If
                End If
                If CheckBox12.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LP_PM25 + " (mg/m^3)" + Car
                    Else
                        Titulo += LP_PM25 + Car
                    End If
                End If
            End If
        End If

        'Prom. Partículas PM1
        If P_PM1 = "true" Then 'Si está habilitado
            If CheckBox5.Checked = True Then
                If TextBox54.Text = "2" And TextBox22.Text = "" Then
                    TextBox22.Text = "0.00"
                    TextBox108.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox22.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox108.Text + Car
                End If
                If CheckBox13.Checked = True Then
                    If LUnid = "true" Then
                        Titulo += LP_PM1 + " (um/m^3)" + Car
                    Else
                        Titulo += LP_PM1 + Car
                    End If
                End If
                If CheckBox13.Checked = False Then
                    If LUnid = "true" Then
                        Titulo += LP_PM1 + " (mg/m^3)" + Car
                    Else
                        Titulo += LP_PM1 + Car
                    End If
                End If
            End If
        End If

        'Prom. Temperatura
        If P_Temp = "true" Then 'Si está habilitado
            If CheckBox6.Checked = True Then
                If TextBox54.Text = "2" And TextBox23.Text = "" Then
                    TextBox23.Text = "0.00"
                    TextBox109.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox23.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox109.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LP_Temp + " (°C)" + Car
                Else
                    Titulo += LP_Temp + Car
                End If
            End If
        End If

        'Prom. Humedad
        If P_HU = "true" Then 'Si está habilitado
            If CheckBox7.Checked = True Then
                If TextBox54.Text = "2" And TextBox24.Text = "" Then
                    TextBox24.Text = "0.00"
                    TextBox110.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox24.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox110.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LP_HU + " (%)" + Car
                Else
                    Titulo += LP_HU + Car
                End If
            End If
        End If

        'Prom. Velocidad del Viento
        If P_VV = "true" Then 'Si está habilitado
            If CheckBox8.Checked = True Then
                If TextBox54.Text = "2" And TextBox25.Text = "" Then
                    TextBox25.Text = "0.00"
                    TextBox111.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox25.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox111.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LP_VV + " (km/h)" + Car
                Else
                    Titulo += LP_VV + Car
                End If
            End If
        End If

        'Prom. Dirección del Viento
        If P_DV = "true" Then 'Si está habilitado
            If CheckBox9.Checked = True Then
                If TextBox54.Text = "2" And TextBox26.Text = "" Then
                    TextBox26.Text = "0.00"
                    TextBox112.Text = "0.00"
                End If
                If LCase(TextBox93.Text) = "true" Then
                    cad += TextBox26.Text + Car
                End If
                If LCase(TextBox93.Text) = "false" Then
                    cad += TextBox112.Text + Car
                End If
                If LUnid = "true" Then
                    Titulo += LP_DV + " (Grados)" + Car
                Else
                    Titulo += LP_DV + Car
                End If
            End If
        End If
        '------------------------------------------------------------------

        If cad <> "" Then
            cad = Mid(cad, 1, Len(cad) - Len(Car))
        End If
        If Titulo <> "" Then
            Titulo = Mid(Titulo, 1, Len(Titulo) - Len(Car))
        End If
        Dim cad2 = ""
        Dim Titulo2 = ""

        If Di = "true" Then
            cad2 = FechaD + TextBox96.Text
            Titulo2 = TituloFecha + Car
        End If

        If Ho = "true" Then
            cad2 += HoraioReal + Car
            Titulo2 += TituloHora + Car
        End If

        Dim NewCSVData As String = cad2 + cad + Car
        Dim NewCSVTitle As String = Titulo2 + Titulo

        Dim dn = 0

        'El punto va por defecto, pero si se especifica otro separador decimal se cambia
        If Sep <> "." Then
            NewCSVData = PuntoPorCaracter(NewCSVData, Sep)
        End If

        'Se da el dato nulo
        If cad = Car + Car + Car + Car + Car + Car + Car Then
            dn = 1
        End If

        'DN=2: Guarda leyenda de error por falta de dato
        If dn = 1 And TextBox54.Text = "3" Then
            NewCSVData = cad2 + "Error por falta de datos"
        End If

        'DN = 0: No guardar la falta de datos
        Dim ng = 0
        If dn = 1 And TextBox54.Text = "0" Then
            ng = 1
        End If

        If System.IO.File.Exists(fname) Then
            If ng = 0 Then
                Dim fOpen As New IO.StreamWriter(fname, True)
                fOpen.WriteLine(NewCSVData)
                fOpen.Close()
            End If
        Else
            Dim fOpen As New IO.StreamWriter(fname, True)
            If Tit = "true" Then 'Si está habilitado el título
                fOpen.WriteLine(NewCSVTitle)
            End If
            If ng = 0 Then
                fOpen.WriteLine(NewCSVData)
            End If
            fOpen.Close()
        End If
    End Sub

    Private Sub SumarPeriodo(periodo As Integer, tipo As String)
        If periodo > 0 Then
            Dim fechayHora As DateTime
            Dim nuevaFechaHora As DateTime
            DateTime.TryParse(TextBox116.Text, fechayHora)

            If tipo = "h" Then
                nuevaFechaHora = fechayHora.AddHours(periodo)
            End If
            If tipo = "m" Then
                nuevaFechaHora = fechayHora.AddMinutes(periodo)
            End If
            If tipo = "s" Then
                nuevaFechaHora = fechayHora.AddSeconds(periodo)
            End If

            TextBox116.Text = nuevaFechaHora.ToString()
            End If
    End Sub

    Function VerificarFDFecha()
        Dim FechaFinal As String
        Dim FechaActual As DateTime
        DateTime.TryParse(TextBox116.Text, FechaActual)

        FechaFinal = FechaActual.ToString(TextBox94.Text)
        Dim TLDia = "Fecha"
        TLDia = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LDia")
        Dim LUnid = "true"
        LUnid = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LUnidades"))

        If LUnid = "true" Then
            TextBox3.Text = TLDia + "(" & TextBox94.Text & ")"
        Else
            TextBox3.Text = TLDia
        End If

        Return FechaFinal
    End Function

    Function VerificarFDHora()
        Dim HoraFinal As String
        Dim HoraActual As DateTime
        DateTime.TryParse(TextBox116.Text, HoraActual)

        HoraFinal = HoraActual.ToString(TextBox95.Text)

        Dim TLHora = "Hora"
        TLHora = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LHora")
        Dim LUnid = "true"
        LUnid = LCase(GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "LUnidades"))

        If LUnid = "true" Then
            TextBox31.Text = TLHora + "(" & TextBox95.Text & ")"
        Else
            TextBox31.Text = TLHora
        End If

        Return HoraFinal
    End Function

    Private Sub TextBox36_TextChanged(sender As Object, e As EventArgs) Handles TextBox36.TextChanged
        'Timer de Almacenamiento de datos
        'En caso de estar activa la protección de hardware apaga el equipo en tiempo muerto,

        Dim Tiempodelatencia = Val(TextBox72.Text) 'Segundos
        Dim Tiempodeguardado = Val(TextBox70.Text) 'Segundos
        'Medida sin protección de hardware
        If Checkbox1.Checked = False Then

            'Cuando llega el horario justo guardo el dato de fecha y hora
            If TextBox76.Text = "0" And Val(TextBox36.Text) = Val(TextBox69.Text) Then
                'Normalización de fecha
                If RadioButton5.Checked = True Then
                    SumarPeriodo(Val(TextBox33.Text), "s")
                End If
                If RadioButton1.Checked = True Then
                    SumarPeriodo(Val(TextBox33.Text), "m")
                End If
                If RadioButton2.Checked = True Then
                    SumarPeriodo(Val(TextBox33.Text), "h")
                End If
                TextBox74.Text = VerificarFDFecha() 'Asigna la fecha actual con el formato elegido por el usuario (en Config.ini).
                TextBox75.Text = VerificarFDHora() 'Asigna la hora actual con el formato elegido por el usuario (en Config.ini).
                TextBox76.Text = "1" 'Habilitación para toma de dato y guardado (se cumplió un ciclo parcial), A los 10 seg lee y a los 15 guarda
            End If

            'TextBox69 es la cantidad de segundos totales, TextBox36 es el tiempo actual en segundos
            If TextBox76.Text = "1" And Val(TextBox36.Text) = Tiempodelatencia Then
                'Muestrea antes de guardar - unos segundos antes para que llegue el dato - protección de hardware desactivada
                TextBox39.Text = "7" 'Reenvío de código de Muestreo
                TextBox32.Text = "0"
                Timer4.Interval = Val(TextBox77.Text)
                Timer4.Enabled = True
            End If

            If TextBox76.Text = "1" And Val(TextBox36.Text) = Tiempodelatencia + Tiempodeguardado Then
                'Guardar según el tiempo de muestreo - protección de hardware desactivada
                Guardar(TextBox75.Text, TextBox74.Text, TextBox3.Text, TextBox31.Text)
                TextBox76.Text = "0" 'Deshabilitación para toma de dato y guardado (se cumplió un ciclo completo)
            End If
        End If
        '--------------------------------------------------------------------------------------------
        '--------------------------------------------------------------------------------------------

        'Medida con protección de hardware

        'TextBox35 es el campo que está en el panel de configuración, es el período de almacenamiento
        'TextBox76 en la primera parte del ciclo T76=0 hasta que llega al momento de leer, segundo ciclo T76 = 1 lee en Tiempo de Latencia, espera TDL + 5 Guarda
        'TextBox73 es tiempo de reinicio.
        If Checkbox1.Checked = True Then
            If TextBox76.Text = "0" And Val(TextBox36.Text) = (Val(TextBox35.Text) - Val(TextBox73.Text)) * 60 Then
                'Reiniciar Equipo
                'Reinicia "tiemporeinicio" min antes de guardar el dato - protección de hardware
                TextBox39.Text = "1" 'Envío Reactivar
                TextBox32.Text = "0"
                Timer4.Interval = Val(TextBox77.Text)
                Timer4.Enabled = True
            End If

            'Cuando llega el horario justo guardo el dato de fecha y hora
            If TextBox76.Text = "0" And TextBox36.Text = (Val(TextBox35.Text) * 60) Then
                'Normalización de fecha
                SumarPeriodo(Val(TextBox35.Text), "m")
                TextBox74.Text = VerificarFDFecha() 'Asigna la fecha actual con el formato elegido por el usuario (en Config.ini).
                TextBox75.Text = VerificarFDHora() 'Asigna la hora actual con el formato elegido por el usuario (en Config.ini).
                TextBox76.Text = "1" 'Habilitación para toma de dato y guardado (se cumplió un ciclo parcial), A los 10 seg lee y a los 15 guarda
                Panel13.Visible = True
                Panel13.Width = (Tiempodelatencia + Tiempodeguardado) * Val(TextBox38.Text)
                TextBox37.Text = Label24.Text
                TextBox37.ForeColor = Label4.ForeColor
                Label24.Text = "ADQUIRIENDO Y GUARDANDO DATOS"
                Label24.ForeColor = Color.Yellow
            End If

            'Cuando el dato se actualizó en el equipo lo descargo
            If TextBox76.Text = "1" And Val(TextBox36.Text) = Tiempodelatencia Then
                'Trae el dato unos segundos después que se procesa - protección de hardware desactivada
                TextBox39.Text = "7" 'Reenvío de código de Muestreo
                TextBox32.Text = "0"
                Timer4.Interval = Val(TextBox77.Text)
                Timer4.Enabled = True
            End If

            'Cuando ya llegó al programa lo guardo con la fecha y hora correcta no desfasada
            If TextBox76.Text = "1" And Val(TextBox36.Text) = Tiempodelatencia + Tiempodeguardado Then
                'Guardar según el tiempo de muestreo - protección de hardware activada
                Guardar(TextBox75.Text, TextBox74.Text, TextBox3.Text, TextBox31.Text)
                TextBox39.Text = "4" 'Envío Pausar
                TextBox32.Text = "0"
                Timer4.Interval = Val(TextBox77.Text)
                Timer4.Enabled = True
                TextBox76.Text = "0" 'Deshabilitación para toma de dato y guardado (se cumplió un ciclo completo)
                Panel13.Visible = False
                Label24.Text = TextBox37.Text
                Label24.ForeColor = TextBox37.ForeColor
            End If
        End If
        '--------------------------------------------------------------------------------------------
        '--------------------------------------------------------------------------------------------


        'Cantidad de incrementos de la barra de progreso - valor actual
        If Checkbox1.Checked = False Then
            If Val(TextBox36.Text) < Val(TextBox69.Text) Then
                Dim Valor = Val(TextBox36.Text) * Val(TextBox38.Text)
                Panel4.Width = Valor
            End If
            If Val(TextBox36.Text) = Val(TextBox69.Text) Then
                Panel4.Width = Panel2.Width - 4
                Panel4.Width = 0
                TextBox36.Text = "0"
            End If
        End If

        If Checkbox1.Checked = True Then
            If Val(TextBox36.Text) < Val(TextBox35.Text) * 60 Then
                Dim Valor = Val(TextBox36.Text) * Val(TextBox38.Text)
                Panel4.Width = Valor
            End If
            If Val(TextBox36.Text) = Val(TextBox35.Text) * 60 Then
                Panel4.Width = Panel2.Width - 4
                Panel4.Width = 0
                TextBox36.Text = "0"
            End If
        End If
    End Sub

    Private Sub TextBox38_TextChanged(sender As Object, e As EventArgs) Handles TextBox38.TextChanged
        'Incremento calculado de la barra de progreso
    End Sub

    Private Sub TextBox40_LostFocus(sender As Object, e As EventArgs) Handles TextBox40.LostFocus
        TextBox40.Text = NormNumerica(TextBox40.Text)
    End Sub

    Private Sub TextBox40_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox40.KeyPress
        If Convert.ToInt32(e.KeyChar) = Convert.ToInt32(Keys.Enter) Then
            TextBox40.Text = NormNumerica(TextBox40.Text)
        End If
    End Sub

    Private Sub TextBox41_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox41.KeyPress
        If Convert.ToInt32(e.KeyChar) = Convert.ToInt32(Keys.Enter) Then
            TextBox41.Text = NormNumerica(TextBox41.Text)
        End If
    End Sub

    Private Sub TextBox41_LostFocus(sender As Object, e As EventArgs) Handles TextBox41.LostFocus
        TextBox41.Text = NormNumerica(TextBox41.Text)
    End Sub

    Private Sub TextBox42_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox42.KeyPress
        If Convert.ToInt32(e.KeyChar) = Convert.ToInt32(Keys.Enter) Then
            TextBox40.Text = NormNumerica(TextBox40.Text)
        End If
    End Sub

    Private Sub TextBox42_LostFocus(sender As Object, e As EventArgs) Handles TextBox42.LostFocus
        TextBox40.Text = NormNumerica(TextBox40.Text)
    End Sub

    Private Sub TextBox43_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox43.KeyPress
        If Convert.ToInt32(e.KeyChar) = Convert.ToInt32(Keys.Enter) Then
            TextBox40.Text = NormNumerica(TextBox40.Text)
        End If
    End Sub

    Private Sub TextBox43_LostFocus(sender As Object, e As EventArgs) Handles TextBox43.LostFocus
        TextBox40.Text = NormNumerica(TextBox40.Text)
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked = True Then
            RadioButton4.Checked = False
            Panel7.Visible = True
            RichTextBox1.Visible = False
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        If RadioButton4.Checked = True Then
            RadioButton3.Checked = False
            Panel7.Visible = False
            RichTextBox1.Visible = True
        End If
    End Sub

    Private Sub Timer7_Tick(sender As Object, e As EventArgs) Handles Timer7.Tick
        TextBox64.Text = TextBox64.Text + 1
    End Sub

    Private Sub TextBox64_TextChanged(sender As Object, e As EventArgs) Handles TextBox64.TextChanged

        If Val(TextBox64.Text) = 2 Then
            TextBox64.Text = "0"
        End If

        If TextBox64.Text = "0" And TextBox56.Text = "1" Then
            Label47.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label47.ForeColor = Color.White
        End If


        If TextBox64.Text = "0" And TextBox57.Text = "1" Then
            Label48.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label48.ForeColor = Color.White
        End If

        If TextBox64.Text = "0" And TextBox58.Text = "1" Then
            Label49.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label49.ForeColor = Color.White
        End If

        If TextBox64.Text = "0" And TextBox59.Text = "1" Then
            Label50.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label50.ForeColor = Color.White
        End If

        If TextBox64.Text = "0" And TextBox60.Text = "1" Then
            Label51.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label51.ForeColor = Color.White
        End If

        If TextBox64.Text = "0" And TextBox61.Text = "1" Then
            Label52.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label52.ForeColor = Color.White
        End If

        If TextBox64.Text = "0" And TextBox62.Text = "1" Then
            Label53.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label53.ForeColor = Color.White
        End If

        If TextBox64.Text = "0" And TextBox63.Text = "1" Then
            Label54.ForeColor = Color.Red
        End If
        If TextBox64.Text = "1" Then
            Label54.ForeColor = Color.White
        End If
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
        'Dim cad
        'ANTES DEL TEXTBOX1 EL "3" LEE UN BLOQUE DE MEMORIA
        'ANTES DEL TEXTBOX1 EL "8" ESCRIBE UN BLOQUE DE MEMORIA
        'cad = "!" + TextBox17.Text + TextBox1.Text
        'Dim Suma = CheckSum(Mid(cad, 2, Len(cad)))
        'cad = "!" + TextBox17.Text + TextBox1.Text + Suma
        'Enviar(cad)
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim Pregunta As String
        Pregunta = MsgBox("¿Deseas realmente continuar?", vbYesNo + vbQuestion, "Topas - Resetear Control del Filtro")

        If Pregunta = vbNo Then

        Else
            MsgBox("El uso del filtro actual es: " + TextBox50.Text)
            Button9.Enabled = False
            Button10.Enabled = False
            Button11.Enabled = False
            Button12.Enabled = False
            Button13.Enabled = False
            TextBox66.Text = "1"
            Panel12.Visible = True
            Timer8.Interval = 1000
            Timer8.Enabled = True
        End If
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim Pregunta As String
        Pregunta = MsgBox("¿Deseas realmente continuar?", vbYesNo + vbQuestion, "Topas - Cambiar y Resetear Parámetros del Filtro")

        If Pregunta = vbNo Then

        Else
            MsgBox("El uso del filtro actual es: " + TextBox50.Text)
            TextBox66.Text = "2"
            Button9.Enabled = False
            Button10.Enabled = False
            Button11.Enabled = False
            Button12.Enabled = False
            Button13.Enabled = False
            Panel12.Visible = True
            Timer8.Interval = 1000
            Timer8.Enabled = True
        End If
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Dim Pregunta As String
        Pregunta = MsgBox("¿Deseas realmente continuar?", vbYesNo + vbQuestion, "Topas")

        If Pregunta = vbNo Then

        Else
            Sincronizar()
        End If
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim Pregunta As String
        Pregunta = MsgBox("¿Deseas realmente continuar?", vbYesNo + vbQuestion, "Topas - Resetear Parámetros de Mantenimiento")

        If Pregunta = vbNo Then

        Else
            TextBox66.Text = "3"
            Button9.Enabled = False
            Button10.Enabled = False
            Button11.Enabled = False
            Button12.Enabled = False
            Button13.Enabled = False
            Panel12.Visible = True
            Timer8.Interval = 1000
            Timer8.Enabled = True
        End If
    End Sub

    Private Sub Timer8_Tick(sender As Object, e As EventArgs) Handles Timer8.Tick
        TextBox65.Text = TextBox65.Text + 1
    End Sub

    Private Sub TextBox65_TextChanged(sender As Object, e As EventArgs) Handles TextBox65.TextChanged
        Dim cad
        Dim Suma
        Dim FechaAct As Date
        Dim Fecha

        If TextBox65.Text = "1" Then 'Tiempo 1
            If TextBox66.Text = "1" Then 'Resetear Control de Filtro
                'Resetea el contador de minutos del filtro
                Panel12.Width = Panel11.Width / 2
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '0188 ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA EL USO DEL FILTRO EN MINUTOS
                '0000 ES EL DATO
                cad = "!" + TextBox17.Text + "8" + "0188" + "0000"
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "0188" + "0000" + Suma
                Enviar(cad)
            End If

            If TextBox66.Text = "2" Then 'Cambiar y Resetear Parámetros del Filtro
                'Cambia hora y minuto del filtro
                Panel12.Width = (Panel11.Width / 5) * 1
                TextBox5.Text = DateTime.Now.ToString("hh:mm:ss")
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '0189 ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA HORA Y MINUTO DEL ÚLTIMO CAMBIO DE FILTRO
                cad = "!" + TextBox17.Text + "8" + "0189" + Mid(TextBox5.Text, 1, 2) + Mid(TextBox5.Text, 4, 2)
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "0189" + Mid(TextBox5.Text, 1, 2) + Mid(TextBox5.Text, 4, 2) + Suma
                Enviar(cad)
            End If

            If TextBox66.Text = "3" Then 'Cambiar de Parámetros de Mantenimiento
                'Cambia hora y minuto del día de mantenimiento
                Panel12.Width = (Panel11.Width / 5) * 1
                TextBox5.Text = DateTime.Now.ToString("hh:mm:ss")
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '0189 ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA HORA Y MINUTO DEL ÚLTIMO MANTENIMIENTO
                cad = "!" + TextBox17.Text + "8" + "018C" + Mid(TextBox5.Text, 1, 2) + Mid(TextBox5.Text, 4, 2)
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "018C" + Mid(TextBox5.Text, 1, 2) + Mid(TextBox5.Text, 4, 2) + Suma
                Enviar(cad)
            End If
        End If

        '-----------------------------------------------------------------------
        '-----------------------------------------------------------------------

        If TextBox65.Text = "2" Then 'Tiempo 2
            If TextBox66.Text = "1" Then 'Resetear Control de Filtro
                'Le da un segundo de carga a la barra
                Panel12.Width = Panel11.Width - 4
            End If

            If TextBox66.Text = "2" Then 'Cambiar y Resetear Parámetros del Filtro
                'Cambia el día del filtro
                Panel12.Width = (Panel11.Width / 5) * 2
                FechaAct = DateTime.Now.ToLongDateString()
                Fecha = Format(FechaAct, "dd/MM/yyyy")
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '018A ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA EL DÍA DEL ÚLTIMO CAMBIO DE FILTRO
                '"00" DEL FINAL ES PARA COMPLETAR EL REGISTRO NO SE USA $$
                cad = "!" + TextBox17.Text + "8" + "018A" + Mid(Fecha, 1, 2) + "00"
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "018A" + Mid(Fecha, 1, 2) + "00" + Suma
                Enviar(cad)
            End If

            If TextBox66.Text = "3" Then 'Cambiar de Parámetros de Mantenimiento
                'Cambia el día del mantenimiento
                Panel12.Width = (Panel11.Width / 5) * 2
                FechaAct = DateTime.Now.ToLongDateString()
                Fecha = Format(FechaAct, "dd/MM/yyyy")
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '018A ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA EL DÍA DEL ÚLTIMO MANTENIMIENTO
                '"00" DEL FINAL ES PARA COMPLETAR EL REGISTRO NO SE USA $$
                cad = "!" + TextBox17.Text + "8" + "018D" + Mid(Fecha, 1, 2) + "00"
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "018D" + Mid(Fecha, 1, 2) + "00" + Suma
                Enviar(cad)
            End If
        End If

        '-----------------------------------------------------------------------
        '-----------------------------------------------------------------------

        If TextBox65.Text = "3" Then 'Tiempo 3
            If TextBox66.Text = "1" Then 'Resetear Control de Filtro
                'Finaliza el proceso de reset de control de filtro
                Panel12.Visible = False
                Panel12.Width = 1
                Timer8.Enabled = False
                Button9.Enabled = True
                Button10.Enabled = True
                Button11.Enabled = True
                Button12.Enabled = True
                Button13.Enabled = True
                TextBox50.Text = "0 Min. //  0 Horas //  0 Días"
                TextBox66.Text = "0"
                TextBox65.Text = "0"
            End If

            If TextBox66.Text = "2" Then 'Cambiar y Resetear Parámetros del Filtro
                'Cambia año y mes del filtro
                Panel12.Width = (Panel11.Width / 5) * 3
                FechaAct = DateTime.Now.ToLongDateString()
                Fecha = Format(FechaAct, "dd/MM/yyyy")
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '018A ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA AÑO Y MES DEL ÚLTIMO CAMBIO DE FILTRO
                '"00" DEL FINAL ES PARA COMPLETAR EL REGISTRO NO SE USA $$
                cad = "!" + TextBox17.Text + "8" + "018B" + Mid(Fecha, 9, 2) + Mid(Fecha, 4, 2)
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "018B" + Mid(Fecha, 9, 2) + Mid(Fecha, 4, 2) + Suma
                Enviar(cad)
            End If

            If TextBox66.Text = "3" Then 'Cambiar de Parámetros de Mantenimiento
                'Cambia año y mes del mantenimiento
                Panel12.Width = (Panel11.Width / 5) * 3
                FechaAct = DateTime.Now.ToLongDateString()
                Fecha = Format(FechaAct, "dd/MM/yyyy")
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '018A ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA AÑO Y MES DEL ÚLTIMO MANTENIMIENTO
                '"00" DEL FINAL ES PARA COMPLETAR EL REGISTRO NO SE USA $$
                cad = "!" + TextBox17.Text + "8" + "018E" + Mid(Fecha, 9, 2) + Mid(Fecha, 4, 2)
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "018E" + Mid(Fecha, 9, 2) + Mid(Fecha, 4, 2) + Suma
                Enviar(cad)
            End If

        End If

        '-----------------------------------------------------------------------
        '-----------------------------------------------------------------------

        If TextBox65.Text = "4" Then 'Tiempo 4
            If TextBox66.Text = "2" Then 'Cambiar y Resetear Parámetros del Filtro
                'Resetea el contador de minutos del filtro por el cambio de fecha el filtro
                Panel12.Width = (Panel11.Width / 5) * 4
                '8 ESCRIBE UN BLOQUE DE MEMORIA
                '0188 ES LA DIRECCIÓN DE MEMORIA DONDE SE ALMACENA EL USO DEL FILTRO EN MINUTOS
                '0000 ES EL DATO
                cad = "!" + TextBox17.Text + "8" + "0188" + "0000"
                Suma = CheckSum(Mid(cad, 2, Len(cad)))
                cad = "!" + TextBox17.Text + "8" + "0188" + "0000" + Suma
                Enviar(cad)
            End If

            If TextBox66.Text = "3" Then 'Cambiar de Parámetros de Mantenimiento
                'Sincroniza el tiempo del equipo con la PC para que el mantenimiento se complete
                Panel12.Width = (Panel11.Width / 5) * 4
                Sincronizar()
            End If
        End If

        '-----------------------------------------------------------------------
        '-----------------------------------------------------------------------

        If TextBox65.Text = "5" Then 'Tiempo 5
            If TextBox66.Text = "2" Then 'Cambiar y Resetear Parámetros del Filtro
                'Le da un segundo de carga a la barra
                Panel12.Width = Panel11.Width - 4
            End If

            If TextBox66.Text = "3" Then 'Cambiar de Parámetros de Mantenimiento
                'Le da un segundo de carga a la barra
                Panel12.Width = Panel11.Width - 4
            End If
        End If

        '-----------------------------------------------------------------------
        '-----------------------------------------------------------------------

        If TextBox65.Text = "6" Then 'Tiempo 6
            If TextBox66.Text = "2" Then 'Cambiar y Resetear Parámetros del Filtro
                'Finaliza el proceso de cambio de fecha del filtro
                Panel12.Visible = False
                Panel12.Width = 1
                Timer8.Enabled = False
                Button9.Enabled = True
                Button10.Enabled = True
                Button11.Enabled = True
                Button12.Enabled = True
                Button13.Enabled = True
                TextBox50.Text = "0 Min. //  0 Horas //  0 Días"
                TextBox66.Text = "0"
                TextBox65.Text = "0"
            End If

            If TextBox66.Text = "3" Then 'Cambiar de Parámetros de Mantenimiento
                'Finaliza el proceso de cambio de fecha de mantenimiento
                Panel12.Visible = False
                Panel12.Width = 1
                Timer8.Enabled = False
                Button9.Enabled = True
                Button10.Enabled = True
                Button11.Enabled = True
                Button12.Enabled = True
                Button13.Enabled = True
                MsgBox("Para que los cambios se apliquen debe apagar y volver a encender el equipo y reiniciar el programa")
                TextBox66.Text = "0"
                TextBox65.Text = "0"
            End If
        End If
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Dim cad
        Dim Suma
        cad = "!" + TextBox17.Text + "E"
        Suma = CheckSum(Mid(cad, 2, Len(cad)))
        cad = "!" + TextBox17.Text + "E" + Suma
        Enviar(cad)
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Dim Pregunta As String
        Pregunta = MsgBox("¿Deseas realmente continuar?", vbYesNo + vbQuestion, "Topas - Limpiar Memoria Interna del Equipo")

        If Pregunta = vbNo Then

        Else
            Dim cad
            Dim Suma
            cad = "!" + TextBox17.Text + "5"
            Suma = CheckSum(TextBox17.Text + "5")
            Enviar(cad + Suma)
        End If
    End Sub

    Private Sub TextBox71_TextChanged(sender As Object, e As EventArgs) Handles TextBox71.TextChanged
        'Timer de retransmisión de último código enviado
        Dim SumaC, Codigo
        SumaC = CheckSum(TextBox17.Text + "F")
        Codigo = "!" + TextBox17.Text + "F" + SumaC

        If TextBox2.Text = Codigo Then
            If TextBox2.TextLength > 0 And Val(TextBox71.Text) = Val(TextBox4.Text) Then
                Enviar(TextBox2.Text)
            End If
        End If

        If Val(TextBox71.Text) = Val(TextBox4.Text) Then
            TextBox71.Text = "0"
        End If
    End Sub

    Private Sub TextBox85_TextChanged(sender As Object, e As EventArgs) Handles TextBox85.TextChanged
        If TextBox85.Text = "10" Then
            TextBox85.Text = "0"
            TextBox87.Text = TextBox87.Text + 1
            WriteSettingItem(Application.StartupPath + "\Config\CDGT.ini", TextBox86.Text, TextBox87.Text)
            EjecutarGraficador()
        End If
    End Sub

    Private Sub Timer6_Tick(sender As Object, e As EventArgs) Handles Timer6.Tick
        TextBox85.Text = TextBox85.Text + 1
        If TextBox91.Text = "1" Then
            TextBox90.Text = TextBox90.Text + 1
        End If
    End Sub

    Private Sub CheckBox18_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox18.CheckedChanged
        If Val(TextBox86.Text) < 1 Then
            TextBox86.Text = "1"
        End If

        If CheckBox18.Checked = True Then
            TextBox78.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "Graficar")
            TextBox79.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "GPDH")
            TextBox80.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "PAG")
            TextBox81.Text = GetSettingItem(Application.StartupPath + "\Config\" + "Config.ini", "DAG")
            TextBox91.Text = "0"
            Timer6.Interval = 1000
            Timer6.Enabled = True
            Label63.Text = "EN ESPERA - (INICIANDO)"
            Label63.ForeColor = Color.Orange
            Panel15.Visible = False
            Progreso2()
        End If

        If CheckBox18.Checked = False Then
            TextBox90.Text = "0"
            TextBox91.Text = "0"
            Timer6.Enabled = False
            Label63.Text = "DETENIDO"
            Label63.ForeColor = Color.Red
            Panel15.Visible = False
            CheckBox18.Enabled = False
            Timer9.Interval = 1000
            Timer9.Enabled = True
            MsgBox("Esta función estará deshabilitada por 20 segundos, hasta que reinicie el generador de gráficos.")
        End If
    End Sub

    Private Sub TextBox87_TextChanged(sender As Object, e As EventArgs) Handles TextBox87.TextChanged
        If Val(TextBox87.Text) >= 100 Then
            TextBox87.Text = "0"
        End If
    End Sub

    Function EjecutarGraficador()
        Dim proceso As String
        Dim ab
        ab = 0
        proceso = GetProcessNameById(idproceso)

        If proceso = "Graficador" Then
            ab = 1
        End If

        If ab = 0 Then
            TextBox91.Text = "1"
            Dim thread As New Thread(AddressOf EjecutarProceso)
            thread.Start()
        End If

        'Ver todos los procesos
        'Dim allProcesses As Process() = Process.GetProcesses()
        'Dim message As String = "Procesos en ejecución:"
        'For Each proc As Process In allProcesses
        'Message &= vbCrLf & proc.ProcessName & " (PID: " & proc.Id & ")"
        'Next
        'MsgBox(message)
        '----------------------
        Return 0
    End Function
    Function EjecutarProceso()
        Dim ruta As String = Application.StartupPath + "\Graficador.exe"
        If File.Exists(ruta) Then
            Dim proceso As New Process()
            proceso.StartInfo.FileName = ruta
            proceso.Start()
            idproceso = proceso.Id
            proceso.Dispose()
        Else
            MsgBox("El programa que genera los gráficos no está presente en el directorio del sistema.")
            CheckBox18.Checked = False
            TextBox91.Text = "0"
        End If
    End Function

    Function GetProcessNameById(ByVal processIdString As String) As String
        Try
            Dim processId As Integer = Integer.Parse(processIdString)
            Dim proc As Process = Process.GetProcessById(processId)
            Return proc.ProcessName
        Catch ex As ArgumentException
            Return Nothing
        Catch ex As FormatException
            Return Nothing
        End Try
    End Function

    Private Sub TextBox90_TextChanged(sender As Object, e As EventArgs) Handles TextBox90.TextChanged

        If Val(TextBox90.Text) <= 7 And Val(TextBox90.Text) > 0 Then
            Label63.Text = "GENERANDO GRÁFICO"
            Label63.ForeColor = Color.Lime
        End If

        If Val(TextBox90.Text) > 7 Then
            Label63.Text = "EN ESPERA"
            Label63.ForeColor = Color.Orange
        End If

        If Val(TextBox90.Text) < (Val(TextBox86.Text) * 60) Then
            Dim Valor = Val(TextBox90.Text) * Val(TextBox89.Text)
            Panel15.Width = Valor
        End If
        If Val(TextBox90.Text) = (Val(TextBox86.Text) * 60) Then
            Panel15.Width = Panel15.Width - 4
            Panel15.Width = 0
            TextBox90.Text = "0"
        End If
    End Sub

    Private Sub TextBox91_TextChanged(sender As Object, e As EventArgs) Handles TextBox91.TextChanged
        If TextBox91.Text = "1" Then
            Label63.Text = "EN ESPERA"
            Label63.ForeColor = Color.Orange
            Panel15.Visible = True
        End If
        If TextBox91.Text = "0" Then
            Label63.Text = "DETENIDO"
            Label63.ForeColor = Color.Red
            Panel5.Visible = False
        End If
    End Sub

    Private Sub TextBox92_TextChanged(sender As Object, e As EventArgs) Handles TextBox92.TextChanged
        If TextBox92.Text = "20" Then
            CheckBox18.Enabled = True
            Timer9.Enabled = False
            TextBox92.Text = "0"
        End If
    End Sub

    Private Sub Timer9_Tick(sender As Object, e As EventArgs) Handles Timer9.Tick
        TextBox92.Text = TextBox92.Text + 1
    End Sub

    Private Function PuntoPorCaracter(cadena As String, caracter As String) As String
        Dim cadena2 As String = ""
        For a = 0 To cadena.Length - 1
            Try
                If a > 0 AndAlso Char.IsDigit(cadena(a - 1)) AndAlso cadena(a) = "."c AndAlso a < cadena.Length - 1 AndAlso Char.IsDigit(cadena(a + 1)) Then
                    cadena2 += caracter
                Else
                    cadena2 += cadena(a)
                End If
            Catch ex As Exception

            End Try
        Next
        Return cadena2
    End Function

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Button5_Click(0, EventArgs.Empty)
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        Button4_Click(0, EventArgs.Empty)
    End Sub

    Private Sub TextBox113_TextChanged(sender As Object, e As EventArgs) Handles TextBox113.TextChanged
        TextBox115.Text = TextBox113.Text
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        If Button19.Text = "<<< Básico" Then
            Button19.Text = "Avanzado >>>"
            Basico()
            Exit Sub
        End If

        If Button19.Text = "Avanzado >>>" Then
            Button19.Text = "<<< Básico"
            Avanzado()
            Exit Sub
        End If

    End Sub

    Private Sub Basico()
        GroupBox2.Visible = False
        GroupBox1.Visible = False
        GroupBox12.Visible = False
        GroupBox10.Visible = False
        Label2.Visible = False
        Label6.Visible = False
        Label3.Visible = False
        TextBox2.Visible = False
        TextBox7.Visible = False
        TextBox4.Visible = False
        RadioButton3.Visible = False
        RadioButton3.Checked = True
        RadioButton4.Visible = False
        Panel8.Visible = False
        Panel9.Left = 208
        'Control de Ejecución
        GroupBox14.Visible = True
        GroupBox14.Left = 11
        GroupBox14.Top = 397
        'Graficar
        GroupBox13.Left = 510
        GroupBox13.Top = 397
        'Configuración
        GroupBox11.Left = 706
        GroupBox11.Top = 397
        Panel1.Top = 12
        'Modo de Operación
        GroupBox15.Left = 902
        GroupBox15.Top = 397
        'Estado de Conexión
        Panel18.Left = 709
        Panel18.Top = 152
        'Estado General
        Panel16.Left = 721
        Panel16.Top = 215
        'Estado Gráfico
        Panel17.Left = 713
        Panel17.Top = 295
        'Modelo del Equipo
        Panel19.Left = 748
        Panel19.Top = 33
        'Versión
        Label65.Left = 994
        Label65.Top = 476
        'Formulario
        Me.Height = 536
    End Sub

    Private Sub Avanzado()
        GroupBox2.Visible = True
        GroupBox1.Visible = True
        GroupBox12.Visible = True
        GroupBox10.Visible = True
        Label2.Visible = True
        Label6.Visible = True
        Label3.Visible = True
        TextBox2.Visible = True
        TextBox7.Visible = True
        TextBox4.Visible = True
        RadioButton3.Visible = True
        RadioButton3.Checked = True
        RadioButton4.Visible = True
        Panel8.Visible = True
        Panel9.Left = 607
        'Control de Ejecución
        GroupBox14.Visible = False
        GroupBox14.Left = 11
        GroupBox14.Top = 397
        'Graficar
        GroupBox13.Left = 902
        GroupBox13.Top = 396
        'Configuración
        GroupBox11.Left = 902
        GroupBox11.Top = 468
        Panel1.Top = 95
        'Modo de Operación
        GroupBox15.Left = 902
        GroupBox15.Top = 540
        'Estado de Conexión
        Panel18.Left = 684
        Panel18.Top = 29
        'Estado General
        Panel16.Left = 7
        Panel16.Top = 614
        'Estado Gráfico
        Panel17.Left = 336
        Panel17.Top = 614
        'Modelo del Equipo
        Panel19.Left = 9
        Panel19.Top = 91
        'Versión
        Label65.Left = 994
        Label65.Top = 657
        'Formulario
        Me.Height = 717
    End Sub

End Class