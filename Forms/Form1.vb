Imports Npgsql
Imports System.Data
Imports System.Drawing.Drawing2D

Public Class Form1

    Public Sub New()
        InitializeComponent()

        ' --- visual polish that doesn't belong in the designer boilerplate ---
        RoundPanel(PanelCard, 14)
        AddHandler PanelCard.Resize, Sub() RoundPanel(PanelCard, 14)

        AddHoverEffect(ButtonSave, Color.FromArgb(22, 163, 74), Color.FromArgb(16, 132, 60))
        AddHoverEffect(ButtonView, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216))
        AddHoverEffect(ButtonDelete, Color.FromArgb(220, 38, 38), Color.FromArgb(185, 28, 28))
        AddHoverEffect(ButtonClear, Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225))

        ' fade the form in on open instead of just snapping into view
        Me.Opacity = 0
        AddHandler TimerFade.Tick, AddressOf TimerFade_Tick
        AddHandler TimerStatus.Tick, AddressOf TimerStatus_Tick
    End Sub

    ' =========================================================
    ' SMALL VISUAL HELPERS
    ' =========================================================

    ' Rounds the corners of a panel so the "card" doesn't look like a flat WinForms box.
    Private Sub RoundPanel(p As Panel, radius As Integer)
        If p.Width = 0 OrElse p.Height = 0 Then Return
        Dim path As New GraphicsPath()
        Dim r As Rectangle = New Rectangle(0, 0, p.Width, p.Height)
        Dim d As Integer = radius * 2
        path.AddArc(r.X, r.Y, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        p.Region = New Region(path)
    End Sub

    ' Lightens/darkens a flat button on hover so the UI feels alive without needing image assets.
    Private Sub AddHoverEffect(btn As Button, normalColor As Color, hoverColor As Color)
        btn.BackColor = normalColor
        AddHandler btn.MouseEnter, Sub() btn.BackColor = hoverColor
        AddHandler btn.MouseLeave, Sub() btn.BackColor = normalColor
    End Sub

    ' Shows a colored, auto-fading status banner instead of an interruptive MessageBox
    ' for routine success/info feedback (save/delete/view).
    Private Sub ShowStatus(message As String, kind As String)
        Dim backColor As Color
        Dim foreColor As Color = Color.White
        Select Case kind
            Case "success"
                backColor = Color.FromArgb(220, 252, 231)
                foreColor = Color.FromArgb(22, 101, 52)
            Case "error"
                backColor = Color.FromArgb(254, 226, 226)
                foreColor = Color.FromArgb(153, 27, 27)
            Case Else
                backColor = Color.FromArgb(219, 234, 254)
                foreColor = Color.FromArgb(30, 64, 175)
        End Select

        LabelStatus.Text = "  " & message
        LabelStatus.BackColor = backColor
        LabelStatus.ForeColor = foreColor
        LabelStatus.Visible = True

        TimerStatus.Stop()
        TimerStatus.Start()
    End Sub

    Private Sub TimerStatus_Tick(sender As Object, e As EventArgs)
        TimerStatus.Stop()
        LabelStatus.Visible = False
    End Sub

    Private Sub TimerFade_Tick(sender As Object, e As EventArgs)
        If Me.Opacity < 1.0 Then
            Me.Opacity = Math.Min(1.0, Me.Opacity + 0.08)
        Else
            TimerFade.Stop()
        End If
    End Sub

    ' =========================================================
    ' DATA ACTIONS
    ' =========================================================

    Private Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles ButtonSave.Click
        Try
            If TextBoxRoll.Text = "" OrElse TextBoxName.Text = "" Then
                ShowStatus("Please enter Roll No and Name.", "error")
                Return
            End If

            Using con As NpgsqlConnection = GetConnection()
                con.Open()
                Dim query As String = "INSERT INTO Students (RollNo, Name, Course, Marks) VALUES (@RollNo, @Name, @Course, @Marks)"
                Using cmd As New NpgsqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@RollNo", Integer.Parse(TextBoxRoll.Text))
                    cmd.Parameters.AddWithValue("@Name", TextBoxName.Text)
                    cmd.Parameters.AddWithValue("@Course", TextBoxCourse.Text)
                    cmd.Parameters.AddWithValue("@Marks", Integer.Parse(TextBoxMarks.Text))
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ShowStatus("Student record saved successfully.", "success")
            ClearFields()
            LoadStudents()

        Catch ex As Exception
            ShowStatus("Error: " & ex.Message, "error")
        End Try
    End Sub

    Private Sub ButtonView_Click(sender As Object, e As EventArgs) Handles ButtonView.Click
        LoadStudents()
        ShowStatus("Student list refreshed.", "info")
    End Sub

    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles ButtonDelete.Click
        Try
            If TextBoxRoll.Text = "" Then
                ShowStatus("Select a row or enter a Roll No to delete.", "error")
                Return
            End If

            Using con As NpgsqlConnection = GetConnection()
                con.Open()
                Dim query As String = "DELETE FROM Students WHERE RollNo = @RollNo"
                Using cmd As New NpgsqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@RollNo", Integer.Parse(TextBoxRoll.Text))
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        ShowStatus("Student record deleted.", "success")
                    Else
                        ShowStatus("No student found with that Roll No.", "error")
                    End If
                End Using
            End Using

            ClearFields()
            LoadStudents()

        Catch ex As Exception
            ShowStatus("Error: " & ex.Message, "error")
        End Try
    End Sub

    Private Sub ButtonClear_Click(sender As Object, e As EventArgs) Handles ButtonClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        TextBoxRoll.Clear()
        TextBoxName.Clear()
        TextBoxCourse.Clear()
        TextBoxMarks.Clear()
        TextBoxRoll.Focus()
        DataGridViewStudents.ClearSelection()
    End Sub

    Private Sub LoadStudents()
        Try
            Using con As NpgsqlConnection = GetConnection()
                con.Open()
                Dim query As String = "SELECT rollno, name, course, marks FROM students ORDER BY rollno"
                Dim adapter As New NpgsqlDataAdapter(query, con)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridViewStudents.DataSource = table
            End Using
        Catch ex As Exception
            ShowStatus("Error loading data: " & ex.Message, "error")
        End Try
    End Sub

    ' THE FIX: clicking a row now fills the input fields, so Save (edit-then-save-new),
    ' and especially Delete, work the way you'd expect from looking at the grid.
    Private Sub DataGridViewStudents_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewStudents.CellClick
        If e.RowIndex < 0 Then Return ' header row

        Dim row As DataGridViewRow = DataGridViewStudents.Rows(e.RowIndex)
        TextBoxRoll.Text = row.Cells("rollno").Value?.ToString()
        TextBoxName.Text = row.Cells("name").Value?.ToString()
        TextBoxCourse.Text = row.Cells("course").Value?.ToString()
        TextBoxMarks.Text = row.Cells("marks").Value?.ToString()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStudents()
        TimerFade.Start()
    End Sub

End Class