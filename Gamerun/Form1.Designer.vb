<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Timer1 = New Timer(components)
        btnStart = New Button()
        lblScore = New Label()
        cmbDifficulty = New ComboBox()
        SuspendLayout()
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        ' 
        ' btnStart
        ' 
        btnStart.Location = New Point(248, 309)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(94, 29)
        btnStart.TabIndex = 0
        btnStart.Text = "Start"
        btnStart.UseVisualStyleBackColor = True
        ' 
        ' lblScore
        ' 
        lblScore.AutoSize = True
        lblScore.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblScore.ForeColor = Color.Transparent
        lblScore.Location = New Point(-2, -1)
        lblScore.Name = "lblScore"
        lblScore.Size = New Size(87, 28)
        lblScore.TabIndex = 1
        lblScore.Text = "Score: 0"
        ' 
        ' cmbDifficulty
        ' 
        cmbDifficulty.FormattingEnabled = True
        cmbDifficulty.Items.AddRange(New Object() {"Easy", "Medium", "Hard"})
        cmbDifficulty.Location = New Point(223, 221)
        cmbDifficulty.Name = "cmbDifficulty"
        cmbDifficulty.Size = New Size(151, 28)
        cmbDifficulty.TabIndex = 2
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(655, 450)
        ControlBox = False
        Controls.Add(cmbDifficulty)
        Controls.Add(lblScore)
        Controls.Add(btnStart)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        TransparencyKey = Color.MistyRose
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Timer1 As Timer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Friend WithEvents btnStart As Button
    Friend WithEvents lblScore As Label
    Friend WithEvents cmbDifficulty As ComboBox
End Class
