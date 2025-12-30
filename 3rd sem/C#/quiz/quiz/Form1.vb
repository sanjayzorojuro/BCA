Public Class Form1
    Dim q(5) As quizquestion
    Dim rightans As Integer
    Dim currentquestion As Integer
    Dim score As Integer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        q(0) = New quizquestion
        q(0).question = "1.1+1"
        q(0).ans1 = "1"
        q(0).ans2 = "2"
        q(0).ans3 = "3"
        q(0).ans4 = "4"
        q(0).correctansno = 2


    End Sub
  Label1.Text = q(0).question
        r1.Text = q(0).ans1
        r2.Text = q(0).ans2
        r3.Text = q(0).ans3
        r4.Text = q(0).ans4
    Private Sub gb1_Enter(sender As Object, e As EventArgs) Handles gb1.Enter

    End Sub
End Class
