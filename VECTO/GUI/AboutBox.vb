' Copyright 2017 European Union.
' Licensed under the EUPL (the 'Licence');
'
' * You may not use this work except in compliance with the Licence.
' * You may obtain a copy of the Licence at: http://ec.europa.eu/idabc/eupl
' * Unless required by applicable law or agreed to in writing,
'   software distributed under the Licence is distributed on an "AS IS" basis,
'   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
'
' See the LICENSE.txt for the specific language governing permissions and limitations.
Imports TUGraz.VectoCore.Utils

''' <summary>
''' About Dialog. Shows Licence and contact/support information
''' </summary>
Public Class AboutBox
	Private Sub F10_AboutBox_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		' Base VECTO version (Version in Directory.Build.props), shown for traceability
		Dim fv = FileVersionInfo.GetVersionInfo(Reflection.Assembly.GetExecutingAssembly().Location)
		Dim baseVers = fv.FileMajorPart & "." & fv.FileMinorPart & "." & fv.FileBuildPart
		LabelBRBase.Text = "Based on the European VECTO version " & baseVers
#If NET47_OR_GREATER Or NET5_0_OR_GREATER Then
		Text = "VECTO_BR_" & VECTOBRvers & " (based on VECTO " & baseVers & ") / " & Runtime.InteropServices.RuntimeInformation.FrameworkDescription
#Else
		Text = "VECTO_BR_" & VECTOBRvers & " (based on VECTO " & baseVers & ") / .NET Framework " & If(Environment.Version.Revision < 42000, "4.5", "4.6")
#End If
	End Sub

	Private Sub LinkLabel1_LinkClicked_1(sender As Object, e As LinkLabelLinkClickedEventArgs) _
		Handles LinkLabel1.LinkClicked
		Process.Start(New ProcessStartInfo("mailto:jrc-vecto@ec.europa.eu") With {.UseShellExecute = True})
	End Sub

	Private Sub LinkLabelBR_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) _
		Handles LinkLabelBR.LinkClicked
		Process.Start(New ProcessStartInfo("mailto:clayton@maua.br") With {.UseShellExecute = True})
	End Sub

	Private Sub PictureBoxJRC_Click(sender As Object, e As EventArgs) Handles PictureBoxJRC.Click
		Process.Start(New ProcessStartInfo("http://ec.europa.eu/dgs/jrc/index.cfm") With {.UseShellExecute = True})
	End Sub
	
	Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) _
		Handles LinkLabel2.LinkClicked
		Process.Start(New ProcessStartInfo("https://joinup.ec.europa.eu/community/eupl/og_page/eupl") With {.UseShellExecute = True})
	End Sub

	Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

	End Sub
End Class
