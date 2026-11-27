import AuthLayout from '../../features/auth/AuthLayout';
import RegisterForm from '../../features/auth/RegisterForm';

export default function RegisterPage() {
  return (
    <AuthLayout
      title="PedagoAI Hesabı Oluşturun"
      subtitle="Öğretmen veya öğrenci rolünüzü seçerek güvenli çalışma alanınızı başlatın."
    >
      <RegisterForm />
    </AuthLayout>
  );
}
