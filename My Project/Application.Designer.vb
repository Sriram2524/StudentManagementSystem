Option Strict On
Option Explicit On

Namespace My

    Partial Friend Class MyApplication

        <System.Diagnostics.DebuggerStepThrough()>
        Public Sub New()
            MyBase.New(Microsoft.VisualBasic.ApplicationServices.AuthenticationMode.Windows)
            Me.IsSingleInstance = False
            Me.EnableVisualStyles = True
            Me.SaveMySettingsOnExit = True
            Me.ShutdownStyle = Microsoft.VisualBasic.ApplicationServices.ShutdownMode.AfterMainFormCloses
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Protected Overrides Sub OnCreateMainForm()
            ' The login form is shown first; it opens Form1 after a successful login.
            Me.MainForm = Global.StudentManagementSystem.FormLogin
        End Sub

    End Class

End Namespace
