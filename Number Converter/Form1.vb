Public Class Form1

    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Dim input As String = txtNumber.Text.Trim()
        Dim number As Integer

        Try
            number = Convert.ToInt32(input)
            lblResult.Text = "Converted number: " & number.ToString()
        Catch ex As FormatException
            lblResult.Text = "Invalid input. Please enter a valid number."
        Catch ex As Exception
            lblResult.Text = "An unexpected error occurred: " & ex.Message
        End Try
    End Sub

End Class
