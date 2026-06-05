Namespace Features.Home
    Public Class HomeViewModel
        Inherits ViewModelBase

        Private _welcome As String = "Bienvenue Samuel et Benoit !"
        Private _volume As Integer = 0
        Public ReadOnly Property TestClickCommand As RelayCommand
        
        Public Sub New()
            TestClickCommand = New RelayCommand(AddressOf OnTestClick)
        End Sub

        Public Property Welcome As String
            Get
                Return _welcome
            End Get
            Set(value As String)
                _welcome = value
                OnPropertyChanged()
            End Set
        End Property

        Public Property Volume As Integer
            Get
                Return _volume
            End Get
            Set(value As Integer)
                _volume = value
                OnPropertyChanged()
            End Set
        End Property

        Public Property Options As List(Of String) =
            New List(Of String) From {"Option A", "Option B", "Option C"}

        Private _selectedOption As String = "Option A"
        Public Property SelectedOption As String
            Get
                Return _selectedOption
            End Get
            Set(value As String)
                _selectedOption = value
                OnPropertyChanged()
            End Set
        End Property
        Private Sub OnTestClick()
            MessageBox.Show("Salut, ton bouton marche !", "Test")
        End Sub
    End Class
End Namespace
