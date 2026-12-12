Imports System.Console
Module Module1
    Dim r As Integer
    Sub Main()
        BackgroundColor = ConsoleColor.Black
        ForegroundColor = ConsoleColor.White
        Title = "Triangle pattern"
        Beep()
        Clear()
        Write("Enter number of rows: ")
        r = CInt(ReadLine())
        Dim i As Integer
        For i = 1 To r
            For j As Integer = 1 To i
                Write("*")
            Next
            WriteLine(" ")
        Next
        Read()
    End Sub
End Module
