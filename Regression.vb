' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Module Regression
    Dim sumx1_2, sumx2_2 As Double
    Dim sumx1y, sumx2y, sumx1x2 As Double
    Public a, b1, b2 As Double
    Public n As Integer

    Public Sub Calculate(data As DataTable)
        n = data.Rows.Count
        Dim X1(n - 1), X2(n - 1), Y(n - 1) As Double
        For i As Integer = 0 To n - 1
            X1(i) = Convert.ToDouble(data.Rows(i)("X1"))
            X2(i) = Convert.ToDouble(data.Rows(i)("X2"))
            Y(i) = Convert.ToDouble(data.Rows(i)("Y"))
        Next

        Dim avgY, avgX1, avgX2 As Double
        Dim sumY, sumX1, sumX2 As Double
        Dim sumSQX1, sumSQX2 As Double
        Dim sumYX1, sumYX2, sumX1X2 As Double

        sumY = CalcSum(Y)
        avgY = CalcMean(sumY, n)

        sumX1 = CalcSum(X1)
        avgX1 = CalcMean(sumX1, n)

        sumX2 = CalcSum(X2)
        avgX2 = CalcMean(sumX2, n)

        sumSQX1 = CalcSumOfSquares(X1)
        sumSQX2 = CalcSumOfSquares(X2)

        sumYX1 = CalcSumOfVar(Y, X1)
        sumYX2 = CalcSumOfVar(Y, X2)
        sumX1X2 = CalcSumOfVar(X1, X2)

        sumx1_2 = sumSQX1 - (Math.Pow(sumX1, 2) / n)
        sumx2_2 = sumSQX2 - (Math.Pow(sumX2, 2) / n)

        sumx1y = sumYX1 - ((sumX1 * sumY) / n)
        sumx2y = sumYX2 - ((sumX2 * sumY) / n)
        Regression.sumx1x2 = sumX1X2 - ((sumX1 * sumX2) / n)

        b1 = (sumx2_2 * sumx1y - Regression.sumx1x2 * sumx2y) / (sumx1_2 * sumx2_2 - Regression.sumx1x2 * Regression.sumx1x2)
        b2 = (sumx1_2 * sumx2y - Regression.sumx1x2 * sumx1y) / (sumx1_2 * sumx2_2 - Regression.sumx1x2 * Regression.sumx1x2)

        a = avgY - b1 * avgX1 - b2 * avgX2
    End Sub

    Public Function CalcMean(sum As Double, N As Integer) As Double
        Dim avg As Double = 0
        avg = sum / N
        Return avg
    End Function

    Public Function CalcSum(array() As Double) As Double
        Dim sum As Double = 0
        For i As Integer = 0 To array.Length - 1
            sum = sum + array(i)
        Next
        Return sum
    End Function

    Public Function CalcSumOfSquares(array() As Double) As Double
        Dim sum As Double = 0
        For i As Integer = 0 To array.Length - 1
            sum = sum + (Math.Pow(array(i), 2))
        Next
        Return sum
    End Function

    Public Function CalcSumOfVar(array1() As Double, array2() As Double) As Double
        Dim sum As Double = 0
        For i As Integer = 0 To array1.Length - 1
            sum = sum + (array1(i) * array2(i))
        Next
        Return sum
    End Function
End Module
