<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_enregistrercli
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtNom = New System.Windows.Forms.TextBox()
        Me.Enregistrer = New System.Windows.Forms.Button()
        Me.TxtAdresse = New System.Windows.Forms.TextBox()
        Me.Txttel = New System.Windows.Forms.TextBox()
        Me.DgvCli = New System.Windows.Forms.DataGridView()
        Me.Update = New System.Windows.Forms.Button()
        Me.Delete = New System.Windows.Forms.Button()
        CType(Me.DgvCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(318, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(138, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Enregistrer vos clients"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 194)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Adresse"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 131)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(39, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Nom "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(3, 253)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 16)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Téléphone"
        '
        'TxtNom
        '
        Me.TxtNom.Location = New System.Drawing.Point(82, 131)
        Me.TxtNom.Name = "TxtNom"
        Me.TxtNom.Size = New System.Drawing.Size(177, 22)
        Me.TxtNom.TabIndex = 4
        '
        'Enregistrer
        '
        Me.Enregistrer.Location = New System.Drawing.Point(15, 337)
        Me.Enregistrer.Name = "Enregistrer"
        Me.Enregistrer.Size = New System.Drawing.Size(95, 34)
        Me.Enregistrer.TabIndex = 5
        Me.Enregistrer.Text = "Enregistrer"
        Me.Enregistrer.UseVisualStyleBackColor = True
        '
        'TxtAdresse
        '
        Me.TxtAdresse.Location = New System.Drawing.Point(82, 191)
        Me.TxtAdresse.Name = "TxtAdresse"
        Me.TxtAdresse.Size = New System.Drawing.Size(177, 22)
        Me.TxtAdresse.TabIndex = 6
        '
        'Txttel
        '
        Me.Txttel.Location = New System.Drawing.Point(82, 250)
        Me.Txttel.Name = "Txttel"
        Me.Txttel.Size = New System.Drawing.Size(177, 22)
        Me.Txttel.TabIndex = 7
        '
        'DgvCli
        '
        Me.DgvCli.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvCli.Location = New System.Drawing.Point(287, 82)
        Me.DgvCli.Name = "DgvCli"
        Me.DgvCli.RowHeadersWidth = 51
        Me.DgvCli.RowTemplate.Height = 24
        Me.DgvCli.Size = New System.Drawing.Size(496, 234)
        Me.DgvCli.TabIndex = 8
        '
        'Update
        '
        Me.Update.Location = New System.Drawing.Point(164, 337)
        Me.Update.Name = "Update"
        Me.Update.Size = New System.Drawing.Size(95, 34)
        Me.Update.TabIndex = 9
        Me.Update.Text = "Modifier"
        Me.Update.UseVisualStyleBackColor = True
        '
        'Delete
        '
        Me.Delete.Location = New System.Drawing.Point(498, 347)
        Me.Delete.Name = "Delete"
        Me.Delete.Size = New System.Drawing.Size(95, 34)
        Me.Delete.TabIndex = 10
        Me.Delete.Text = "Supprimer"
        Me.Delete.UseVisualStyleBackColor = True
        '
        'UC_enregistrercli
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Delete)
        Me.Controls.Add(Me.Update)
        Me.Controls.Add(Me.DgvCli)
        Me.Controls.Add(Me.Txttel)
        Me.Controls.Add(Me.TxtAdresse)
        Me.Controls.Add(Me.Enregistrer)
        Me.Controls.Add(Me.TxtNom)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "UC_enregistrercli"
        Me.Size = New System.Drawing.Size(800, 421)
        CType(Me.DgvCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtNom As TextBox
    Friend WithEvents Enregistrer As Button
    Friend WithEvents TxtAdresse As TextBox
    Friend WithEvents Txttel As TextBox
    Friend WithEvents DgvCli As DataGridView
    Friend WithEvents Update As Button
    Friend WithEvents Delete As Button
End Class
