Partial Class Form1
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer = Nothing

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso (components IsNot Nothing) Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    ' --- Header ---
    Friend WithEvents PanelHeader As Panel
    Friend WithEvents LabelTitle As Label

    ' --- Card / input area ---
    Friend WithEvents PanelCard As Panel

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

    Friend WithEvents LabelStatus As Label

    Friend WithEvents DataGridViewStudents As DataGridView

    Friend WithEvents TimerFade As System.Windows.Forms.Timer
    Friend WithEvents TimerStatus As System.Windows.Forms.Timer

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()

        Me.PanelHeader = New Panel()
        Me.LabelTitle = New Label()

        Me.PanelCard = New Panel()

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

        Me.LabelStatus = New Label()

        Me.DataGridViewStudents = New DataGridView()

        Me.TimerFade = New System.Windows.Forms.Timer(Me.components)
        Me.TimerStatus = New System.Windows.Forms.Timer(Me.components)

        ' =========================================================
        ' HEADER
        ' =========================================================
        Me.PanelHeader.Dock = DockStyle.Top
        Me.PanelHeader.Height = 72
        Me.PanelHeader.BackColor = Color.FromArgb(30, 41, 59) ' slate-800

        Me.LabelTitle.Text = "Student Management System"
        Me.LabelTitle.ForeColor = Color.White
        Me.LabelTitle.Font = New Font("Segoe UI Semibold", 16.0!, FontStyle.Bold)
        Me.LabelTitle.AutoSize = True
        Me.LabelTitle.Location = New Point(28, 20)
        Me.LabelTitle.BackColor = Color.Transparent

        Me.PanelHeader.Controls.Add(Me.LabelTitle)

        ' =========================================================
        ' CARD (input form area)
        ' =========================================================
        Me.PanelCard.BackColor = Color.White
        Me.PanelCard.Location = New Point(24, 96)
        Me.PanelCard.Size = New Size(848, 210)
        Me.PanelCard.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right

        Dim labelColor As Color = Color.FromArgb(51, 65, 85) ' slate-700
        Dim labelFont As New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Dim boxFont As New Font("Segoe UI", 10.5!)

        ' --- Labels ---
        Me.LabelRoll.Text = "Roll No"
        Me.LabelRoll.ForeColor = labelColor
        Me.LabelRoll.Font = labelFont
        Me.LabelRoll.Location = New Point(28, 24)
        Me.LabelRoll.AutoSize = True

        Me.LabelName.Text = "Name"
        Me.LabelName.ForeColor = labelColor
        Me.LabelName.Font = labelFont
        Me.LabelName.Location = New Point(238, 24)
        Me.LabelName.AutoSize = True

        Me.LabelCourse.Text = "Course"
        Me.LabelCourse.ForeColor = labelColor
        Me.LabelCourse.Font = labelFont
        Me.LabelCourse.Location = New Point(448, 24)
        Me.LabelCourse.AutoSize = True

        Me.LabelMarks.Text = "Marks"
        Me.LabelMarks.ForeColor = labelColor
        Me.LabelMarks.Font = labelFont
        Me.LabelMarks.Location = New Point(658, 24)
        Me.LabelMarks.AutoSize = True

        ' --- TextBoxes ---
        Me.TextBoxRoll.Location = New Point(28, 48)
        Me.TextBoxRoll.Size = New Size(180, 28)
        Me.TextBoxRoll.Font = boxFont
        Me.TextBoxRoll.BorderStyle = BorderStyle.FixedSingle

        Me.TextBoxName.Location = New Point(238, 48)
        Me.TextBoxName.Size = New Size(180, 28)
        Me.TextBoxName.Font = boxFont
        Me.TextBoxName.BorderStyle = BorderStyle.FixedSingle

        Me.TextBoxCourse.Location = New Point(448, 48)
        Me.TextBoxCourse.Size = New Size(180, 28)
        Me.TextBoxCourse.Font = boxFont
        Me.TextBoxCourse.BorderStyle = BorderStyle.FixedSingle

        Me.TextBoxMarks.Location = New Point(658, 48)
        Me.TextBoxMarks.Size = New Size(160, 28)
        Me.TextBoxMarks.Font = boxFont
        Me.TextBoxMarks.BorderStyle = BorderStyle.FixedSingle

        ' --- Buttons ---
        Dim btnFont As New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Dim btnSize As New Size(130, 42)

        Me.ButtonSave.Text = "Save"
        Me.ButtonSave.Location = New Point(28, 104)
        Me.ButtonSave.Size = btnSize
        Me.ButtonSave.Font = btnFont
        Me.ButtonSave.ForeColor = Color.White
        Me.ButtonSave.BackColor = Color.FromArgb(22, 163, 74) ' green-600
        Me.ButtonSave.FlatStyle = FlatStyle.Flat
        Me.ButtonSave.FlatAppearance.BorderSize = 0
        Me.ButtonSave.Cursor = Cursors.Hand

        Me.ButtonView.Text = "View All"
        Me.ButtonView.Location = New Point(172, 104)
        Me.ButtonView.Size = btnSize
        Me.ButtonView.Font = btnFont
        Me.ButtonView.ForeColor = Color.White
        Me.ButtonView.BackColor = Color.FromArgb(37, 99, 235) ' blue-600
        Me.ButtonView.FlatStyle = FlatStyle.Flat
        Me.ButtonView.FlatAppearance.BorderSize = 0
        Me.ButtonView.Cursor = Cursors.Hand

        Me.ButtonDelete.Text = "Delete"
        Me.ButtonDelete.Location = New Point(316, 104)
        Me.ButtonDelete.Size = btnSize
        Me.ButtonDelete.Font = btnFont
        Me.ButtonDelete.ForeColor = Color.White
        Me.ButtonDelete.BackColor = Color.FromArgb(220, 38, 38) ' red-600
        Me.ButtonDelete.FlatStyle = FlatStyle.Flat
        Me.ButtonDelete.FlatAppearance.BorderSize = 0
        Me.ButtonDelete.Cursor = Cursors.Hand

        Me.ButtonClear.Text = "Clear"
        Me.ButtonClear.Location = New Point(460, 104)
        Me.ButtonClear.Size = btnSize
        Me.ButtonClear.Font = btnFont
        Me.ButtonClear.ForeColor = Color.FromArgb(51, 65, 85)
        Me.ButtonClear.BackColor = Color.FromArgb(226, 232, 240) ' slate-200
        Me.ButtonClear.FlatStyle = FlatStyle.Flat
        Me.ButtonClear.FlatAppearance.BorderSize = 0
        Me.ButtonClear.Cursor = Cursors.Hand

        ' --- Status banner (animated feedback instead of MessageBox spam) ---
        Me.LabelStatus.Location = New Point(28, 160)
        Me.LabelStatus.Size = New Size(790, 32)
        Me.LabelStatus.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.LabelStatus.TextAlign = ContentAlignment.MiddleLeft
        Me.LabelStatus.Text = ""
        Me.LabelStatus.Visible = False

        Me.PanelCard.Controls.Add(Me.LabelRoll)
        Me.PanelCard.Controls.Add(Me.LabelName)
        Me.PanelCard.Controls.Add(Me.LabelCourse)
        Me.PanelCard.Controls.Add(Me.LabelMarks)
        Me.PanelCard.Controls.Add(Me.TextBoxRoll)
        Me.PanelCard.Controls.Add(Me.TextBoxName)
        Me.PanelCard.Controls.Add(Me.TextBoxCourse)
        Me.PanelCard.Controls.Add(Me.TextBoxMarks)
        Me.PanelCard.Controls.Add(Me.ButtonSave)
        Me.PanelCard.Controls.Add(Me.ButtonView)
        Me.PanelCard.Controls.Add(Me.ButtonDelete)
        Me.PanelCard.Controls.Add(Me.ButtonClear)
        Me.PanelCard.Controls.Add(Me.LabelStatus)

        ' =========================================================
        ' GRID
        ' =========================================================
        Me.DataGridViewStudents.Location = New Point(24, 320)
        Me.DataGridViewStudents.Size = New Size(848, 320)
        Me.DataGridViewStudents.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom

        Me.DataGridViewStudents.ReadOnly = True
        Me.DataGridViewStudents.AllowUserToAddRows = False
        Me.DataGridViewStudents.AllowUserToDeleteRows = False
        Me.DataGridViewStudents.RowHeadersVisible = False
        Me.DataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.DataGridViewStudents.MultiSelect = False
        Me.DataGridViewStudents.BackgroundColor = Color.White
        Me.DataGridViewStudents.BorderStyle = BorderStyle.None
        Me.DataGridViewStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        Me.DataGridViewStudents.GridColor = Color.FromArgb(226, 232, 240)
        Me.DataGridViewStudents.EnableHeadersVisualStyles = False
        Me.DataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridViewStudents.ColumnHeadersHeight = 40
        Me.DataGridViewStudents.RowTemplate.Height = 32
        Me.DataGridViewStudents.Font = New Font("Segoe UI", 10.0!)

        Me.DataGridViewStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59)
        Me.DataGridViewStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        Me.DataGridViewStudents.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.DataGridViewStudents.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

        Me.DataGridViewStudents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235)
        Me.DataGridViewStudents.DefaultCellStyle.SelectionForeColor = Color.White
        Me.DataGridViewStudents.DefaultCellStyle.Padding = New Padding(6, 0, 0, 0)
        Me.DataGridViewStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)

        ' =========================================================
        ' TIMERS (drive the small animations)
        ' =========================================================
        Me.TimerFade.Interval = 15
        Me.TimerStatus.Interval = 2200

        ' =========================================================
        ' FORM
        ' =========================================================
        Me.ClientSize = New Size(896, 664)
        Me.MinimumSize = New Size(760, 520)
        Me.Text = "Student Management System"
        Me.BackColor = Color.FromArgb(241, 245, 249) ' slate-100
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Font = New Font("Segoe UI", 9.0!)

        Me.Controls.Add(Me.DataGridViewStudents)
        Me.Controls.Add(Me.PanelCard)
        Me.Controls.Add(Me.PanelHeader)
    End Sub

End Class