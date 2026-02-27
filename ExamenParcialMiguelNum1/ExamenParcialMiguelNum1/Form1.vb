Public Class Form1
    Dim Numero1, Numero2 As Double
    Dim Promedio As Double

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Numero1 = Val(Num1.Text)
        Numero2 = Val(Num2.Text)
        Promedio = (Numero1 + Numero2) / 2

        Prom.Text = Promedio.ToString
    End Sub



End Class
