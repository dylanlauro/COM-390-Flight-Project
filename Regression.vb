' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Imports System.Data

Module Regression
    Public a, b1, b2 As Double
    Public n As Integer

    Public Function Recalculate(data As DataTable) As Boolean
        Dim count As Integer = data.Rows.Count
        If count < 3 Then Return False

        Dim X1(count - 1), X2(count - 1), Y(count - 1) As Double
        For i As Integer = 0 To count - 1
            X1(i) = Convert.ToDouble(data.Rows(i)("X1"))
            X2(i) = Convert.ToDouble(data.Rows(i)("X2"))
            Y(i) = Convert.ToDouble(data.Rows(i)("Y"))
        Next

        Dim sumY As Double = CalcSum(Y)
        Dim sumX1 As Double = CalcSum(X1)
        Dim sumX2 As Double = CalcSum(X2)

        Dim avgY As Double = CalcMean(sumY, count)
        Dim avgX1 As Double = CalcMean(sumX1, count)
        Dim avgX2 As Double = CalcMean(sumX2, count)

        Dim ssX1 As Double = CalcSumOfSquares(X1) - (Math.Pow(sumX1, 2) / count)
        Dim ssX2 As Double = CalcSumOfSquares(X2) - (Math.Pow(sumX2, 2) / count)
        Dim spX1Y As Double = CalcSumOfVar(Y, X1) - ((sumX1 * sumY) / count)
        Dim spX2Y As Double = CalcSumOfVar(Y, X2) - ((sumX2 * sumY) / count)
        Dim spX1X2 As Double = CalcSumOfVar(X1, X2) - ((sumX1 * sumX2) / count)

        Dim denominator As Double = ssX1 * ssX2 - spX1X2 * spX1X2
        If Math.Abs(denominator) < 0.000000001 Then Return False

        b1 = (ssX2 * spX1Y - spX1X2 * spX2Y) / denominator
        b2 = (ssX1 * spX2Y - spX1X2 * spX1Y) / denominator
        a = avgY - b1 * avgX1 - b2 * avgX2
        n = count
        Return True
    End Function

    Public Function Predict(x1 As Double, x2 As Double) As Double
        Return a + b1 * x1 + b2 * x2
    End Function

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
