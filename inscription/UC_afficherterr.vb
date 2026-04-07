Imports System.Data
Imports System.Drawing.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Public Class UC_afficherterr


    Private Sub btnEnre_Click(sender As Object, e As EventArgs) Handles btnEnre.Click
        Dim conn As New MySqlConnection("Server=localhost;Uid=root;Pwd=;Database=client_topographe")
        Dim query As String = "INSERT INTO terrain (nom_vendeur,superficie,id_client) VALUES (@nom,@superficie,@id)"

        Dim cmd As New MySqlCommand(query, conn)
        cmd.Parameters.AddWithValue("@nom", Txtvendeur.Text)
        cmd.Parameters.AddWithValue("@superficie", TxtSup.Text)
        cmd.Parameters.AddWithValue("@id", ComboCli.SelectedValue)

        Try
            conn.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Terrain enregistré!")
            ChargerTerrain()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub ChargerClientsComboBox()
        Dim Conn As New MySqlConnection("Server=localhost;Uid=root;Pwd=;Database=client_topographe;")
        Dim query As String = "SELECT id_client, nom_client FROM client"
        Dim cmd As New MySqlCommand(query, Conn)

        Try
            Conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            ComboCli.Items.Clear()
            ComboCli.DisplayMember = "nom_client"
            ComboCli.ValueMember = "id_client"

            Dim dt As New DataTable
            dt.Load(reader)
            ComboCli.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        Finally
            Conn.Close()
        End Try
    End Sub
    Private Sub ChargerTerrain()
        Dim Conn As New MySqlConnection("Server=localhost;Uid=root;Pwd=;Database=client_topographe")
        Dim query As String = "SELECT * FROM terrain"
        Dim cmd As New MySqlDataAdapter(query, Conn)
        Dim dt As New DataTable
        Try
            Conn.Open()
            cmd.Fill(dt)
            DgvTerr.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub

    Private Sub UC_afficherterr_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChargerClientsComboBox()
        ChargerTerrain()
    End Sub

    Private Sub btnModif_Click(sender As Object, e As EventArgs) Handles btnModif.Click
        If DgvTerr.CurrentRow Is Nothing Then
            MessageBox.Show("Selectionner d'abord un terrain à modifier")
        End If

        Dim Conn As New MySqlConnection("Server=localhost;Pwd=;Uid=root;Database=client_topographe")
        Dim id As Integer = Convert.ToInt32(DgvTerr.CurrentRow.Cells("id_terrain").Value)
        Dim query As String = "UPDATE terrain SET nom_vendeur=@nom, superficie=@superficie , id_client=@id_client WHERE id_terrain=@id"
        Dim cmd As New MySqlCommand(query, Conn)
        cmd.Parameters.AddWithValue("@nom", Txtvendeur.Text)
        cmd.Parameters.AddWithValue("@superficie", TxtSup.Text)
        cmd.Parameters.AddWithValue("@id_client", ComboCli.SelectedValue)
        cmd.Parameters.AddWithValue("@id", id)
        Try
            Conn.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Terrain modifié avec succes!")
            ChargerTerrain()
            ClearTextbox()
        Catch ex As Exception
            MessageBox.Show("ERREUR : " & ex.Message)
        Finally
            Conn.Close()
        End Try

    End Sub

    Private Sub DgvTerr_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvTerr.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DgvTerr.Rows(e.RowIndex)
            TxtSup.Text = row.Cells("superficie").Value.ToString()
            Txtvendeur.Text = row.Cells("nom_vendeur").Value.ToString()
        End If
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If DgvTerr.CurrentRow Is Nothing Then
            MessageBox.Show("Selcetionner un terrain à modifier!")
        End If

        Dim confirmation As DialogResult = MessageBox.Show("Etes-vous sure de vouloir supprimer ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirmation = DialogResult.Yes Then
            Dim conn As New MySqlConnection("Server=localhost;Pwd=;Uid=root;Database=client_topographe")
            Dim id As Integer = Convert.ToInt32(DgvTerr.CurrentRow.Cells("id_terrain").Value)
            Dim query As String = "DELETE FROM terrain WHERE id_terrain=@id"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", id)
            Try
                conn.Open()
                cmd.ExecuteNonQuery()
                MessageBox.Show("Terrain supprimé !")
                ChargerTerrain()
            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            Finally
                conn.Close()
            End Try
        End If

    End Sub
    Private Sub ClearTextbox()
        TxtSup.Clear()
        Txtvendeur.Clear()
    End Sub
End Class
