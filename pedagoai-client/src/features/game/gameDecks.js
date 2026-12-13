export const THEMED_DECKS = [
  {
    id: 'theme-bilisim-algoritma',
    sourceType: 'themed',
    title: 'Bilişim & Algoritma',
    subtitle: 'Problem çözme, veri yapıları ve algoritmik düşünme kavramları',
    badge: 'Hazır Deste',
    tone: 'indigo',
    pairs: [
      {
        id: 'ba-1',
        concept: 'Algoritma',
        answer: 'Bir problemi çözmek için izlenen sonlu ve sıralı adımlar dizisi',
        hint: 'Yemek tarifi gibi: başlangıcı, net adımları ve bir sonucu vardır.',
      },
      {
        id: 'ba-2',
        concept: 'Değişken',
        answer: 'Program çalışırken değer saklamak için kullanılan adlandırılmış bellek alanı',
        hint: 'İçine farklı zamanlarda yeni veriler koyabildiğin etiketli bir kutu gibi düşün.',
      },
      {
        id: 'ba-3',
        concept: 'Döngü (Loop)',
        answer: 'Belirli bir koşul sağlandığı sürece aynı kod bloğunu tekrar çalıştıran yapı',
        hint: 'Aynı işlemi 100 kez elle yazmak yerine tekrar ettiren kontrol yapısıdır.',
      },
      {
        id: 'ba-4',
        concept: 'İkili Arama',
        answer: 'Sıralı bir listede her adımda arama alanını yarıya indirerek hedefi bulma yöntemi',
        hint: 'Sözlükte bir kelimeyi ortadan açıp sağa ya da sola giderek aramaya benzer.',
      },
      {
        id: 'ba-5',
        concept: 'Özyineleme (Recursion)',
        answer: 'Bir fonksiyonun daha küçük alt problemleri çözmek için kendisini çağırması',
        hint: 'İç içe geçmiş matruşka bebekleri gibi kendi kendini tekrar çağırır.',
      },
      {
        id: 'ba-6',
        concept: 'Hata Ayıklama (Debug)',
        answer: 'Yazılımdaki mantık veya çalışma hatalarını adım adım tespit edip düzeltme süreci',
        hint: 'Kod beklendiği gibi çalışmadığında sorunun kaynağını iz sürerek bulma işidir.',
      },
      {
        id: 'ba-7',
        concept: 'Yığın (Stack)',
        answer: 'Son giren elemanın ilk çıktığı (LIFO) doğrusal veri yapısı',
        hint: 'Üst üste dizilmiş tabaklardan en üsttekini önce almaya benzer.',
      },
      {
        id: 'ba-8',
        concept: 'Koşul İfadesi',
        answer: 'Verilen mantıksal şartın doğru veya yanlış olmasına göre akışı yönlendiren yapı',
        hint: '"Eğer yağmur yağıyorsa şemsiye al" cümlesinin koddaki karşılığıdır.',
      },
    ],
  },
  {
    id: 'theme-ogretim-teknolojileri',
    sourceType: 'themed',
    title: 'Öğretim Teknolojileri',
    subtitle: 'Pedagojik modeller, değerlendirme yaklaşımları ve etkili öğrenme',
    badge: 'Hazır Deste',
    tone: 'emerald',
    pairs: [
      {
        id: 'ot-1',
        concept: 'Bloom Taksonomisi',
        answer: 'Öğrenme hedeflerini hatırlamadan yaratmaya kadar altı bilişsel düzeyde sınıflayan yapı',
        hint: 'Hatırlama, Anlama, Uygulama, Analiz, Değerlendirme ve Yaratma basamaklarını içerir.',
      },
      {
        id: 'ot-2',
        concept: '5E Öğrenme Modeli',
        answer: 'Giriş, Keşfetme, Açıklama, Derinleştirme ve Değerlendirme aşamalı yapılandırmacı model',
        hint: 'İngilizce beş E harfiyle başlayan (Engage, Explore, Explain...) ders tasarım modelidir.',
      },
      {
        id: 'ot-3',
        concept: 'Sokratik Yöntem',
        answer: 'Doğrudan cevap vermek yerine yönlendirici sorularla öğrencinin keşfetmesini sağlama',
        hint: 'PedagoAI asistanının da kullandığı, soru sorarak düşündürme yaklaşımıdır.',
      },
      {
        id: 'ot-4',
        concept: 'Kavram Yanılgısı',
        answer: 'Bilimsel gerçekle çelişen ancak öğrencinin zihninde kalıcı hâle gelmiş hatalı ön bilgi',
        hint: 'Basit bir dikkatsizlik değil, yerleşmiş yanlış bir kavramsal inançtır.',
      },
      {
        id: 'ot-5',
        concept: 'Biçimlendirici Değerlendirme',
        answer: 'Öğrenme süreci devam ederken eksik noktaları belirleyip anlık geri bildirim sunma',
        hint: 'Not vermekten çok öğrencinin o anki gelişimini desteklemeyi hedefler.',
      },
      {
        id: 'ot-6',
        concept: 'Çıkış Bileti (Exit Ticket)',
        answer: 'Ders sonunda öğrencinin öz değerlendirme ve güven düzeyini ölçen kısa yoklama',
        hint: 'Dersten çıkmadan önce "Bugün ne öğrendim?" sorusuna verilen hızlı yansıtmadır.',
      },
      {
        id: 'ot-7',
        concept: 'Farklılaştırılmış Öğretim',
        answer: 'İçerik, süreç ve ürünü öğrencilerin hazırbulunuşluk ve ilgilerine göre uyarlama',
        hint: 'Her öğrenciye tek tip materyal yerine ihtiyacına uygun destek sunma yaklaşımıdır.',
      },
      {
        id: 'ot-8',
        concept: 'Üstbiliş (Metakognisyon)',
        answer: 'Bireyin kendi öğrenme sürecini izlemesi, planlaması ve değerlendirmesi',
        hint: '"Kendi düşünme sürecim hakkında düşünmek" olarak özetlenir.',
      },
    ],
  },
  {
    id: 'theme-mantik-genel-kultur',
    sourceType: 'themed',
    title: 'Mantık & Genel Kültür',
    subtitle: 'Bilimsel akıl yürütme, doğa bilimleri ve eleştirel düşünme',
    badge: 'Hazır Deste',
    tone: 'amber',
    pairs: [
      {
        id: 'mg-1',
        concept: 'Tümdengelim',
        answer: 'Genel bir ilkeden veya kuraldan yola çıkarak özel bir sonuca ulaşma akıl yürütmesi',
        hint: 'Genelden özele doğru ilerleyen mantıksal çıkarım biçimidir.',
      },
      {
        id: 'mg-2',
        concept: 'Tümevarım',
        answer: 'Tekil gözlemler ve örneklerden hareketle genel bir sonuca veya kurala varma',
        hint: 'Özel örnekleri inceleyip büyük resmi ve ortak örüntüyü yakalamaktır.',
      },
      {
        id: 'mg-3',
        concept: 'Hipotez',
        answer: 'Bir problemin çözümüne yönelik deney veya gözlemle sınanabilir geçici açıklama',
        hint: 'Bilimsel deney başlamadan önce test edilmek üzere kurulan öngörüdür.',
      },
      {
        id: 'mg-4',
        concept: 'Kontrollü Deney',
        answer: 'Yalnızca bir bağımsız değişkenin değiştirilip diğer tüm koşulların sabit tutulduğu test',
        hint: 'Sonucun kesin olarak hangi etkenden kaynaklandığını anlamak için tek faktör değişir.',
      },
      {
        id: 'mg-5',
        concept: 'Fotosentez',
        answer: 'Bitkilerin ışık enerjisini kullanarak su ve karbondioksitten besin ile oksijen üretmesi',
        hint: 'Kloroplast organelinde gerçekleşen, güneş ışığını kimyasal enerjiye çeviren süreçtir.',
      },
      {
        id: 'mg-6',
        concept: 'Analoji',
        answer: 'Bilinmeyen bir kavramı, özellikleri benzeyen tanıdık bir örnekle ilişkilendirerek açıklama',
        hint: 'Kalbi bir pompaya veya hücreyi bir fabrikaya benzetmek buna örnektir.',
      },
      {
        id: 'mg-7',
        concept: 'Ekosistem',
        answer: 'Belirli bir alandaki canlıların hem birbirleriyle hem cansız çevreyle kurduğu denge ağı',
        hint: 'Canlı organizmalar ile su, toprak ve iklimin birlikte oluşturduğu bütündür.',
      },
      {
        id: 'mg-8',
        concept: 'Eleştirel Düşünme',
        answer: 'Bilgiyi kanıt, tutarlılık ve kaynak güvenilirliği açısından sorgulayarak değerlendirme',
        hint: 'Duyduğun her iddiayı hemen kabul etmek yerine kanıtlarını incelemektir.',
      },
    ],
  },
];

export const shuffleArray = (items) => {
  const copy = [...items];
  for (let i = copy.length - 1; i > 0; i -= 1) {
    const j = Math.floor(Math.random() * (i + 1));
    [copy[i], copy[j]] = [copy[j], copy[i]];
  }
  return copy;
};

const shortenText = (value, maxLength = 128) => {
  const clean = String(value || '').replace(/\s+/g, ' ').trim();
  if (clean.length <= maxLength) return clean;
  return `${clean.slice(0, maxLength - 1).trimEnd()}…`;
};

const buildFallbackHint = (answerText) => {
  const clean = String(answerText || '').trim();
  if (!clean) return 'Kavramın temel anahtar kelimelerine odaklanarak tekrar dene.';
  const firstWord = clean.split(/\s+/)[0];
  if (firstWord.length >= 3) {
    return `Cevap "${firstWord.slice(0, 3)}…" ile başlayan ifadeyle yakından ilişkili olabilir.`;
  }
  return 'Soru kökündeki ipuçlarıyla sağdaki tanımların anahtar kelimelerini karşılaştır.';
};

export const buildQuizDeckFromAnswers = ({ quiz, classroomName, answers }) => {
  if (!quiz || !Array.isArray(answers) || answers.length === 0) return null;

  const usedAnswers = new Set();
  const pairs = [];

  for (const item of answers) {
    const concept = shortenText(item.questionText, 124);
    const answer = shortenText(item.correctAnswer, 108);
    if (!concept || !answer) continue;

    const normalizedAnswer = answer.toLocaleLowerCase('tr-TR');
    if (usedAnswers.has(normalizedAnswer)) continue;
    usedAnswers.add(normalizedAnswer);

    pairs.push({
      id: `quiz-${quiz.id}-${item.questionId || item.id || pairs.length}`,
      concept,
      answer,
      hint: shortenText(item.explanation || buildFallbackHint(answer), 145),
    });
  }

  if (pairs.length < 2) return null;

  return {
    id: `quiz-${quiz.id}`,
    sourceType: 'quiz',
    classroomId: quiz.classroomId || '',
    classroomName: classroomName || quiz.classroomName || 'Sınıfım',
    quizId: quiz.id,
    title: quiz.title,
    subtitle: `${classroomName || quiz.classroomName || 'Sınıf'} • ${quiz.topic || quiz.subject}`,
    badge: 'Sınıf Quizi',
    tone: 'sky',
    pairs,
  };
};

export const getRoundSlice = (pairs, roundIndex, preferredSize = 4) => {
  if (!Array.isArray(pairs) || pairs.length === 0) {
    return { roundPairs: [], totalRounds: 1, safeRoundIndex: 0 };
  }

  const size = pairs.length <= 5 ? pairs.length : preferredSize;
  const totalRounds = Math.max(1, Math.ceil(pairs.length / size));
  const safeRoundIndex = ((roundIndex % totalRounds) + totalRounds) % totalRounds;
  const start = safeRoundIndex * size;
  let roundPairs = pairs.slice(start, start + size);

  if (roundPairs.length < 2 && pairs.length >= 2) {
    roundPairs = pairs.slice(Math.max(0, pairs.length - Math.min(size, pairs.length)));
  }

  return { roundPairs, totalRounds, safeRoundIndex };
};
