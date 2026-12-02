Option Strict Off
Option Explicit On

Friend Module ArrayUtilities
    Public Function CloneArray(source As Array) As Array
        Return CType(source.Clone(), Array)
    End Function
End Module
