Imports System
Imports System.Net
Imports System.Text

Module Program
    Sub Main(args As String())

        Console.WriteLine("Enter a string of faces containing only the following characters: '(' ')' ':' ")

        Console.WriteLine("And I'll output the happpyness of the faces!")

        Do Until False = True

            Console.WriteLine()

            Dim StInPut As String = Console.ReadLine

            Dim HappinessOfFaces As Integer = happinessNumber(StInPut)

            If HappinessOfFaces > 0 Then
                Console.WriteLine("Your happiness number is +" & HappinessOfFaces & " happy!!! :D")
            ElseIf HappinessOfFaces < 0 Then
                Console.WriteLine("Your happiness number is " & HappinessOfFaces & " sad. :(")
            Else
                Console.WriteLine("Your happiness number is " & HappinessOfFaces & " nutral! :|")
            End If

        Loop

    End Sub

    Function happinessNumber(StFaces As String)

        Dim count As Integer = 1
        Dim HappinessOutPut As Integer

        Do Until count = StFaces.Count

            Select Case (StFaces(count - 1) & StFaces(count))
                Case ":)"
                    HappinessOutPut += 1
                Case "(:"
                    HappinessOutPut += 1
                Case ":("
                    HappinessOutPut -= 1
                Case "):"
                    HappinessOutPut -= 1
            End Select

            count += 1

        Loop

        Return HappinessOutPut

    End Function


End Module
