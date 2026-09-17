Imports Microsoft.Extensions.Logging
Imports Serilog
Imports Serilog.Extensions.Logging
Imports neXn.X56.DirectOutput

Public Class Form1
    Dim _logger As Microsoft.Extensions.Logging.ILogger
    Dim x56wrapper As X56Device

    Private Sub SetupLogger()
        Log.Logger = New LoggerConfiguration() _
            .MinimumLevel.Debug() _
            .WriteTo.Debug() _
            .CreateLogger()

        _logger = New SerilogLoggerProvider().CreateLogger("X56Wrapper")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupLogger()

        x56wrapper = New X56Device(_logger)

        Dim dcvs As Array
        dcvs = [Enum].GetValues(Of DeviceSelection)()

        For Each d In dcvs
            cmbDevices.Items.Add(d.ToString())
        Next

        If cmbDevices.Items.Count > 2 Then
            cmbDevices.SelectedIndex = 2
        Else
            cmbDevices.SelectedIndex = 0
        End If

        Try
            x56wrapper.Open()
        Catch ex As Exception
            _logger.LogError(ex, "Error occurred while opening X56 wrapper")
        End Try
    End Sub
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Try
            x56wrapper.Close()
        Catch ex As Exception
            _logger.LogError(ex, "Error occurred while closing X56 wrapper")
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Enabled = False
        For Each grb In Me.Controls.OfType(Of GroupBox)
            grb.Enabled = False
        Next

        Dim d As DeviceSelection = cmbDevices.SelectedIndex
        Dim g As Short = nudGreen.Value
        Dim r As Short = nudRed.Value
        Dim b As Short = nudBlue.Value
        Dim brightness As Short = TrackBar1.Value * 10

        Task.Run(Sub()
                     Try
                         x56wrapper.SetLed(d, r, g, b, brightness)
                     Catch ex As Exception
                         _logger.LogError(ex, "Error occurred while setting LED values")
                     Finally
                         Me.Invoke(Sub()
                                       Button1.Enabled = True
                                       For Each grb In Me.Controls.OfType(Of GroupBox)
                                           grb.Enabled = True
                                       Next
                                   End Sub)
                     End Try
                 End Sub)
    End Sub

    Private Sub TrackBar1_Scroll(sender As Object, e As EventArgs) Handles TrackBar1.Scroll
        Label4.Text = TrackBar1.Value * 10 & "%"
    End Sub
End Class
