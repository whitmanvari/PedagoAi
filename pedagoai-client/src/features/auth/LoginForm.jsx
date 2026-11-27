import { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useDispatch, useSelector } from 'react-redux';
import { Link, useNavigate } from 'react-router-dom';
import { AlertCircle, Lock, Mail } from 'lucide-react';
import { clearAuthError, loginUser } from '../../store/authSlice';
import { addToast } from '../../store/uiSlice';
import { getHomeRouteByRole } from '../../components/guards/GuestRoute';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import { loginSchema } from './authSchemas';

export default function LoginForm() {
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const { loading, error } = useSelector((state) => state.auth);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: '',
      password: '',
    },
  });

  useEffect(() => {
    dispatch(clearAuthError());
  }, [dispatch]);

  const onSubmit = async (values) => {
    const result = await dispatch(loginUser(values));
    if (loginUser.fulfilled.match(result)) {
      const role = result.payload?.user?.role;
      dispatch(addToast({ type: 'success', message: 'Hoş geldiniz! Oturumunuz açıldı.' }));
      navigate(getHomeRouteByRole(role), { replace: true });
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-5" noValidate>
      {error && (
        <div className="flex items-start gap-2.5 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-3 text-sm text-rose-800">
          <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
          <span>{error}</span>
        </div>
      )}

      <Input
        id="email"
        type="email"
        label="E-posta Adresi"
        placeholder="ornek@pedagoai.local"
        autoComplete="email"
        icon={Mail}
        error={errors.email?.message}
        {...register('email')}
      />

      <Input
        id="password"
        type="password"
        label="Parola"
        placeholder="••••••••"
        autoComplete="current-password"
        icon={Lock}
        error={errors.password?.message}
        {...register('password')}
      />

      <Button type="submit" loading={loading} className="w-full">
        Giriş Yap
      </Button>

      <p className="text-center text-sm text-slate-600">
        Henüz hesabınız yok mu?{' '}
        <Link to="/register" className="font-semibold text-indigo-600 hover:text-indigo-700">
          Hemen kayıt olun
        </Link>
      </p>
    </form>
  );
}
