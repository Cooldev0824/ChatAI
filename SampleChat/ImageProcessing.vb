Imports System.Runtime.CompilerServices
Imports SixLabors.ImageSharp
Imports SixLabors.ImageSharp.Formats.Jpeg
Imports SixLabors.ImageSharp.Processing

Public Module ImageProcessing

    <Extension>
    Public Function PrepareImageForModel(ImagePath As String, MaxSide As Integer) As String
        Using img = Image.Load(ImagePath)
            img.Mutate(Sub(pc)
                           Dim sizes = pc.GetCurrentSize()
                           Dim newSizes As New Size()

                           If sizes.Width > sizes.Height Then
                               If sizes.Width > MaxSide Then
                                   newSizes.Width = MaxSide
                                   newSizes.Height = 0
                               Else
                                   newSizes = sizes
                               End If
                           Else
                               If sizes.Height > MaxSide Then
                                   newSizes.Width = 0
                                   newSizes.Height = MaxSide
                               Else
                                   newSizes = sizes
                               End If
                           End If

                           pc.Resize(newSizes)
                       End Sub)

            Return img.ToBase64String(JpegFormat.Instance)
        End Using
    End Function

End Module
