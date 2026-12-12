Imports System.Net.Http
Imports System.Text
Imports System.Web.Script.Serialization
Imports System.Runtime.InteropServices

Public Class Form1

    ' ================== P/Invoke للـ Placeholder ==================
    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
    End Function
    Private Const EM_SETCUEBANNER As Integer = &H1501

    ' ================== الحقول ==================
    Private _config As AppConfig
    Private messages As New List(Of Dictionary(Of String, String))

    Private Shared ReadOnly httpClient As New HttpClient() With {
        .Timeout = TimeSpan.FromSeconds(30)
    }

    ' ================== تحميل النموذج ==================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _config = AppConfig.Load()
        Lang.Current = _config.Language

        ApplyLanguage()

        ' رسالة النظام
        messages.Add(New Dictionary(Of String, String) From {
            {"role", "system"}, {"content", _config.SystemPrompt}
        })

        AppendChat(Lang.T("header"), Color.Red, True)
        AppendChat(Lang.T("config_loaded") & AppConfig.ConfigPath, Color.Gray, False)
        AppendChat(Lang.T("models_available") & String.Join(", ", _config.Models), Color.DarkGray, False)
        AppendChat(Lang.T("prompt_mode_label") & _config.PromptMode, Color.DarkGray, False)
        AppendChat(New String("-"c, 60), Color.DarkRed, False)

        txtInput.Focus()
    End Sub

    ' بعد ظهور النموذج
    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        SetPlaceholder()

        If String.IsNullOrWhiteSpace(_config.ApiKey) Then
            MessageBox.Show(Lang.T("invalid_key_msg") & AppConfig.ConfigPath,
                            Lang.T("invalid_key_title"), MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Using sf As New SettingsForm(_config)
                If sf.ShowDialog(Me) = DialogResult.OK Then
                    _config = AppConfig.Load()
                    Lang.Current = _config.Language
                    ApplyLanguage()

                    If messages.Count > 0 AndAlso messages(0)("role") = "system" Then
                        messages(0)("content") = _config.SystemPrompt
                    End If

                    AppendChat(Lang.T("settings_updated"), Color.Yellow, True)
                End If
            End Using
        End If
    End Sub

    ' ================== تطبيق اللغة — RightToLeft فقط، لا RightToLeftLayout ==================
    Private Sub ApplyLanguage()
        Me.Text = Lang.T("app_title")
        lblStatus.Text = Lang.T("header")
        btnSend.Text = Lang.T("send")
        btnSettings.Text = "⚙️ " & Lang.T("settings")

        Dim isAr As Boolean = Lang.IsArabic()
        Dim rtl As RightToLeft = If(isAr, RightToLeft.Yes, RightToLeft.No)

        ' ✅ RightToLeft آمن — فقط لا نلمس RightToLeftLayout
        rtbChat.RightToLeft = rtl
        txtInput.RightToLeft = rtl
        lblStatus.RightToLeft = rtl
        btnSend.RightToLeft = rtl
        btnSettings.RightToLeft = rtl

        ' محاذاة نص العنوان
        lblStatus.TextAlign = If(isAr, ContentAlignment.MiddleRight, ContentAlignment.MiddleCenter)

        SetPlaceholder()
    End Sub

    ' ================== Placeholder ==================
    Private Sub SetPlaceholder()
        Try
            If txtInput.IsHandleCreated Then
                SendMessage(txtInput.Handle, EM_SETCUEBANNER, IntPtr.Zero, Lang.T("input_placeholder"))
            End If
        Catch
        End Try
    End Sub

    ' ================== زر الإعدادات ==================
    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        Try
            If _config Is Nothing Then
                _config = AppConfig.Load()
            End If

            Using sf As New SettingsForm(_config)
                Dim result As DialogResult = sf.ShowDialog(Me)
                If result = DialogResult.OK Then
                    _config = AppConfig.Load()
                    Lang.Current = _config.Language
                    ApplyLanguage()

                    If messages.Count > 0 AndAlso messages(0)("role") = "system" Then
                        messages(0)("content") = _config.SystemPrompt
                    Else
                        messages.Insert(0, New Dictionary(Of String, String) From {
                            {"role", "system"}, {"content", _config.SystemPrompt}
                        })
                    End If

                    AppendChat(Lang.T("settings_updated"), Color.Yellow, True)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("btnSettings_Click error:" & Environment.NewLine & ex.ToString(),
                            "Debug", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ================== إرسال ==================
    Private Async Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        Await SendMessageAsync()
    End Sub

    Private Async Sub txtInput_KeyDown(sender As Object, e As KeyEventArgs) Handles txtInput.KeyDown
        If e.KeyCode = Keys.Enter AndAlso Not e.Shift Then
            e.SuppressKeyPress = True
            Await SendMessageAsync()
        End If
    End Sub

    Private Async Function SendMessageAsync() As Task
        Dim prompt As String = txtInput.Text.Trim()
        If String.IsNullOrEmpty(prompt) Then Return

        If String.IsNullOrWhiteSpace(_config.ApiKey) Then
            MessageBox.Show(Lang.T("no_api_key"), Lang.T("no_api_key_title"),
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        messages.Add(New Dictionary(Of String, String) From {
            {"role", "user"}, {"content", prompt}
        })

        AppendChat(Lang.T("you"), Color.Cyan, True)
        AppendChat(prompt, Color.White, False)

        txtInput.Clear()
        txtInput.Enabled = False
        btnSend.Enabled = False
        AppendChat(Lang.T("thinking"), Color.Yellow, False)

        Try
            Dim reply As String = Await GetCompletionAsync(messages)
            AppendChat(Lang.T("ai"), Color.Red, True)
            AppendChat(reply, Color.Lime, False)
            AppendChat(New String("-"c, 60), Color.DarkRed, False)
            messages.Add(New Dictionary(Of String, String) From {
                {"role", "assistant"}, {"content", reply}
            })
        Catch ex As Exception
            AppendChat(Lang.T("error") & ex.Message, Color.Red, False)
        Finally
            txtInput.Enabled = True
            btnSend.Enabled = True
            txtInput.Focus()
            SetPlaceholder()
        End Try
    End Function

    ' ================== استدعاء OpenRouter ==================
    Private Async Function GetCompletionAsync(msgs As List(Of Dictionary(Of String, String))) As Task(Of String)
        Dim lastError As String = ""
        Dim serializer As New JavaScriptSerializer()

        Dim modelsToTry As New List(Of String)()
        If _config.Models IsNot Nothing Then
            For Each m As String In _config.Models
                Dim clean As String = m.Trim()
                If clean <> "" Then modelsToTry.Add(clean)
            Next
        End If
        If modelsToTry.Count = 0 Then modelsToTry.Add("openrouter/free")

        For Each model As String In modelsToTry
            Try
                Dim requestBody As New Dictionary(Of Object, Object) From {
                    {"model", model}, {"messages", msgs}, {"temperature", 0.8}
                }
                Dim jsonBody As String = serializer.Serialize(requestBody)

                Using request As New HttpRequestMessage(HttpMethod.Post, _config.ApiUrl)
                    request.Headers.TryAddWithoutValidation("Authorization", "Bearer " & _config.ApiKey)
                    request.Headers.TryAddWithoutValidation("HTTP-Referer", "http://localhost:8501")
                    request.Headers.TryAddWithoutValidation("X-Title", "FraudGPT Final")
                    request.Content = New StringContent(jsonBody, Encoding.UTF8, "application/json")

                    Using response As HttpResponseMessage = Await httpClient.SendAsync(request)
                        Dim responseText As String = Await response.Content.ReadAsStringAsync()

                        If Not response.IsSuccessStatusCode Then
                            lastError = $"Model {model} failed ({CInt(response.StatusCode)}): {responseText}"
                            Continue For
                        End If

                        Dim root As Object = serializer.DeserializeObject(responseText)
                        Dim rootDict As Dictionary(Of String, Object) = TryCast(root, Dictionary(Of String, Object))
                        If rootDict Is Nothing Then
                            lastError = "Unexpected response (root not Dictionary)."
                            Continue For
                        End If

                        If Not rootDict.ContainsKey("choices") Then
                            lastError = "No choices: " & responseText
                            Continue For
                        End If

                        Dim choicesObj As Object = rootDict("choices")
                        If choicesObj Is Nothing Then
                            lastError = "choices is null."
                            Continue For
                        End If

                        Dim choicesList As IList = TryCast(choicesObj, IList)
                        If choicesList Is Nothing OrElse choicesList.Count = 0 Then
                            lastError = "choices not a list or empty."
                            Continue For
                        End If

                        Dim firstChoice As Dictionary(Of String, Object) = TryCast(choicesList(0), Dictionary(Of String, Object))
                        If firstChoice Is Nothing OrElse Not firstChoice.ContainsKey("message") Then
                            lastError = "choice[0] has no message."
                            Continue For
                        End If

                        Dim messageDict As Dictionary(Of String, Object) = TryCast(firstChoice("message"), Dictionary(Of String, Object))
                        If messageDict Is Nothing OrElse Not messageDict.ContainsKey("content") Then
                            lastError = "message has no content."
                            Continue For
                        End If

                        Dim content As String = CStr(messageDict("content"))
                        If content IsNot Nothing Then Return content

                        lastError = "content empty."
                    End Using
                End Using
            Catch ex As Exception
                lastError = ex.Message
            End Try
        Next

        Return Lang.T("total_fail") & Environment.NewLine & Environment.NewLine &
               Lang.T("last_error") & Environment.NewLine & lastError
    End Function

    Private Sub AppendChat(text As String, color As Color, bold As Boolean)
        rtbChat.SelectionStart = rtbChat.TextLength
        rtbChat.SelectionLength = 0
        rtbChat.SelectionColor = color
        rtbChat.SelectionFont = New Font(rtbChat.Font, If(bold, FontStyle.Bold, FontStyle.Regular))
        rtbChat.AppendText(text & Environment.NewLine)
        rtbChat.ScrollToCaret()
    End Sub

End Class