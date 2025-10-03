'Andrew Stein
'9/14/2022
'The purpose of this program is to have the user input their name and the program will change the order of their first middle and last name. 
Option Strict On
Public Class Form1
    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Try
            Dim strInputofname As String
            Dim strTotalString As String
            Dim strFirstName As String
            Dim strMiddleName As String
            Dim strLastName As String

            Dim intFirstspace As Integer
            Dim intSecondspace As Integer
            Dim intlength As Integer

            strInputofname = txtInputofname.Text
            strTotalString = strInputofname.Trim
            intlength = strTotalString.Length

            intFirstspace = strTotalString.IndexOf(" ")
            intSecondspace = strTotalString.LastIndexOf(" ")

            strFirstName = strTotalString.Substring(0, intFirstspace)
            strMiddleName = strTotalString.Substring(intFirstspace, intSecondspace - intFirstspace)
            strLastName = strTotalString.Substring(intSecondspace, intlength - intSecondspace)

            lblOutputresult.Text = ("Your name reformated is " & strLastName.ToUpper.ToString & ", " & strFirstName.ToUpper.ToString & "," & strMiddleName.ToUpper.ToString)

        Catch Exception As OverflowException
            MsgBox("something has gone wrong with the program, please make sure your numbers aren't to large")
        Catch Exception As FormatException
            MsgBox("something has gone wrong with the program, please make sure your data is valid")
        Catch Exception As SystemException
            MsgBox("something has gone wrong with the program")
        End Try
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        txtInputofname.Clear()
    End Sub
End Class
'Input
'Andrew Howard Stein
'
'Output
'Stein, Andrew, Howard
'
