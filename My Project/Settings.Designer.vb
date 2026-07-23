Option Strict On
Option Explicit On

Namespace My

    <Global.System.Runtime.CompilerServices.CompilerGeneratedAttribute(),
     Global.System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.0.0.0")>
    Partial Friend NotInheritable Class MySettings
        Inherits Global.System.Configuration.ApplicationSettingsBase

        Private Shared defaultInstance As MySettings = CType(Global.System.Configuration.ApplicationSettingsBase.Synchronized(New MySettings()), MySettings)

        Public Shared ReadOnly Property [Default]() As MySettings
            Get
                Return defaultInstance
            End Get
        End Property

        <Global.System.Configuration.ApplicationScopedSettingAttribute(),
         Global.System.Diagnostics.DebuggerNonUserCodeAttribute(),
         Global.System.Configuration.SpecialSettingAttribute(Global.System.Configuration.SpecialSetting.ConnectionString),
         Global.System.Configuration.DefaultSettingValueAttribute("Data Source=.;Initial Catalog=StudentDB;Integrated Security=True")>
        Public ReadOnly Property StudentDBConnectionString() As String
            Get
                Return CType(Me("StudentDBConnectionString"), String)
            End Get
        End Property

    End Class

End Namespace

Namespace My

    Friend Module MySettingsProperty

        <Global.System.Runtime.CompilerServices.CompilerGeneratedAttribute()>
        Friend ReadOnly Property Settings() As Global.StudentManagementSystem.My.MySettings
            Get
                Return Global.StudentManagementSystem.My.MySettings.Default
            End Get
        End Property

    End Module

End Namespace
