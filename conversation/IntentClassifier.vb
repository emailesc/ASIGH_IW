Imports ASIGH_IW.Conversation
' ASIGH_IW.Conversation - IntentClassifier.vb
Namespace Conversation
    Public Class IntentClassifier
        Public Function ClassifyIntent(userQuestion As String) As IntentClassification
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class IntentClassification
        Public Property Type As String
        Public Property Confidence As Double
    End Class
End Namespace
