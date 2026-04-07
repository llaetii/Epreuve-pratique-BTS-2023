Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Form1
    Private Sub login_Click(sender As Object, e As EventArgs) Handles login.Click

        Dim Conn As New MySqlConnection("Server=localhost;Uid=root;Pwd=;Database=client_topographe;")

        Dim query As String = "SELECT * FROM topographe WHERE email=@email AND mot_de_passe=@mot_de_passe;"
        Dim cmd As New MySqlCommand(query, Conn)

        cmd.Parameters.AddWithValue("@email", TextBox1.Text)
        cmd.Parameters.AddWithValue("@mot_de_passe", TextBox2.Text)

        Try
            Conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.HasRows Then
                MessageBox.Show("Connexion reussie!")
                Dim frm_accueil As New form_accueil
                frm_accueil.Show()
                Me.Hide()
            Else
                MessageBox.Show("Email ou mot de passe incorrect")
                TextBox1.Clear()
                TextBox2.Clear()

            End If
        Catch ex As Exception
            MessageBox.Show("Erreur :" & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub
End Class
