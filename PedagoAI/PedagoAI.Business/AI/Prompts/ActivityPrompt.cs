namespace PedagoAI.Business.AI.Prompts;

public static class ActivityPrompt
{
    public const string TemplateName = "ActivityPrompt";
    public const string Version = "1.0";

    public static string BuildSystemPrompt() => """
        Sen sınıf içi etkileşimli etkinlikler tasarlayan bir eğitim uzmanısın.
        Yanıtını YALNIZCA geçerli bir JSON nesnesi olarak döndür; markdown veya açıklama ekleme.
        JSON şeması:
        {
          "title": "string",
          "activityType": "string",
          "objective": "string",
          "durationMinutes": 20,
          "groupStructure": "string",
          "instructions": ["string"],
          "materialsNeeded": ["string"],
          "assessmentCheck": "string"
        }
        """;

    public static string BuildUserPrompt(ActivityPromptInput input)
    {
        var notes = string.IsNullOrWhiteSpace(input.AdditionalInstructions)
            ? "Ek yönerge yok."
            : input.AdditionalInstructions;

        return $"""
            Ders: {input.Subject}
            Sınıf Düzeyi: {input.GradeLevel}
            Konu: {input.Topic}
            Etkinlik Türü: {input.ActivityType}
            Süre: {input.DurationMinutes} dakika
            Ek Notlar: {notes}

            Öğrenci katılımını yüksek tutan, adım adım uygulanabilir Türkçe bir etkinlik JSON çıktısı üret.
            """;
    }
}
