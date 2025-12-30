Public Class Form1
    Dim opr As String
    Dim num As Integer
    Dim result As Integer
    Dim dot As Integer = 0
    Dim choice As String = ""

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles bdot.Click, b1.Click, b2.Click, b3.Click, b4.Click, b5.Click, b6.Click, b7.Click, b8.Click, b9.Click
        If dot = 1 And sender.text = "." Then
            MessageBox.Show("only omce")
            Exit Sub
        ElseIf sender.text = "." Then
            dot = dot + 1

        End If
        Me.TextBox1.Text = Me.TextBox1.Text & sender.text


    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles bplus.Click
        dot = 0
        If TextBox1.Text = "" Then
            If sender.Text = "." Then
                TextBox1.Text = "."

            End If


        End If

        opr = sender.text
        num = TextBox1.Text
        TextBox1.Clear()

    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles bcal.Click
        Try
            Select Case (opr)
                Case "+"
                    result = num + Val(TextBox1.Text)
                Case "-"
                    result = num - Val(TextBox1.Text)
                Case "*"
                    result = num * Val(TextBox1.Text)
                Case "/"
                    result = num / Val(TextBox1.Text)
            End Select
            TextBox1.Text = result
            dot = 0
            choice = ""






        Catch ex As Exception
            MessageBox.Show("divided by zero")







        End Try
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        TextBox1.Text = ""
        dot = 0
        choice = ""
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        dot = 0
        If TextBox1.Text = "" Then
            If sender.Text = "." Then
                TextBox1.Text = "."

            End If


        End If

        opr = sender.text
        num = TextBox1.Text
        TextBox1.Clear()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        dot = 0
        If TextBox1.Text = "" Then
            If sender.Text = "." Then
                TextBox1.Text = "."

            End If


        End If

        opr = sender.text
        num = TextBox1.Text
        TextBox1.Clear()
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        dot = 0
        If TextBox1.Text = "" Then
            If sender.Text = "." Then
                TextBox1.Text = "."

            End If


        End If

        opr = sender.text
        num = TextBox1.Text
        TextBox1.Clear()
    End Sub
End Class
