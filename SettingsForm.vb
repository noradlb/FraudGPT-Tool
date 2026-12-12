Public Class SettingsForm
    Private _config As AppConfig
    Private _tempLanguage As String = "ar"
    Private _isLoading As Boolean = True

    Public Sub New(cfg As AppConfig)
        InitializeComponent()
        _config = cfg
        _tempLanguage = cfg.Language
        Lang.Current = cfg.Language
        ' ❌ لا نضبط RightToLeftLayout إطلاقاً
    End Sub

    Private Sub SettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            _isLoading = True

            ' 1) عناصر اللغة
            cmbLanguage.Items.Clear()
            cmbLanguage.Items.Add(Lang.Translations("ar")("lang_ar"))
            cmbLanguage.Items.Add(Lang.Translations("en")("lang_en"))
            cmbLanguage.SelectedIndex = If(_tempLanguage = "en", 1, 0)

            ' 2) عناصر الوضع
            cmbPromptMode.Items.Clear()
            cmbPromptMode.Items.Add(Lang.T("prompt_cyber"))
            cmbPromptMode.Items.Add(Lang.T("prompt_fictional"))
            cmbPromptMode.SelectedIndex = If(_config.PromptMode = "fictional", 1, 0)

            ' 3) تعبئة الحقول
            txtApiKey.Text = _config.ApiKey
            txtApiUrl.Text = _config.ApiUrl
            txtModels.Text = String.Join(Environment.NewLine, _config.Models)

            ' 4) النصوص والاتجاه
            ApplyLanguageTexts()

        Catch ex As Exception
            MessageBox.Show("SettingsForm_Load error:" & Environment.NewLine & ex.ToString(),
                            "Debug", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isLoading = False
        End Try
    End Sub

    Private Sub ApplyLanguageTexts()
        Me.Text = Lang.T("settings_title")
        lblKey.Text = Lang.T("lbl_api_key")
        lblUrl.Text = Lang.T("lbl_api_url")
        lblModels.Text = Lang.T("lbl_models")
        lblPromptMode.Text = Lang.T("lbl_prompt_mode")
        lblLanguage.Text = Lang.T("lbl_language")
        lblPromptHint.Text = Lang.T("prompt_hint")
        btnSave.Text = Lang.T("save")
        btnCancel.Text = Lang.T("cancel")
        btnReset.Text = Lang.T("reset_default")

        Dim isAr As Boolean = Lang.IsArabic()
        Dim rtl As RightToLeft = If(isAr, RightToLeft.Yes, RightToLeft.No)
        ' ✅ RightToLeft على العناصر فقط
        For Each ctrl As Control In Me.Controls
            ctrl.RightToLeft = rtl
        Next
    End Sub

    Private Sub cmbLanguage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLanguage.SelectedIndexChanged
        If _isLoading Then Return

        _tempLanguage = If(cmbLanguage.SelectedIndex = 1, "en", "ar")
        Lang.Current = _tempLanguage

        _isLoading = True
        Try
            Dim idxPrompt As Integer = cmbPromptMode.SelectedIndex
            If idxPrompt < 0 Then idxPrompt = 0

            cmbPromptMode.Items.Clear()
            cmbPromptMode.Items.Add(Lang.T("prompt_cyber"))
            cmbPromptMode.Items.Add(Lang.T("prompt_fictional"))
            cmbPromptMode.SelectedIndex = idxPrompt

            cmbLanguage.Items.Clear()
            cmbLanguage.Items.Add(Lang.Translations("ar")("lang_ar"))
            cmbLanguage.Items.Add(Lang.Translations("en")("lang_en"))
            cmbLanguage.SelectedIndex = If(_tempLanguage = "en", 1, 0)

            ApplyLanguageTexts()
        Finally
            _isLoading = False
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        _config.ApiKey = txtApiKey.Text.Trim()
        _config.ApiUrl = txtApiUrl.Text.Trim()

        _config.Models = New List(Of String)()
        For Each line As String In txtModels.Text.Split(New String() {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
            If line.Trim() <> "" Then _config.Models.Add(line.Trim())
        Next

        Dim mode As String = "cyber"
        If cmbPromptMode.SelectedIndex = 1 Then mode = "fictional"
        _config.PromptMode = mode
        _config.Language = _tempLanguage

        ' ✅ نمرّر اللغة الجديدة لاختيار النص المناسب
        _config.SystemPrompt = AppConfig.GetPromptByMode(mode, _tempLanguage)

        Try
            _config.Save()
            MessageBox.Show(Lang.T("saved_ok"), Lang.T("saved_ok_title"),
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(Lang.T("save_fail") & ex.Message, Lang.T("error_title"),
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Dim def As AppConfig = AppConfig.DefaultConfig()
        txtApiKey.Text = def.ApiKey
        txtApiUrl.Text = def.ApiUrl
        txtModels.Text = String.Join(Environment.NewLine, def.Models)
        _tempLanguage = def.Language
        Lang.Current = def.Language

        _isLoading = True
        Try
            cmbLanguage.SelectedIndex = If(def.Language = "en", 1, 0)
            cmbPromptMode.SelectedIndex = 0
            ApplyLanguageTexts()
        Finally
            _isLoading = False
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class