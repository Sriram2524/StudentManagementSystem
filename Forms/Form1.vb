Imports Npgsql
Imports System.Data

Public Class Form1

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles ButtonSave.Click
        Try
            If TextBoxRoll.Text = "" OrElse TextBoxName.Text = "" Then
                MessageBox.Show("Please enter Roll No and Name.")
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

            MessageBox.Show("Student Record Saved Successfully")
            ClearFields()
            LoadStudents()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ButtonView_Click(sender As Object, e As EventArgs) Handles ButtonView.Click
        LoadStudents()
    End Sub

    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles ButtonDelete.Click
        Try
            If TextBoxRoll.Text = "" Then
                MessageBox.Show("Enter Roll No of the student to delete.")
                Return
            End If

            Using con As NpgsqlConnection = GetConnection()
                con.Open()
                Dim query As String = "DELETE FROM Students WHERE RollNo = @RollNo"
                Using cmd As New NpgsqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@RollNo", Integer.Parse(TextBoxRoll.Text))
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Student Record Deleted")
                    Else
                        MessageBox.Show("No student found with that Roll No")
                    End If
                End Using
            End Using

            ClearFields()
            LoadStudents()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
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
    End Sub

    Private Sub LoadStudents()
        Try
            Using con As NpgsqlConnection = GetConnection()
                con.Open()
                Dim query As String = "SELECT rollno, name, course, marks FROM students"
                Dim adapter As New NpgsqlDataAdapter(query, con)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridViewStudents.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStudents()
    End Sub

End Class