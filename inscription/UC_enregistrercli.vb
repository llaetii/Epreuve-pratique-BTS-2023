Imports System.ComponentModel
Imports MySql.Data.MySqlClient

Public Class UC_enregistrercli
    Private Sub Enregistrer_Click(sender As Object, e As EventArgs) Handles Enregistrer.Click
        Dim Conn As New MySqlConnection("Server=localhost;Uid=root;Pwd=;Database=client_topographe")
        Dim query As String = "INSERT INTO client (nom_client,adresse,telephone) VALUES (@nom,@adresse,@telephone)"
        Dim cmd As New MySqlCommand(query, Conn)
        cmd.Parameters.AddWithValue("@nom", TxtNom.Text)
        cmd.Parameters.AddWithValue("@adresse", TxtAdresse.Text)
        cmd.Parameters.AddWithValue("@telephone", Txttel.Text)

        Try
            Conn.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Client Enregistré avec succes!")
            ChargerClients()
            viderChamp()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)

        Finally
            Conn.Close()

        End Try


    End Sub

    Private Sub ChargerClients()
        Dim Conn As New MySqlConnection("Server=localhost;Uid=root;Pwd=;Database=client_topographe")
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


    Private Sub UC_enregistrercli_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChargerClients()
    End Sub




    Private Sub Update_Click(sender As Object, e As EventArgs) Handles Update.Click
        If DgvCli.CurrentRow Is Nothing Then
            MessageBox.Show("Selectionner d'abord un client !")
        End If
        Dim id As Integer = Convert.ToInt32(DgvCli.CurrentRow.Cells("id_client").Value)

        Dim Conn As New MySqlConnection("Server=localhost;Uid=root;Pwd=;Database=client_topographe")
        Dim query As String = "UPDATE client SET nom_client=@nom, adresse=@adresse, telephone=@telephone WHERE id_client=@id"
        Dim cmd As New MySqlCommand(query, Conn)
        cmd.Parameters.AddWithValue("@nom", TxtNom.Text)
        cmd.Parameters.AddWithValue("@adresse", TxtAdresse.Text)
        cmd.Parameters.AddWithValue("telephone", Txttel.Text)
        cmd.Parameters.AddWithValue("@id", id)

        Try
            Conn.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Modifications enregistrées avec succes !")
            ChargerClients()
            viderChamp()
        Catch ex As Exception
            MessageBox.Show("Erreur :" & ex.Message)
        Finally
            Conn.Close()

        End Try

    End Sub

    Private Sub viderChamp()
        TxtNom.Clear()
        TxtAdresse.Clear()
        Txttel.Clear()
    End Sub

    Private Sub DgvCli_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvCli.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DgvCli.Rows(e.RowIndex)
            TxtNom.Text = row.Cells("nom_client").Value.ToString()
            TxtAdresse.Text = row.Cells("adresse").Value.ToString()
            Txttel.Text = row.Cells("telephone").Value.ToString()
        End If
    End Sub

    Private Sub Delete_Click(sender As Object, e As EventArgs) Handles Delete.Click
        If DgvCli.CurrentRow Is Nothing Then
            MessageBox.Show("Selectionner d'abord un client à supprimer!")
        End If

        Dim confirmation As DialogResult = MessageBox.Show("Etes-vous sure de vouloir supprimer ce client ?", " Confirmation ", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        Dim id As Integer = Convert.ToInt32(DgvCli.CurrentRow.Cells("id_client").Value)

        If confirmation = DialogResult.Yes Then
            Dim Conn As New MySqlConnection("Server=localhost;Pwd=;Uid=root;Database=client_topographe")
            Dim query As String = "DELETE FROM client WHERE id_client=@id"
            Dim cmd As New MySqlCommand(query, Conn)
            cmd.Parameters.AddWithValue("@id", id)

            Try
                Conn.Open()
                cmd.ExecuteNonQuery()
                MessageBox.Show("Client supprimé avec succes")
                ChargerClients()
            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            Finally
                Conn.Close()
            End Try
        End If



    End Sub
End Class
