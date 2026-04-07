Imports MySql.Data.MySqlClient
Imports System.Data
Public Class UC_affichercli
    Private Sub btn_afficher_Click(sender As Object, e As EventArgs) Handles btn_afficher.Click
        Dim Conn As New MySqlConnection("Server=localhost;Pwd=;Uid=root;Database=client_topographe")
        Dim query As String = "SELECT * FROM client"
        Dim cmd As New MySqlDataAdapter(query, Conn)
        Dim dt As New DataTable
        Try
            Conn.Open()
            cmd.Fill(dt)
            DgvCli.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub


End Class
