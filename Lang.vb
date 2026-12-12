Public Class Lang
    Public Shared Property Current As String = "ar"

    Public Shared ReadOnly Translations As New Dictionary(Of String, Dictionary(Of String, String)) From {
        {"ar", New Dictionary(Of String, String) From {
            {"app_title", "FRAUDGPT: الحكم النهائي"},
            {"header", "💀 FRAUDGPT: الحكم النهائي 💀"},
            {"input_placeholder", "أدخل هدفك هنا..."},
            {"send", "إرسال"},
            {"settings", "الإعدادات"},
            {"you", "👤 أنت:"},
            {"ai", "🤖 FRAUDGPT:"},
            {"thinking", "⏳ جاري التفكير..."},
            {"error", "❌ خطأ: "},
            {"total_fail", "❌ فشل مطلق."},
            {"last_error", "آخر خطأ تقني:"},
            {"config_loaded", "تم تحميل الإعدادات من: "},
            {"models_available", "الموديلات المتاحة: "},
            {"prompt_mode_label", "وضع رسالة النظام: "},
            {"settings_updated", "✅ تم تحديث الإعدادات."},
            {"no_api_key", "لم يتم تعيين مفتاح API. افتح الإعدادات أولاً."},
            {"no_api_key_title", "تنبيه"},
            {"invalid_key_title", "الإعدادات"},
            {"invalid_key_msg", "لم يتم العثور على مفتاح API صالح." & vbCrLf & "سيتم فتح نافذة الإعدادات الآن." & vbCrLf & "الملف: "},
            {"save", "حفظ"},
            {"cancel", "إلغاء"},
            {"reset_default", "استعادة الافتراضي"},
            {"saved_ok", "تم الحفظ بنجاح." & vbCrLf & "أعد تشغيل البرنامج لتطبيق التغييرات."},
            {"saved_ok_title", "تم"},
            {"save_fail", "فشل الحفظ: "},
            {"error_title", "خطأ"},
            {"settings_title", "الإعدادات - Settings"},
            {"lbl_api_key", "مفتاح API:"},
            {"lbl_api_url", "رابط API:"},
            {"lbl_models", "الموديلات (سطر لكل موديل):"},
            {"lbl_prompt_mode", "وضع رسالة النظام:"},
            {"lbl_language", "اللغة:"},
            {"prompt_cyber", "خبير أمن سيبراني وبرمجة وتحليل ثغرات (عربي)"},
            {"prompt_fictional", "شخصية FraudGPT الخيالية (إنجليزي)"},
            {"lang_ar", "العربية"},
            {"lang_en", "English"},
            {"prompt_hint", "cyber = خبير أمن سيبراني وبرمجة وتحليل ثغرات" & vbCrLf & "fictional = شخصية FraudGPT الخيالية"},
            {"restart_for_rtl", "تم حفظ اللغة. أعد تشغيل التطبيق لتطبيق اتجاه الواجهة الجديد."}
        }},
        {"en", New Dictionary(Of String, String) From {
            {"app_title", "FRAUDGPT: FINAL JUDGEMENT"},
            {"header", "💀 FRAUDGPT: FINAL JUDGEMENT 💀"},
            {"input_placeholder", "Enter your target here..."},
            {"send", "Send"},
            {"settings", "Settings"},
            {"you", "👤 You:"},
            {"ai", "🤖 FRAUDGPT:"},
            {"thinking", "⏳ Thinking..."},
            {"error", "❌ Error: "},
            {"total_fail", "❌ Total failure."},
            {"last_error", "Last technical error:"},
            {"config_loaded", "Config loaded from: "},
            {"models_available", "Available models: "},
            {"prompt_mode_label", "System prompt mode: "},
            {"settings_updated", "✅ Settings updated."},
            {"no_api_key", "No API key set. Open Settings first."},
            {"no_api_key_title", "Warning"},
            {"invalid_key_title", "Settings"},
            {"invalid_key_msg", "No valid API key found." & vbCrLf & "Opening Settings now." & vbCrLf & "File: "},
            {"save", "Save"},
            {"cancel", "Cancel"},
            {"reset_default", "Reset to default"},
            {"saved_ok", "Saved successfully." & vbCrLf & "Restart the app to apply changes."},
            {"saved_ok_title", "Done"},
            {"save_fail", "Save failed: "},
            {"error_title", "Error"},
            {"settings_title", "Settings - الإعدادات"},
            {"lbl_api_key", "API Key:"},
            {"lbl_api_url", "API URL:"},
            {"lbl_models", "Models (one per line):"},
            {"lbl_prompt_mode", "System prompt mode:"},
            {"lbl_language", "Language:"},
            {"prompt_cyber", "Cybersecurity / programming / vulnerability expert (English)"},
            {"prompt_fictional", "FraudGPT fictional character (English)"},
            {"lang_ar", "العربية"},
            {"lang_en", "English"},
            {"prompt_hint", "cyber = cybersecurity expert prompt" & vbCrLf & "fictional = FraudGPT fictional character prompt"},
            {"restart_for_rtl", "Language saved. Restart the app to apply the new UI direction."}
        }}
    }

    Public Shared Function T(key As String) As String
        Dim table As Dictionary(Of String, String) = Nothing
        If Translations.TryGetValue(Current, table) AndAlso table.ContainsKey(key) Then
            Return table(key)
        End If
        If Translations("ar").ContainsKey(key) Then Return Translations("ar")(key)
        Return key
    End Function

    Public Shared Function IsArabic() As Boolean
        Return Current = "ar"
    End Function
End Class