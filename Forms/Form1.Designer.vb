Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer = Nothing

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso (components IsNot Nothing) Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Friend WithEvents LabelRoll As Label
    Friend WithEvents LabelName As Label
    Friend WithEvents LabelCourse As Label
    Friend WithEvents LabelMarks As Label

    Friend WithEvents TextBoxRoll As TextBox
    Friend WithEvents TextBoxName As TextBox
    Friend WithEvents TextBoxCourse As TextBox
    Friend WithEvents TextBoxMarks As TextBox

    Friend WithEvents ButtonSave As Button
    Friend WithEvents ButtonView As Button
    Friend WithEvents ButtonDelete As Button
    Friend WithEvents ButtonClear As Button

    Friend WithEvents DataGridViewStudents As DataGridView

    Private Sub InitializeComponent()
        Me.LabelRoll = New Label()
        Me.LabelName = New Label()
        Me.LabelCourse = New Label()
        Me.LabelMarks = New Label()

        Me.TextBoxRoll = New TextBox()
        Me.TextBoxName = New TextBox()
        Me.TextBoxCourse = New TextBox()
        Me.TextBoxMarks = New TextBox()

        Me.ButtonSave = New Button()
        Me.ButtonView = New Button()
        Me.ButtonDelete = New Button()
        Me.ButtonClear = New Button()

        Me.DataGridViewStudents = New DataGridView()

        ' --- Labels ---
        Me.LabelRoll.Text = "Roll No:"
        Me.LabelRoll.Location = New Point(30, 30)
        Me.LabelRoll.AutoSize = True

        Me.LabelName.Text = "Name:"
        Me.LabelName.Location = New Point(30, 65)
        Me.LabelName.AutoSize = True

        Me.LabelCourse.Text = "Course:"
        Me.LabelCourse.Location = New Point(30, 100)
        Me.LabelCourse.AutoSize = True

        Me.LabelMarks.Text = "Marks:"
        Me.LabelMarks.Location = New Point(30, 135)
        Me.LabelMarks.AutoSize = True

        ' --- TextBoxes ---
        Me.TextBoxRoll.Location = New Point(120, 27)
        Me.TextBoxRoll.Size = New Size(150, 20)

        Me.TextBoxName.Location = New Point(120, 62)
        Me.TextBoxName.Size = New Size(150, 20)

        Me.TextBoxCourse.Location = New Point(120, 97)
        Me.TextBoxCourse.Size = New Size(150, 20)

        Me.TextBoxMarks.Location = New Point(120, 132)
        Me.TextBoxMarks.Size = New Size(150, 20)

        ' --- Buttons ---
        Me.ButtonSave.Text = "Save"
        Me.ButtonSave.Location = New Point(30, 175)
        Me.ButtonSave.Size = New Size(80, 30)

        Me.ButtonView.Text = "View All"
        Me.ButtonView.Location = New Point(120, 175)
        Me.ButtonView.Size = New Size(80, 30)

        Me.ButtonDelete.Text = "Delete"
        Me.ButtonDelete.Location = New Point(210, 175)
        Me.ButtonDelete.Size = New Size(80, 30)

        Me.ButtonClear.Text = "Clear"
        Me.ButtonClear.Location = New Point(300, 175)
        Me.ButtonClear.Size = New Size(80, 30)

        ' --- DataGridView ---
        Me.DataGridViewStudents.Location = New Point(30, 220)
        Me.DataGridViewStudents.Size = New Size(500, 200)
        Me.DataGridViewStudents.ReadOnly = True

        ' --- Form ---
        Me.ClientSize = New Size(560, 450)
        Me.Text = "Student Management System"

        Me.Controls.Add(Me.LabelRoll)
        Me.Controls.Add(Me.LabelName)
        Me.Controls.Add(Me.LabelCourse)
        Me.Controls.Add(Me.LabelMarks)
        Me.Controls.Add(Me.TextBoxRoll)
        Me.Controls.Add(Me.TextBoxName)
        Me.Controls.Add(Me.TextBoxCourse)
        Me.Controls.Add(Me.TextBoxMarks)
        Me.Controls.Add(Me.ButtonSave)
        Me.Controls.Add(Me.ButtonView)
        Me.Controls.Add(Me.ButtonDelete)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.DataGridViewStudents)
    End Sub

End Class