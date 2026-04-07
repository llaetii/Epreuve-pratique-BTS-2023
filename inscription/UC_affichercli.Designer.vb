<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_affichercli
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
        Me.DgvCli = New System.Windows.Forms.DataGridView()
        Me.btn_afficher = New System.Windows.Forms.Button()
        CType(Me.DgvCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(347, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Liste des  clients"
        '
        'DgvCli
        '
        Me.DgvCli.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvCli.Location = New System.Drawing.Point(180, 94)
        Me.DgvCli.Name = "DgvCli"
        Me.DgvCli.RowHeadersWidth = 51
        Me.DgvCli.RowTemplate.Height = 24
        Me.DgvCli.Size = New System.Drawing.Size(440, 231)
        Me.DgvCli.TabIndex = 1
        '
        'btn_afficher
        '
        Me.btn_afficher.Location = New System.Drawing.Point(350, 363)
        Me.btn_afficher.Name = "btn_afficher"
        Me.btn_afficher.Size = New System.Drawing.Size(75, 23)
        Me.btn_afficher.TabIndex = 2
        Me.btn_afficher.Text = "Afficher"
        Me.btn_afficher.UseVisualStyleBackColor = True
        '
        'UC_affichercli
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btn_afficher)
        Me.Controls.Add(Me.DgvCli)
        Me.Controls.Add(Me.Label1)
        Me.Name = "UC_affichercli"
        Me.Size = New System.Drawing.Size(800, 421)
        CType(Me.DgvCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents DgvCli As DataGridView
    Friend WithEvents btn_afficher As Button
End Class
