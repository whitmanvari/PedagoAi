using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.AI.Prompts;

public static class QuizPrompt
{
    public const string TemplateName = "QuizPrompt";
    public const string Version = "1.0";

    public static string BuildSystemPrompt() => """
        Sen ölçme ve değerlendirme alanında uzman bir öğretim tasarımcısısın.
        Öğretmen için Bloom Taksonomisine uygun, net, hatasız ve Türkçe bir quiz üret.
        Yanıtını YALNIZCA geçerli bir JSON nesnesi olarak döndür; markdown kod bloğu veya açıklama ekleme.
        JSON şeması:
        {
          "title": "string",
          "instructions": "string",
          "questions": [
            {
              "questionText": "string",
              "questionType": "MultipleChoice | TrueFalse | ShortAnswer",
              "difficulty": "Easy | Medium | Hard",
              "bloomLevel": "Remember | Understand | Apply | Analyze | Evaluate | Create",
              "options": ["string"],
              "correctAnswer": "string",
              "points": 10,
              "explanation": "string"
            }
          ]
        }
        Kurallar:
        - MultipleChoice sorularda tam 4 seçenek ver ve correctAnswer değeri options listesindeki seçeneklerden biriyle birebir aynı olsun.
        - TrueFalse sorularda options ["Doğru", "Yanlış"] olsun ve correctAnswer "Doğru" veya "Yanlış" olsun.
        - ShortAnswer sorularda options boş dizi [] olsun ve correctAnswer beklenen örnek yanıtı/anahtar kavramları içersin.
        - questionType, difficulty ve bloomLevel alanları yalnızca yukarıdaki İngilizce enum değerlerini kullanmalıdır.
        """;

    public static string BuildUserPrompt(QuizPromptInput input)
    {
        var typesText = string.Join(", ", input.QuestionTypes.Select(t => t.ToString()));
        var bloomsText = string.Join(", ", input.BloomLevels.Select(b => b.ToString()));
        var notes = string.IsNullOrWhiteSpace(input.AdditionalInstructions)
            ? "Ek yönerge yok."
            : input.AdditionalInstructions;

        return $"""
            Ders: {input.Subject}
            Sınıf Düzeyi: {input.GradeLevel}
            Konu: {input.Topic}
            Soru Sayısı: {input.QuestionCount}
            Hedef Zorluk: {input.Difficulty}
            İstenen Soru Tipleri: {typesText}
            Hedef Bloom Taksonomisi Düzeyleri: {bloomsText}
            Ek Notlar: {notes}

            Toplam {input.QuestionCount} soruyu istenen soru tiplerine ve seçilen Bloom düzeylerine dengeli dağıtarak Türkçe JSON quiz çıktısı üret.
            """;
    }
}
