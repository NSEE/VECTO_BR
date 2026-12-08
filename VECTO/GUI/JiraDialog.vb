Imports System.IO

Public Class JiraDialog
	Private Sub OK_Button_Click(sender As Object, e As EventArgs) Handles OK_Button.Click
		DialogResult = DialogResult.OK
		Close()
	End Sub

	Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
		Process.Start(New ProcessStartInfo("mailto:diogo.slepetys@maua.br") With {.UseShellExecute = True})
	End Sub

	Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
		Process.Start(New ProcessStartInfo("https://code.europa.eu/groups/vecto/-/wikis/home") With {.UseShellExecute = True})
	End Sub

	Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
		Process.Start(New ProcessStartInfo("https://github.com/NSEE/VECTO_BR/issues") With {.UseShellExecute = True})
	End Sub

	Private Sub JiraDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load

	End Sub

	Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

	End Sub

	Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

	End Sub

	Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
		Process.Start(New ProcessStartInfo("https://github.com/NSEE/VECTO_BR/issues") With {.UseShellExecute = True})
	End Sub

	Private Sub LinkLabel4_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
		Process.Start(New ProcessStartInfo("mailto:diogo.slepetys@maua.br") With {.UseShellExecute = True})
	End Sub
End Class
