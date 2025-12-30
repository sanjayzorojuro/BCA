Public Class Form1

    Dim ITEMNAME, ITEM As String
    Dim POSITION As Integer

    Public Function CHKITEM(ByVal ITEMNAME As String)
        Dim FOUND As String
        FOUND = False
        For Each ITEM In CB1.Items
            If ITEM = ITEMNAME Then
                FOUND = True

            End If


        Next
        Return FOUND




    End Function
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB1.SelectedIndexChanged

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles B3.Click
        ITEMNAME = InputBox("enter item anme to be search")
        If CHKITEM(ITEMNAME) Then
            MessageBox.Show("item is present in the combobox")
        Else
            MessageBox.Show("item is not present in the combobox")
        End If
    End Sub

    Private Sub B4_Click(sender As Object, e As EventArgs) Handles B4.Click
        CB1.Items.Clear()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        ITEMNAME = InputBox("enter a item to be inserted")
        If CHKITEM(ITEMNAME) Then
            MessageBox.Show("item already exixt")
        Else
            CB1.Items.Add(ITEMNAME)
            MessageBox.Show("item successfully added")



        End If



    End Sub

    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        ITEMNAME = InputBox("enter itme name to be deletd")
        If CHKITEM(ITEMNAME) Then
            CB1.Items.Remove(ITEMNAME)
            MessageBox.Show("item deletd")
        Else
            MessageBox.Show("item is notr present in the combo box")
        End If
    End Sub
End Class
