import AuthLayout from '../../features/auth/AuthLayout';
import LoginForm from '../../features/auth/LoginForm';

export default function LoginPage() {
  return (
    <AuthLayout
      title="Tekrar Hoş Geldiniz"
      subtitle="PedagoAI hesabınıza giriş yaparak çalışma alanınıza devam edin."
    >
      <LoginForm />
    </AuthLayout>
  );
}
