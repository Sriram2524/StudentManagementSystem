Public Class Student
    Public Property RollNo As Integer
    Public Property Name As String
    Public Property Course As String
    Public Property Marks As Integer

    Public Sub New()
    End Sub

    Public Sub New(rollNo As Integer, name As String, course As String, marks As Integer)
        Me.RollNo = rollNo
        Me.Name = name
        Me.Course = course
        Me.Marks = marks
    End Sub
End Class