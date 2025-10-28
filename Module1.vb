Module DayCaseModule

    Sub Main()
        Dim day As String

        day = InputBox$("Please enter the day of the week; Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, or Sunday")

        Select Case day
            Case "Monday"
                Console.WriteLine("It's only the beginning. You got this!")
            Case "Tuesday"
                Console.WriteLine("It's taco Tuesday! Hooray!")
            Case "Wednesday"
                Console.WriteLine("It's hump day! Almost there!")
            Case "Thursday"
                Console.WriteLine("Who says you can't have tacos two days a week? Taco Thursday!")
            Case "Friday"
                Console.WriteLine("It's Friday! TGIF! Get ready for the weekend!")
            Case "Saturday"
                Console.WriteLine("It's super Saturday! Have fun!")
            Case "Sunday"
                Console.WriteLine("It's Sunday, better rest up for the week!")
            Case Else
                Console.WriteLine("Better look at a calendar!")
        End Select
        Console.WriteLine("Press any key to quit.")
        Console.ReadLine()
    End Sub

End Module
