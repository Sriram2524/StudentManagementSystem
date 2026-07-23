Imports System.Data.SqlClient

Public Class FormLogin

    ' Simple hardcoded credentials for demo purposes.
    ' In a real system these should be validated against a Users table with hashed passwords.
    Private Const AdminUsername As String = "admin"
    Private Const AdminPassword As String = "admin123"

    Private Sub ButtonLogin_Click(sender As Object, e As EventArgs) Handles ButtonLogin.Click

        Dim enteredUser As String = TextBoxUsername.Text.Trim()
        Dim enteredPass As String = TextBoxPassword.Text.Trim()

        If String.IsNullOrEmpty(enteredUser) OrElse String.IsNullOrEmpty(enteredPass) Then
            MessageBox.Show("Please enter both username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If enteredUser = AdminUsername AndAlso enteredPass = AdminPassword Then
            Dim mainForm As New Form1()
            mainForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TextBoxPassword.Clear()
            TextBoxPassword.Focus()
        End If

    End Sub

    Private Sub ButtonExit_Click(sender As Object, e As EventArgs) Handles ButtonExit.Click
        Application.Exit()
    End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBoxUsername.Focus()
    End Sub

End Class
