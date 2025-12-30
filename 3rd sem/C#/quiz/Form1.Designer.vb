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
        CB1 = New System.Windows.Forms.ComboBox()
        B1 = New Button()
        B2 = New Button()
        B3 = New Button()
        B4 = New Button()
        SuspendLayout()
        ' 
        ' CB1
        ' 
        CB1.FormattingEnabled = True
        CB1.Location = New Point(241, 129)
        CB1.Name = "CB1"
        CB1.Size = New Size(282, 23)
        CB1.TabIndex = 0
        ' 
        ' B1
        ' 
        B1.Location = New Point(91, 231)
        B1.Name = "B1"
        B1.Size = New Size(109, 49)
        B1.TabIndex = 1
        B1.Text = "ADD"
        B1.UseVisualStyleBackColor = True
        ' 
        ' B2
        ' 
        B2.Location = New Point(241, 231)
        B2.Name = "B2"
        B2.Size = New Size(109, 49)
        B2.TabIndex = 2
        B2.Text = "DELETE"
        B2.UseVisualStyleBackColor = True
        ' 
        ' B3
        ' 
        B3.Location = New Point(414, 231)
        B3.Name = "B3"
        B3.Size = New Size(109, 49)
        B3.TabIndex = 3
        B3.Text = "SEARCH"
        B3.UseVisualStyleBackColor = True
        ' 
        ' B4
        ' 
        B4.Location = New Point(583, 231)
        B4.Name = "B4"
        B4.Size = New Size(109, 49)
        B4.TabIndex = 4
        B4.Text = "CLEAR"
        B4.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(B4)
        Controls.Add(B3)
        Controls.Add(B2)
        Controls.Add(B1)
        Controls.Add(CB1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents CB1 As System.Windows.Forms.ComboBox
    Friend WithEvents B1 As Button
    Friend WithEvents B2 As Button
    Friend WithEvents B3 As Button
    Friend WithEvents B4 As Button

End Class
