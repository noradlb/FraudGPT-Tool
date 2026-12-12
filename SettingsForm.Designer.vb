<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SettingsForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblKey = New System.Windows.Forms.Label()
        Me.txtApiKey = New System.Windows.Forms.TextBox()
        Me.lblUrl = New System.Windows.Forms.Label()
        Me.txtApiUrl = New System.Windows.Forms.TextBox()
        Me.lblModels = New System.Windows.Forms.Label()
        Me.txtModels = New System.Windows.Forms.TextBox()
        Me.lblPromptMode = New System.Windows.Forms.Label()
        Me.cmbPromptMode = New System.Windows.Forms.ComboBox()
        Me.lblPromptHint = New System.Windows.Forms.Label()
        Me.lblLanguage = New System.Windows.Forms.Label()
        Me.cmbLanguage = New System.Windows.Forms.ComboBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblKey
        '
        Me.lblKey.AutoSize = True
        Me.lblKey.Location = New System.Drawing.Point(15, 15)
        Me.lblKey.Name = "lblKey"
        Me.lblKey.Size = New System.Drawing.Size(50, 15)
        Me.lblKey.TabIndex = 0
        Me.lblKey.Text = "API Key:"
        '
        'txtApiKey
        '
        Me.txtApiKey.Location = New System.Drawing.Point(150, 12)
        Me.txtApiKey.Name = "txtApiKey"
        Me.txtApiKey.Size = New System.Drawing.Size(530, 23)
        Me.txtApiKey.TabIndex = 1
        Me.txtApiKey.UseSystemPasswordChar = True
        '
        'lblUrl
        '
        Me.lblUrl.AutoSize = True
        Me.lblUrl.Location = New System.Drawing.Point(15, 50)
        Me.lblUrl.Name = "lblUrl"
        Me.lblUrl.Size = New System.Drawing.Size(52, 15)
        Me.lblUrl.TabIndex = 2
        Me.lblUrl.Text = "API URL:"
        '
        'txtApiUrl
        '
        Me.txtApiUrl.Location = New System.Drawing.Point(150, 47)
        Me.txtApiUrl.Name = "txtApiUrl"
        Me.txtApiUrl.Size = New System.Drawing.Size(530, 23)
        Me.txtApiUrl.TabIndex = 3
        '
        'lblModels
        '
        Me.lblModels.AutoSize = True
        Me.lblModels.Location = New System.Drawing.Point(15, 85)
        Me.lblModels.Name = "lblModels"
        Me.lblModels.Size = New System.Drawing.Size(49, 15)
        Me.lblModels.TabIndex = 4
        Me.lblModels.Text = "Models:"
        '
        'txtModels
        '
        Me.txtModels.Location = New System.Drawing.Point(150, 85)
        Me.txtModels.Multiline = True
        Me.txtModels.Name = "txtModels"
        Me.txtModels.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtModels.Size = New System.Drawing.Size(530, 110)
        Me.txtModels.TabIndex = 5
        '
        'lblPromptMode
        '
        Me.lblPromptMode.AutoSize = True
        Me.lblPromptMode.Location = New System.Drawing.Point(15, 210)
        Me.lblPromptMode.Name = "lblPromptMode"
        Me.lblPromptMode.Size = New System.Drawing.Size(84, 15)
        Me.lblPromptMode.TabIndex = 6
        Me.lblPromptMode.Text = "Prompt Mode:"
        '
        'cmbPromptMode
        '
        Me.cmbPromptMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPromptMode.FormattingEnabled = True
        Me.cmbPromptMode.Location = New System.Drawing.Point(150, 207)
        Me.cmbPromptMode.Name = "cmbPromptMode"
        Me.cmbPromptMode.Size = New System.Drawing.Size(530, 23)
        Me.cmbPromptMode.TabIndex = 7
        '
        'lblPromptHint
        '
        Me.lblPromptHint.ForeColor = System.Drawing.Color.Gray
        Me.lblPromptHint.Location = New System.Drawing.Point(150, 232)
        Me.lblPromptHint.Name = "lblPromptHint"
        Me.lblPromptHint.Size = New System.Drawing.Size(530, 40)
        Me.lblPromptHint.TabIndex = 8
        '
        'lblLanguage
        '
        Me.lblLanguage.AutoSize = True
        Me.lblLanguage.Location = New System.Drawing.Point(15, 285)
        Me.lblLanguage.Name = "lblLanguage"
        Me.lblLanguage.Size = New System.Drawing.Size(62, 15)
        Me.lblLanguage.TabIndex = 9
        Me.lblLanguage.Text = "Language:"
        '
        'cmbLanguage
        '
        Me.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLanguage.FormattingEnabled = True
        Me.cmbLanguage.Location = New System.Drawing.Point(150, 282)
        Me.cmbLanguage.Name = "cmbLanguage"
        Me.cmbLanguage.Size = New System.Drawing.Size(300, 23)
        Me.cmbLanguage.TabIndex = 9
        '
        'btnSave
        '
        Me.btnSave.ForeColor = System.Drawing.Color.Black
        Me.btnSave.Location = New System.Drawing.Point(380, 330)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 30)
        Me.btnSave.TabIndex = 10
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.ForeColor = System.Drawing.Color.Black
        Me.btnCancel.Location = New System.Drawing.Point(490, 330)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(100, 30)
        Me.btnCancel.TabIndex = 12
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnReset
        '
        Me.btnReset.ForeColor = System.Drawing.Color.Black
        Me.btnReset.Location = New System.Drawing.Point(255, 330)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(115, 30)
        Me.btnReset.TabIndex = 11
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'SettingsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(710, 380)
        Me.Controls.Add(Me.lblKey)
        Me.Controls.Add(Me.txtApiKey)
        Me.Controls.Add(Me.lblUrl)
        Me.Controls.Add(Me.txtApiUrl)
        Me.Controls.Add(Me.lblModels)
        Me.Controls.Add(Me.txtModels)
        Me.Controls.Add(Me.lblPromptMode)
        Me.Controls.Add(Me.cmbPromptMode)
        Me.Controls.Add(Me.lblPromptHint)
        Me.Controls.Add(Me.lblLanguage)
        Me.Controls.Add(Me.cmbLanguage)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "SettingsForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Settings"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblKey As System.Windows.Forms.Label
    Friend WithEvents txtApiKey As System.Windows.Forms.TextBox
    Friend WithEvents lblUrl As System.Windows.Forms.Label
    Friend WithEvents txtApiUrl As System.Windows.Forms.TextBox
    Friend WithEvents lblModels As System.Windows.Forms.Label
    Friend WithEvents txtModels As System.Windows.Forms.TextBox
    Friend WithEvents lblPromptMode As System.Windows.Forms.Label
    Friend WithEvents cmbPromptMode As System.Windows.Forms.ComboBox
    Friend WithEvents lblPromptHint As System.Windows.Forms.Label
    Friend WithEvents lblLanguage As System.Windows.Forms.Label
    Friend WithEvents cmbLanguage As System.Windows.Forms.ComboBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
End Class