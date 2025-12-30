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
        Button1 = New Button()
        h3 = New HScrollBar()
        Label1 = New Label()
        p1 = New PictureBox()
        tb1 = New TextBox()
        v1 = New VScrollBar()
        h1 = New HScrollBar()
        h2 = New HScrollBar()
        tb3 = New TextBox()
        tb2 = New TextBox()
        Timer1 = New Timer(components)
        Timer2 = New Timer(components)
        Label2 = New Label()
        Label3 = New Label()
        CType(p1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(215, 383)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 0
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' h3
        ' 
        h3.Location = New Point(210, 240)
        h3.Maximum = 255
        h3.Name = "h3"
        h3.Size = New Size(80, 17)
        h3.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(125, 83)
        Label1.Name = "Label1"
        Label1.Size = New Size(30, 15)
        Label1.TabIndex = 2
        Label1.Text = "date"
        ' 
        ' p1
        ' 
        p1.Image = My.Resources.Resources.p5
        p1.Location = New Point(548, 91)
        p1.Name = "p1"
        p1.Size = New Size(142, 99)
        p1.SizeMode = PictureBoxSizeMode.StretchImage
        p1.TabIndex = 3
        p1.TabStop = False
        ' 
        ' tb1
        ' 
        tb1.Location = New Point(268, 75)
        tb1.Name = "tb1"
        tb1.Size = New Size(100, 23)
        tb1.TabIndex = 4
        ' 
        ' v1
        ' 
        v1.Location = New Point(548, 275)
        v1.Maximum = 24
        v1.Minimum = 4
        v1.Name = "v1"
        v1.Size = New Size(17, 80)
        v1.TabIndex = 5
        v1.Value = 4
        ' 
        ' h1
        ' 
        h1.Location = New Point(210, 338)
        h1.Maximum = 255
        h1.Name = "h1"
        h1.Size = New Size(80, 17)
        h1.TabIndex = 6
        ' 
        ' h2
        ' 
        h2.Location = New Point(210, 288)
        h2.Maximum = 255
        h2.Name = "h2"
        h2.Size = New Size(80, 17)
        h2.TabIndex = 7
        ' 
        ' tb3
        ' 
        tb3.Location = New Point(268, 167)
        tb3.Name = "tb3"
        tb3.Size = New Size(100, 23)
        tb3.TabIndex = 8
        ' 
        ' tb2
        ' 
        tb2.Location = New Point(268, 118)
        tb2.Name = "tb2"
        tb2.Size = New Size(100, 23)
        tb2.TabIndex = 9
        ' 
        ' Timer1
        ' 
        ' 
        ' Timer2
        ' 
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(125, 175)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 15)
        Label2.TabIndex = 10
        Label2.Text = "greeting"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(125, 126)
        Label3.Name = "Label3"
        Label3.Size = New Size(31, 15)
        Label3.TabIndex = 11
        Label3.Text = "time"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(tb2)
        Controls.Add(tb3)
        Controls.Add(h2)
        Controls.Add(h1)
        Controls.Add(v1)
        Controls.Add(tb1)
        Controls.Add(p1)
        Controls.Add(Label1)
        Controls.Add(h3)
        Controls.Add(Button1)
        Name = "Form1"
        Text = "Form1"
        CType(p1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents h3 As HScrollBar
    Friend WithEvents Label1 As Label
    Friend WithEvents p1 As PictureBox
    Friend WithEvents tb1 As TextBox
    Friend WithEvents v1 As VScrollBar
    Friend WithEvents h1 As HScrollBar
    Friend WithEvents h2 As HScrollBar
    Friend WithEvents tb3 As TextBox
    Friend WithEvents tb2 As TextBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Timer2 As Timer
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label

End Class
