Imports System.Runtime.Serialization

Public Class Form1

    Dim pic() As String = {"C:\C#\p1", "C:\C#\p2", "C:\C#\p3", "C:\C#\p4", "C:\C#\p5"}
    Dim i As Integer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Timer1.Start()
        Timer2.Start()
        Me.tb1.Text = Now.Date()

        If Now.Hour < 12 Then
            Me.tb3.Text = "good morning"
        ElseIf Now.Hour < 16 Then
            Me.tb3.Text = "good afternoon"
        Else
            Me.tb3.Text = "good evening"

        End If


    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles tb1.TextChanged

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.tb2.Text = Now.ToLongTimeString
        Me.tb1.Text = Now.ToLongDateString

    End Sub

    Private Sub h3_Scroll(sender As Object, e As ScrollEventArgs) Handles h3.Scroll, h1.Scroll, h2.Scroll
        tb3.BackColor = Color.FromArgb(h1.Value, h2.Value, h3.Value)


    End Sub

    Private Sub v1_Scroll(sender As Object, e As ScrollEventArgs) Handles v1.Scroll
        Dim s As Integer
        s = Me.v1.Value
        Me.tb3.Height = s * 10
        Me.tb3.Width = s * 10
        Me.tb3.Font = New Font("", s, FontStyle.Bold)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer1.Stop()
        Timer2.Stop()

    End Sub

    Private Sub p1_Click(sender As Object, e As EventArgs) Handles p1.Click

    End Sub
End Class