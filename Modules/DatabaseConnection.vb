Imports Npgsql

Module DatabaseConnection

    Private connectionString As String = "Host=ep-calm-tooth-ayp5vhnv-pooler.c-5.us-east-2.aws.neon.tech;Port=5432;Database=neondb;Username=neondb_owner;Password=npg_3NfMvJ2ChYnI;SSL Mode=Require;Trust Server Certificate=true"

    Public Function GetConnection() As NpgsqlConnection
        Return New NpgsqlConnection(connectionString)
    End Function

End Module