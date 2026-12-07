Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private ReadOnly _processors As List(Of FileProcessorBase)
    Private txtInputFile As TextBox
    Private txtOutputFile As TextBox
    Private cmbAlgorithm As ComboBox
    Private rbEncode As RadioButton
    Private rbDecode As RadioButton
    Private txtKey As TextBox
    Private btnRun As Button
    Private txtLog As TextBox
    Private lblStats As Label

    Public Sub New()
        _processors = ProcessorFactory.GetAllProcessors()
        InitializeUi()
    End Sub

    Private Sub InitializeUi()
        Me.Text = "ООП Модуль архивации и шифрования файлов (VB.NET)"
        Me.Size = New Size(760, 520)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(24, 28, 36)
        Me.ForeColor = Color.White
        Me.Font = New Font("Segoe UI", 10.0F)

        Dim lblTitle As New Label With {
            .Text = "Модуль архиватора и шифровальщика файлов",
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(96, 165, 250),
            .Location = New Point(24, 18),
            .AutoSize = True
        }
        Me.Controls.Add(lblTitle)

        ' Исходный файл
        Me.Controls.Add(New Label With {.Text = "Исходный файл:", .Location = New Point(24, 62), .AutoSize = True})
        txtInputFile = New TextBox With {.Location = New Point(24, 86), .Width = 580, .BackColor = Color.FromArgb(35, 41, 54), .ForeColor = Color.White}
        Dim btnBrowseIn As New Button With {.Text = "Обзор...", .Location = New Point(614, 84), .Width = 105, .Height = 29, .BackColor = Color.FromArgb(51, 65, 85), .FlatStyle = FlatStyle.Flat}
        AddHandler btnBrowseIn.Click, AddressOf OnBrowseInput
        Me.Controls.Add(txtInputFile)
        Me.Controls.Add(btnBrowseIn)

        ' Выходной файл
        Me.Controls.Add(New Label With {.Text = "Результирующий файл:", .Location = New Point(24, 124), .AutoSize = True})
        txtOutputFile = New TextBox With {.Location = New Point(24, 148), .Width = 580, .BackColor = Color.FromArgb(35, 41, 54), .ForeColor = Color.White}
        Dim btnBrowseOut As New Button With {.Text = "Сохранить...", .Location = New Point(614, 146), .Width = 105, .Height = 29, .BackColor = Color.FromArgb(51, 65, 85), .FlatStyle = FlatStyle.Flat}
        AddHandler btnBrowseOut.Click, AddressOf OnBrowseOutput
        Me.Controls.Add(txtOutputFile)
        Me.Controls.Add(btnBrowseOut)

        ' Выбор алгоритма
        Me.Controls.Add(New Label With {.Text = "Алгоритм обработки:", .Location = New Point(24, 190), .AutoSize = True})
        cmbAlgorithm = New ComboBox With {
            .Location = New Point(24, 214),
            .Width = 340,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .BackColor = Color.FromArgb(35, 41, 54),
            .ForeColor = Color.White
        }
        For Each proc In _processors
            cmbAlgorithm.Items.Add(String.Format("[{0}] {1}", proc.Category, proc.Name))
        Next
        cmbAlgorithm.SelectedIndex = 0
        AddHandler cmbAlgorithm.SelectedIndexChanged, AddressOf OnAlgorithmChanged
        Me.Controls.Add(cmbAlgorithm)

        ' Режим работы
        rbEncode = New RadioButton With {.Text = "Сжать / Зашифровать", .Location = New Point(390, 215), .AutoSize = True, .Checked = True}
        rbDecode = New RadioButton With {.Text = "Распаковать / Расшифровать", .Location = New Point(555, 215), .AutoSize = True}
        AddHandler rbEncode.CheckedChanged, AddressOf OnModeChanged
        Me.Controls.Add(rbEncode)
        Me.Controls.Add(rbDecode)

        ' Ключ / пароль
        Me.Controls.Add(New Label With {.Text = "Ключ / пароль (для алгоритмов шифрования):", .Location = New Point(24, 254), .AutoSize = True})
        txtKey = New TextBox With {.Location = New Point(24, 278), .Width = 340, .Enabled = False, .BackColor = Color.FromArgb(35, 41, 54), .ForeColor = Color.White}
        Me.Controls.Add(txtKey)

        ' Кнопка запуска
        btnRun = New Button With {
            .Text = "Выполнить обработку",
            .Location = New Point(390, 274),
            .Width = 329,
            .Height = 34,
            .BackColor = Color.FromArgb(37, 99, 235),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
            .FlatStyle = FlatStyle.Flat
        }
        AddHandler btnRun.Click, AddressOf OnExecuteClick
        Me.Controls.Add(btnRun)

        ' Статистика и журнал
        lblStats = New Label With {
            .Text = "Готов к работе. Выберите файл и алгоритм.",
            .Location = New Point(24, 322),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(148, 163, 184)
        }
        Me.Controls.Add(lblStats)

        txtLog = New TextBox With {
            .Location = New Point(24, 350),
            .Width = 695,
            .Height = 115,
            .Multiline = True,
            .ReadOnly = True,
            .ScrollBars = ScrollBars.Vertical,
            .BackColor = Color.FromArgb(15, 18, 24),
            .ForeColor = Color.FromArgb(52, 211, 153),
            .Font = New Font("Consolas", 9.5F)
        }
        Me.Controls.Add(txtLog)
    End Sub

    Private Function CurrentProcessor() As FileProcessorBase
        Return _processors(cmbAlgorithm.SelectedIndex)
    End Function

    Private Sub OnAlgorithmChanged(sender As Object, e As EventArgs)
        Dim proc = CurrentProcessor()
        txtKey.Enabled = proc.RequiresKey
        If Not proc.RequiresKey Then txtKey.Clear()
        UpdateDefaultOutputPath()
    End Sub

    Private Sub OnModeChanged(sender As Object, e As EventArgs)
        UpdateDefaultOutputPath()
    End Sub

    Private Sub UpdateDefaultOutputPath()
        If String.IsNullOrWhiteSpace(txtInputFile.Text) Then Return
        Dim proc = CurrentProcessor()
        If rbEncode.Checked Then
            txtOutputFile.Text = txtInputFile.Text & proc.DefaultExtension
        Else
            If txtInputFile.Text.EndsWith(proc.DefaultExtension, StringComparison.OrdinalIgnoreCase) Then
                txtOutputFile.Text = txtInputFile.Text.Substring(0, txtInputFile.Text.Length - proc.DefaultExtension.Length) & ".restored"
            Else
                txtOutputFile.Text = txtInputFile.Text & ".decoded"
            End If
        End If
    End Sub

    Private Sub OnBrowseInput(sender As Object, e As EventArgs)
        Using ofd As New OpenFileDialog()
            If ofd.ShowDialog() = DialogResult.OK Then
                txtInputFile.Text = ofd.FileName
                UpdateDefaultOutputPath()
            End If
        End Using
    End Sub

    Private Sub OnBrowseOutput(sender As Object, e As EventArgs)
        Using sfd As New SaveFileDialog()
            If sfd.ShowDialog() = DialogResult.OK Then
                txtOutputFile.Text = sfd.FileName
            End If
        End Using
    End Sub

    Private Sub OnExecuteClick(sender As Object, e As EventArgs)
        Dim proc = CurrentProcessor()
        Dim mode = If(rbEncode.Checked, OperationMode.Encode, OperationMode.Decode)
        Dim outPath As String = txtOutputFile.Text.Trim()
    If String.IsNullOrWhiteSpace(outPath) Then
        outPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "output_file" & proc.DefaultExtension)
    ElseIf Not Path.IsPathRooted(outPath) Then
        outPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), outPath)
    End If
    txtOutputFile.Text = outPath
    Dim res = proc.Execute(txtInputFile.Text, outPath, mode, txtKey.Text)

        If res.Success Then
            lblStats.Text = String.Format("До: {0} байт | После: {1} байт | Эффективность: {2}% | Время: {3} мс", res.InputSize, res.OutputSize, res.RatioPercent, res.ElapsedMs)
            lblStats.ForeColor = Color.FromArgb(52, 211, 153)
            txtLog.AppendText(String.Format("[OK] {0} ({1}): {2} -> {3} ({4} мс){5}", res.AlgorithmName, res.Mode, Path.GetFileName(res.InputPath), Path.GetFileName(res.OutputPath), res.ElapsedMs, Environment.NewLine))
        Else
            lblStats.Text = String.Format("Ошибка: {0}", res.Message)
            lblStats.ForeColor = Color.FromArgb(248, 113, 113)
            txtLog.AppendText(String.Format("[ERR] {0}{1}", res.Message, Environment.NewLine))
        End If
    End Sub
End Class

