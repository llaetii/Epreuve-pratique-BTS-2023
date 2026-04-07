<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_afficherterr
    Inherits System.Windows.Forms.UserControl

    'UserControl remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnEnre = New System.Windows.Forms.Button()
        Me.DgvTerr = New System.Windows.Forms.DataGridView()
        Me.ComboCli = New System.Windows.Forms.ComboBox()
        Me.Txtvendeur = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtSup = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnModif = New System.Windows.Forms.Button()
        Me.btnDel = New System.Windows.Forms.Button()
        CType(Me.DgvTerr, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(253, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(225, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Enregsitrer les terrains de vos clients"
        '
        'btnEnre
        '
        Me.btnEnre.Location = New System.Drawing.Point(38, 300)
        Me.btnEnre.Name = "btnEnre"
        Me.btnEnre.Size = New System.Drawing.Size(92, 34)
        Me.btnEnre.TabIndex = 1
        Me.btnEnre.Text = "Enregistrer"
        Me.btnEnre.UseVisualStyleBackColor = True
        '
        'DgvTerr
        '
        Me.DgvTerr.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvTerr.Location = New System.Drawing.Point(372, 55)
        Me.DgvTerr.Name = "DgvTerr"
        Me.DgvTerr.RowHeadersWidth = 51
        Me.DgvTerr.RowTemplate.Height = 24
        Me.DgvTerr.Size = New System.Drawing.Size(407, 266)
        Me.DgvTerr.TabIndex = 2
        '
        'ComboCli
        '
        Me.ComboCli.FormattingEnabled = True
        Me.ComboCli.Location = New System.Drawing.Point(149, 214)
        Me.ComboCli.Name = "ComboCli"
        Me.ComboCli.Size = New System.Drawing.Size(180, 24)
        Me.ComboCli.TabIndex = 3
        '
        'Txtvendeur
        '
        Me.Txtvendeur.Location = New System.Drawing.Point(149, 106)
        Me.Txtvendeur.Name = "Txtvendeur"
        Me.Txtvendeur.Size = New System.Drawing.Size(180, 22)
        Me.Txtvendeur.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(14, 109)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(106, 16)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Nom du vendeur"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 160)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 16)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Superficie"
        '
        'TxtSup
        '
        Me.TxtSup.Location = New System.Drawing.Point(149, 160)
        Me.TxtSup.Name = "TxtSup"
        Me.TxtSup.Size = New System.Drawing.Size(180, 22)
        Me.TxtSup.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(14, 217)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 16)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Client"
        '
        'btnModif
        '
        Me.btnModif.Location = New System.Drawing.Point(181, 300)
        Me.btnModif.Name = "btnModif"
        Me.btnModif.Size = New System.Drawing.Size(87, 34)
        Me.btnModif.TabIndex = 9
        Me.btnModif.Text = "Modifier"
        Me.btnModif.UseVisualStyleBackColor = True
        '
        'btnDel
        '
        Me.btnDel.Location = New System.Drawing.Point(525, 343)
        Me.btnDel.Name = "btnDel"
        Me.btnDel.Size = New System.Drawing.Size(87, 34)
        Me.btnDel.TabIndex = 10
        Me.btnDel.Text = "Supprimer"
        Me.btnDel.UseVisualStyleBackColor = True
        '
        'UC_afficherterr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnDel)
        Me.Controls.Add(Me.btnModif)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.TxtSup)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Txtvendeur)
        Me.Controls.Add(Me.ComboCli)
        Me.Controls.Add(Me.DgvTerr)
        Me.Controls.Add(Me.btnEnre)
        Me.Controls.Add(Me.Label1)
        Me.Name = "UC_afficherterr"
        Me.Size = New System.Drawing.Size(800, 421)
        CType(Me.DgvTerr, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnEnre As Button
    Friend WithEvents DgvTerr As DataGridView
    Friend WithEvents ComboCli As ComboBox
    Friend WithEvents Txtvendeur As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtSup As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnModif As Button
    Friend WithEvents btnDel As Button
End Class
