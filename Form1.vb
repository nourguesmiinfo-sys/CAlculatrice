Public Class Form1
    ' les variables globales
    Dim a As Double ' pour stocker les operandes
    Dim b As Double ' pour stocker les operandes nb: on peut utiliser aussi decimal au lieu de double mais double est plus courant 
    Dim c As String ' pour stocker l opération + - * /
    'les boutons des chiffres :
    Private Sub zero_Click(sender As Object, e As EventArgs) Handles zero.Click
        TextBox1.Text = TextBox1.Text + "0"
    End Sub

    Private Sub one_Click(sender As Object, e As EventArgs) Handles one.Click
        TextBox1.Text = TextBox1.Text + "1"
    End Sub

    Private Sub tow_Click(sender As Object, e As EventArgs) Handles tow.Click
        TextBox1.Text = TextBox1.Text + "2"
    End Sub

    Private Sub Three_Click(sender As Object, e As EventArgs) Handles Three.Click
        TextBox1.Text = TextBox1.Text + "3"
    End Sub

    Private Sub Four_Click(sender As Object, e As EventArgs) Handles Four.Click
        TextBox1.Text = TextBox1.Text + "4"
    End Sub

    Private Sub Five_Click(sender As Object, e As EventArgs) Handles Five.Click
        TextBox1.Text = TextBox1.Text + "5"
    End Sub

    Private Sub Six_Click(sender As Object, e As EventArgs) Handles Six.Click
        TextBox1.Text = TextBox1.Text + "6"
    End Sub

    Private Sub Seven_Click(sender As Object, e As EventArgs) Handles Seven.Click
        TextBox1.Text = TextBox1.Text + "7"
    End Sub

    Private Sub Eight_Click(sender As Object, e As EventArgs) Handles Eight.Click
        TextBox1.Text = TextBox1.Text + "8"
    End Sub

    Private Sub Nine_Click(sender As Object, e As EventArgs) Handles Nine.Click
        TextBox1.Text = TextBox1.Text + "9"
    End Sub
    'clear button
    Private Sub effacer_Click(sender As Object, e As EventArgs) Handles effacer.Click
        TextBox1.Text = ""        ' Clears the textbox
    End Sub
    'les  button + - * / :

    Private Sub plus_Click(sender As Object, e As EventArgs) Handles plus.Click
        a = Val(TextBox1.Text) ' Store the first operand
        TextBox1.Text = "" ' Clear the textbox for the next input tres important !!
        c = "+" ' Store the operation

    End Sub

    Private Sub moin_Click(sender As Object, e As EventArgs) Handles moin.Click
        a = Val(TextBox1.Text)
        TextBox1.Text = ""
        c = "-"
    End Sub

    Private Sub multipl_Click(sender As Object, e As EventArgs) Handles multipl.Click
        a = Val(TextBox1.Text)
        TextBox1.Text = ""
        c = "*"
    End Sub

    Private Sub div_Click(sender As Object, e As EventArgs) Handles div.Click
        a = Val(TextBox1.Text)
        TextBox1.Text = ""
        c = "/"
    End Sub
    'le button egale :
    Private Sub egale_Click(sender As Object, e As EventArgs) Handles egale.Click
        b = Val(TextBox1.Text) ' Store the second operand
        TextBox1.Text = "" ' Clear the textbox for the result
        ' Perform the operation based on the stored operator
        Select Case c
            Case "+"
                TextBox1.Text = a + b
            Case "-"
                TextBox1.Text = a - b
            Case "*"
                TextBox1.Text = a * b
            Case "/"
                If b <> 0 Then
                    TextBox1.Text = a / b
                Else
                    TextBox1.Text = "Error: Div by 0"
                End If
        End Select
        ' you can do it with if ... else also but select case is better here 
    End Sub


    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        TextBox1.Text = TextBox1.Text & "." ' Append a decimal point to the textbox
    End Sub
    'le button sortir(out)
    Private Sub out_Click(sender As Object, e As EventArgs) Handles out.Click
        Me.Close() ' Close the application

    End Sub

    'le button plusminus ex :   (50 -> -50)


    Private Sub plusminus_Click_1(sender As Object, e As EventArgs) Handles plusminus.Click
        If TextBox1.Text <> "" Then ' taked ino  the textbox is not empty
            Dim currentValue As Double = Val(TextBox1.Text) ' Convert the textbox value to a number for manipulation
            currentValue = -currentValue ' Negate the current value 
            TextBox1.Text = currentValue.ToString() ' Update the textbox with the negated value
        End If
    End Sub
    'le button backspace (delete the last character) matrasilkch tfas5 il kol ou t3awed tkteb plus pratique que clear


    Private Sub backspace_Click_1(sender As Object, e As EventArgs) Handles backspace.Click
        If TextBox1.Text.Length > 0 Then ' taked  ino  there is text to remove mich 7aja fergha
            TextBox1.Text = TextBox1.Text.Substring(0, TextBox1.Text.Length - 1) ' Remove the last character (backspace functionality) jbtha mil gogle hevi hh
        End If

    End Sub

    'le button pourcentage
    Private Sub pourcentage_Click(sender As Object, e As EventArgs) Handles pourcentage.Click
        If TextBox1.Text <> "" Then ' taked ino  the textbox is not empty
            Dim currentValue As Double = Val(TextBox1.Text) ' Convert the textbox value to a number for becase the textbox value is string 
            currentValue = currentValue / 100 ' Calculate the percentage
            TextBox1.Text = currentValue.ToString() ' Update the textbox with the percentage value
        End If

    End Sub
    'le button racine carree  

    Private Sub racinecarre_Click_1(sender As Object, e As EventArgs) Handles racinecarre.Click
        If TextBox1.Text <> "" Then ' taked ino  the textbox is not empty
            Dim currentValue As Double = Val(TextBox1.Text) ' Convert the textbox value to a number for manipulation
            If currentValue >= 0 Then ' Check if the value is non-negative 5tr il racine carree ma tnajmch tkoun negatif !
                currentValue = Math.Sqrt(currentValue)
                TextBox1.Text = currentValue.ToString()
            Else
                TextBox1.Text = "Error: Negativ  Root you can't do the racin "
            End If
        End If
    End Sub
    'le button puissance 2
    Private Sub puis2_Click(sender As Object, e As EventArgs) Handles puis2.Click
        If TextBox1.Text <> "" Then ' taked ino  the textbox is not empty
            Dim currentValue As Double = Val(TextBox1.Text) ' Convert the textbox value to a number for manipulation
            currentValue = Math.Pow(currentValue, 2) ' Calculate the  square fonction par defaut c est 2 !
            TextBox1.Text = currentValue.ToString() ' Update the textbox with the squared value
        End If
        'le button puissance 3

    End Sub

    Private Sub puis3_Click(sender As Object, e As EventArgs) Handles puis3.Click
        If TextBox1.Text <> "" Then ' taked ino  the textbox is not empty
            Dim currentValue As Double = Val(TextBox1.Text) ' Convert the textbox value to a number for manipulation
            currentValue = Math.Pow(currentValue, 3) ' Calculate the cube fonction par defaut c est 3 !
            TextBox1.Text = currentValue.ToString() ' Update the textbox with the cubed value
            End

        End If
    End Sub





    'remarque :dans les propriétés du textbox redeon le read only a true pour empecher l utilisateur de taper directement 


End Class
