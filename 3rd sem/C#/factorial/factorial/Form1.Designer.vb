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
        B1 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        TB2 = New TextBox()
        TB1 = New TextBox()
        SuspendLayout()
        ' 
        ' B1
        ' 
        B1.Location = New Point(251, 280)
        B1.Name = "B1"
        B1.Size = New Size(104, 23)
        B1.TabIndex = 0
        B1.Text = "CALCULATE"
        B1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(176, 85)
        Label1.Name = "Label1"
        Label1.Size = New Size(104, 15)
        Label1.TabIndex = 1
        Label1.Text = "ENTER A NUMBER"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(176, 171)
        Label2.Name = "Label2"
        Label2.Size = New Size(79, 15)
        Label2.TabIndex = 2
        Label2.Text = "FACTORIAL IS"
        ' 
        ' TB2
        ' 
        TB2.Location = New Point(478, 163)
        TB2.Name = "TB2"
        TB2.Size = New Size(100, 23)
        TB2.TabIndex = 3
        ' 
        ' TB1
        ' 
        TB1.Location = New Point(478, 82)
        TB1.Name = "TB1"
        TB1.Size = New Size(100, 23)
        TB1.TabIndex = 4
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(TB1)
        Controls.Add(TB2)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(B1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents B1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TB2 As TextBox
    Friend WithEvents TB1 As TextBox

End Class
