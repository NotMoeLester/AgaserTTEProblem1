<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.artifactName = New System.Windows.Forms.TextBox()
        Me.originCountry = New System.Windows.Forms.TextBox()
        Me.year_Discovered = New System.Windows.Forms.TextBox()
        Me.saveArtifact = New System.Windows.Forms.Button()
        Me.updateArtifact = New System.Windows.Forms.Button()
        Me.deleteArtifact = New System.Windows.Forms.Button()
        Me.loadRecords = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Condition = New System.Windows.Forms.ComboBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.TextBoxHiddenID = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'artifactName
        '
        Me.artifactName.Location = New System.Drawing.Point(127, 129)
        Me.artifactName.Name = "artifactName"
        Me.artifactName.Size = New System.Drawing.Size(238, 20)
        Me.artifactName.TabIndex = 0
        '
        'originCountry
        '
        Me.originCountry.Location = New System.Drawing.Point(127, 169)
        Me.originCountry.Name = "originCountry"
        Me.originCountry.Size = New System.Drawing.Size(238, 20)
        Me.originCountry.TabIndex = 1
        '
        'year_Discovered
        '
        Me.year_Discovered.Location = New System.Drawing.Point(127, 208)
        Me.year_Discovered.Name = "year_Discovered"
        Me.year_Discovered.Size = New System.Drawing.Size(238, 20)
        Me.year_Discovered.TabIndex = 2
        '
        'saveArtifact
        '
        Me.saveArtifact.BackColor = System.Drawing.Color.PeachPuff
        Me.saveArtifact.Location = New System.Drawing.Point(97, 310)
        Me.saveArtifact.Name = "saveArtifact"
        Me.saveArtifact.Size = New System.Drawing.Size(131, 34)
        Me.saveArtifact.TabIndex = 3
        Me.saveArtifact.Text = "Save Artifact"
        Me.saveArtifact.UseVisualStyleBackColor = False
        '
        'updateArtifact
        '
        Me.updateArtifact.BackColor = System.Drawing.Color.PeachPuff
        Me.updateArtifact.Location = New System.Drawing.Point(234, 310)
        Me.updateArtifact.Name = "updateArtifact"
        Me.updateArtifact.Size = New System.Drawing.Size(131, 34)
        Me.updateArtifact.TabIndex = 4
        Me.updateArtifact.Text = "Update Artifact"
        Me.updateArtifact.UseVisualStyleBackColor = False
        '
        'deleteArtifact
        '
        Me.deleteArtifact.BackColor = System.Drawing.Color.PeachPuff
        Me.deleteArtifact.Location = New System.Drawing.Point(97, 348)
        Me.deleteArtifact.Name = "deleteArtifact"
        Me.deleteArtifact.Size = New System.Drawing.Size(131, 34)
        Me.deleteArtifact.TabIndex = 5
        Me.deleteArtifact.Text = "Delete Artifact"
        Me.deleteArtifact.UseVisualStyleBackColor = False
        '
        'loadRecords
        '
        Me.loadRecords.BackColor = System.Drawing.Color.PeachPuff
        Me.loadRecords.Location = New System.Drawing.Point(234, 348)
        Me.loadRecords.Name = "loadRecords"
        Me.loadRecords.Size = New System.Drawing.Size(131, 34)
        Me.loadRecords.TabIndex = 6
        Me.loadRecords.Text = "Load Artifacts"
        Me.loadRecords.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(37, 132)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Artifact Name"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(32, 172)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(84, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Origin Country"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(30, 211)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Year Discovered"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Condition
        '
        Me.Condition.FormattingEnabled = True
        Me.Condition.Items.AddRange(New Object() {"Excellent", "Good", "Fair", "Poor"})
        Me.Condition.Location = New System.Drawing.Point(127, 256)
        Me.Condition.Name = "Condition"
        Me.Condition.Size = New System.Drawing.Size(238, 21)
        Me.Condition.TabIndex = 10
        '
        'DataGridView1
        '
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(389, 121)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(376, 272)
        Me.DataGridView1.TabIndex = 11
        '
        'TextBoxHiddenID
        '
        Me.TextBoxHiddenID.Location = New System.Drawing.Point(463, 240)
        Me.TextBoxHiddenID.Name = "TextBoxHiddenID"
        Me.TextBoxHiddenID.Size = New System.Drawing.Size(238, 20)
        Me.TextBoxHiddenID.TabIndex = 12
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.OrangeRed
        Me.Label4.Font = New System.Drawing.Font("Cambria", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(28, 25)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(326, 25)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Museum Artifact Record System"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.OrangeRed
        Me.Button1.Location = New System.Drawing.Point(-1, -6)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(808, 84)
        Me.Button1.TabIndex = 14
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SandyBrown
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Condition)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.loadRecords)
        Me.Controls.Add(Me.deleteArtifact)
        Me.Controls.Add(Me.updateArtifact)
        Me.Controls.Add(Me.saveArtifact)
        Me.Controls.Add(Me.year_Discovered)
        Me.Controls.Add(Me.originCountry)
        Me.Controls.Add(Me.artifactName)
        Me.Controls.Add(Me.TextBoxHiddenID)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents artifactName As TextBox
    Friend WithEvents originCountry As TextBox
    Friend WithEvents year_Discovered As TextBox
    Friend WithEvents saveArtifact As Button
    Friend WithEvents updateArtifact As Button
    Friend WithEvents deleteArtifact As Button
    Friend WithEvents loadRecords As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Condition As ComboBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents TextBoxHiddenID As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Button1 As Button
End Class
