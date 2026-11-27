# 08 — Frontend Sayfa ve Component Hiyerarşisi

PedagoAI frontend uygulaması **React.js + Vite + JavaScript (`.jsx` / `.js`, TypeScript kullanılmayacaktır)** üzerine inşa edilecektir.

---

## 1. Teknoloji Yığını ve Görev Dağılımı

| Kütüphane | Sorumluluk |
|---|---|
| **React.js + Vite (JavaScript)** | SPA uygulama çekirdeği ve hızlı geliştirme/derleme ortamı |
| **Tailwind CSS** | Yardımcı sınıf tabanlı duyarlı tasarım sistemi |
| **React Router** | Rol tabanlı korumalı rotalar (`ProtectedRoute`, `RoleGuard`) ve modül yönlendirmesi |
| **Redux Toolkit** | Global oturum/kullanıcı durumu (`authSlice`), aktif sınıf bağlamı, paylaşımlı modül state'i ve toast/bildirim yönetimi |
| **Axios** | Merkezi HTTP istemcisi (`apiClient.js`), JWT Authorization interceptor ve `401`/`429` hata yakalama |
| **React Hook Form + Zod** | Performanslı form yönetimi ve şema tabanlı istemci tarafı doğrulama |
| **Recharts** | Öğretmen Learning Analytics ve Öğrenci Gelişim Takibi grafikleri (BarChart, LineChart, RadarChart/PieChart) |
| **Lucide React** | Tutarlı ve hafif vektör ikon seti |

> **Kesin Güvenlik Kuralı:** Frontend `.env` dosyasında yalnızca `VITE_API_BASE_URL` yer alır. Hiçbir OpenAI/LLM API anahtarı veya gizli bilgi frontend koduna ya da ortam değişkenlerine konulmaz.

---

## 2. Klasör Mimarisi (`frontend/`)

```text
frontend/
├── index.html
├── vite.config.js
├── tailwind.config.js
├── package.json
└── src/
    ├── main.jsx
    ├── App.jsx
    ├── app/
    │   ├── store.js                   # Redux Toolkit store yapılandırması
    │   └── router.jsx                 # React Router tanımları
    ├── services/
    │   ├── apiClient.js               # Axios instance + JWT & Error interceptors
    │   ├── authService.js
    │   ├── classroomService.js
    │   ├── studioService.js
    │   ├── assessmentService.js
    │   ├── socraticService.js
    │   ├── analyticsService.js
    │   └── adminService.js
    ├── store/
    │   ├── authSlice.js
    │   ├── classroomSlice.js
    │   ├── studioSlice.js
    │   ├── assessmentSlice.js
    │   ├── analyticsSlice.js
    │   └── uiSlice.js                 # Global toast, modal, loading göstergeleri
    ├── components/
    │   ├── common/                    # Button, Input, Select, Modal, Badge, EmptyState, LoadingSpinner, StatusPill, ConfirmDialog
    │   ├── layout/                    # AppShell, Sidebar, Topbar, RoleBadge, PageHeader
    │   ├── guards/                    # ProtectedRoute, RoleRoute
    │   └── charts/                    # BloomRadarChart, ScoreTrendLineChart, MisconceptionBarChart, ExitTicketConfidenceChart
    ├── features/
    │   ├── auth/                      # LoginForm, RegisterForm, authSchemas.js (Zod)
    │   ├── classrooms/                # ClassroomCard, CreateClassroomModal, JoinCodeBanner, JoinClassroomForm, PublishAssignmentModal, AssignmentList
    │   ├── studio/                    # LessonPlanGeneratorForm, LessonPlanViewerEditor, ApprovalActionBar, MethodRecommenderPanel, MaterialGeneratorForm, PdfExportButton
    │   ├── assessment/                # QuizGeneratorForm, QuizQuestionEditor, BloomDistributionPanel, RubricBuilder, QuizPlayer (Student), SubmissionReviewPanel (Teacher), MisconceptionList
    │   ├── socratic/                  # SocraticChatDrawer, SocraticMessageBubble, SocraticDisabledNotice
    │   ├── analytics/                 # TeacherKpiCards, ExitTicketCreator, ExitTicketResponder, PedagogicalRecommendationsPanel, StudentProgressTimeline
    │   └── admin/                     # UserManagementTable, AiUsageMetricsCards
    └── pages/
        ├── auth/                      # LoginPage.jsx, RegisterPage.jsx
        ├── teacher/                   # TeacherDashboardPage, ClassroomsPage, ClassroomDetailPage, TeachingStudioPage, LessonPlanDetailPage, AssessmentStudioPage, SubmissionReviewPage, AnalyticsDashboardPage, StudentProgressDetailPage
        ├── student/                   # StudentWorkspacePage, StudentClassroomPage, StudentQuizTakePage, StudentExitTicketPage, StudentProgressPage
        ├── admin/                     # AdminDashboardPage, AdminUsersPage, AdminAiUsagePage
        └── shared/                    # NotFoundPage.jsx, ForbiddenPage.jsx
```

---

## 3. Rol Bazlı Rota Haritası (React Router)

| Rota | Rol | Sayfa | Açıklama |
|---|---|---|---|
| `/login`, `/register` | Public | `LoginPage`, `RegisterPage` | Giriş ve Teacher/Student kayıt ekranları |
| `/teacher/dashboard` | Teacher | `TeacherDashboardPage` | Öğretmen ana özeti, hızlı aksiyonlar, son sınıflar |
| `/teacher/classrooms` | Teacher | `ClassroomsPage` | Sınıf listesi, yeni sınıf oluşturma |
| `/teacher/classrooms/:id` | Teacher | `ClassroomDetailPage` | Katılım kodu, öğrenci listesi, yayınlanan görevler, Sokratik ayar |
| `/teacher/studio` | Teacher | `TeachingStudioPage` | Ders planı, yöntem önerici, etkinlik ve materyal üretim merkezi |
| `/teacher/studio/lesson-plans/:id` | Teacher | `LessonPlanDetailPage` | Ders planı düzenleme, `Draft -> Approved` onayı, PDF indir, sınıfta yayınla |
| `/teacher/assessments` | Teacher | `AssessmentStudioPage` | Quiz üretici, 6 seviyeli Bloom analizi, akıllı rubrik yönetimi |
| `/teacher/assessments/assignments/:assignmentId/review` | Teacher | `SubmissionReviewPage` | Öğrenci teslimleri, deterministik puanlar, açık uçlu AI taslak + öğretmen onayı, kavram yanılgıları |
| `/teacher/analytics/:classroomId` | Teacher | `AnalyticsDashboardPage` | Recharts analitik paneli, Exit Ticket özetleri, gerçek veriye dayalı AI pedagojik öneriler |
| `/teacher/analytics/:classroomId/students/:studentId` | Teacher | `StudentProgressDetailPage` | Bireysel öğrenci gelişim ekranı |
| `/student/workspace` | Student | `StudentWorkspacePage` | Kayıtlı sınıflar, katılım kodu ile katılma, aktif görevler |
| `/student/classrooms/:id` | Student | `StudentClassroomPage` | Yayınlanan materyaller, PDF indirme, quiz/Exit Ticket erişimi, izinli Sokratik asistan |
| `/student/assignments/:assignmentId/quiz` | Student | `StudentQuizTakePage` | Quiz çözüm ekranı ve öğretmen onaylı sonuç görünümü |
| `/student/exit-tickets/:id` | Student | `StudentExitTicketPage` | Ders sonu Exit Ticket ve 1-5 güven derecelendirmesi |
| `/student/progress` | Student | `StudentProgressPage` | Öğrencinin kendi onaylanmış gelişim ve Bloom grafikleri |
| `/admin/dashboard` | Admin | `AdminDashboardPage` | Sistem özeti, kullanıcı yönetimi ve AI kullanım metrikleri |

---

## 4. Component Hiyerarşisi (Ana Ekranlar)

```mermaid
flowchart TD
    App["App.jsx (Provider + Router)"]
    App --> Public["AuthLayout (Login / Register)"]
    App --> Guard["ProtectedRoute + RoleRoute"]
    Guard --> Shell["AppShell (Sidebar + Topbar + GlobalToast)"]

    Shell --> TeacherArea["Teacher Views"]
    TeacherArea --> TS["TeachingStudioPage"]
    TS --> TS1["LessonPlanGeneratorForm (RHF + Zod)"]
    TS --> TS2["LessonPlanViewerEditor + ApprovalActionBar + PdfExportButton"]
    TS --> TS3["MethodRecommenderPanel"]
    TS --> TS4["MaterialGeneratorForm"]

    TeacherArea --> AS["AssessmentStudioPage / SubmissionReviewPage"]
    AS --> AS1["QuizGeneratorForm + QuizQuestionEditor"]
    AS --> AS2["BloomDistributionPanel (Recharts Bar/Radar)"]
    AS --> AS3["RubricBuilder"]
    AS --> AS4["SubmissionReviewPanel (AutoScore + AI Draft + Teacher Approve)"]
    AS --> AS5["MisconceptionList"]

    TeacherArea --> AN["AnalyticsDashboardPage"]
    AN --> AN1["TeacherKpiCards"]
    AN --> AN2["ScoreTrendLineChart + BloomRadarChart + MisconceptionBarChart"]
    AN --> AN3["ExitTicketCreator + ExitTicketConfidenceChart"]
    AN --> AN4["PedagogicalRecommendationsPanel -> 'Yeni Ders Planına Aktar'"]

    Shell --> StudentArea["Student Views"]
    StudentArea --> SW["StudentWorkspacePage / StudentClassroomPage"]
    SW --> SW1["JoinClassroomForm (RHF + Zod)"]
    SW --> SW2["AssignmentList (Material / Quiz / ExitTicket)"]
    SW --> SW3["SocraticChatDrawer (Yalnızca öğretmen izni açıkken)"]
    SW --> SW4["StudentQuizTakePage / StudentExitTicketPage"]
```

---

## 5. Durum Yönetimi, İletişim ve UX İlkeleri
- **Redux Toolkit Slice'ları:**
  - `authSlice`: `user`, `token`, `role`, `isAuthenticated`, `status`
  - `classroomSlice`: `classrooms`, `selectedClassroom`, `assignments`
  - `studioSlice`: `lessonPlans`, `materials`, `activeDraft`, `aiGenerating`
  - `assessmentSlice`: `quizzes`, `rubrics`, `submissions`, `misconceptions`
  - `analyticsSlice`: `dashboardMetrics`, `recommendations`, `studentProgress`
  - `uiSlice`: `toasts`, `sidebarOpen`
- **Axios Interceptor Akışı:** Her istekte bellek/storage'daki geçerli JWT `Authorization: Bearer <token>` başlığına eklenir; `401` yanıtında oturum temizlenip `/login` sayfasına yönlendirilir; `429` yanıtında kullanıcıya rate-limit bilgilendirme bildirimi (toast) gösterilir.
- **Human-in-the-Loop UI Belirginliği:** AI tarafından üretilen her içerikte belirgin bir `Draft (Öğretmen Onayı Bekliyor)` etiketi ve açık bir `Onayla (Approve)` eylemi bulunur. Onaylanmamış içerikler için `Sınıfta Yayınla` butonu pasiftir ve açıklayıcı tooltip gösterir.
- **Form Doğrulama:** Tüm oluşturma/düzenleme formları React Hook Form + Zod şemalarıyla doğrulanır; backend `FluentValidation` alan hataları da form alanlarına eşlenerek gösterilir.
