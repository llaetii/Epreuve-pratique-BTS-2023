Public Class form_accueil

    Private Sub AfficherUc(uc As UserControl)
        PnlContenu.Controls.Clear()
        uc.Dock = DockStyle.Fill
        PnlContenu.Controls.Add(uc)
    End Sub

    Private Sub EnregistrerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EnregistrerToolStripMenuItem.Click
        Dim uc As New UC_enregistrercli
        AfficherUc(uc)
    End Sub

    Private Sub AfficherToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AfficherToolStripMenuItem.Click
        Dim uc As New UC_affichercli
        AfficherUc(uc)
    End Sub

    Private Sub EnregistrerToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles EnregistrerToolStripMenuItem1.Click
        Dim uc As New UC_afficherterr
        AfficherUc(uc)
    End Sub
End Class