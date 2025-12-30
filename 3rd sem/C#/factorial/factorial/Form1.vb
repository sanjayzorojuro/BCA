Public Class Form1

    Dim FACT, I, N


    Private Sub TB2_TextChanged(sender As Object, e As EventArgs) Handles TB2.TextChanged

    End Sub

    Private Sub TB1_TextChanged(sender As Object, e As EventArgs) Handles TB1.TextChanged

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        If TB1.Text = " " Then
            MessageBox.Show("PLEASE ENTER And NUMBER")
        ElseIf IsNumeric(TB1.Text) = False Then
            MessageBox.Show("ENTER ONLY NUMMBERS")
        ElseIf TB1.Text < 0 Then
            MessageBox.Show("ENETR ONLY POSITIVE NUMBER")
        Else
            N = Val(TB1.Text)
            FACT = 1
            For I = 1 To N
                FACT = FACT * I

            Next
            TB2.Text = Visible
            TB2.Text = FACT

        End If
    End Sub
End Class
