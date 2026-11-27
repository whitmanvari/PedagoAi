import { useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useDispatch, useSelector } from 'react-redux';
import { Link, useNavigate } from 'react-router-dom';
import { AlertCircle, BookOpen, GraduationCap, Lock, Mail, User } from 'lucide-react';
import { clearAuthError, registerUser } from '../../store/authSlice';
import { addToast } from '../../store/uiSlice';
import { getHomeRouteByRole } from '../../components/guards/GuestRoute';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import { registerSchema } from './authSchemas';

const ROLE_OPTIONS = [
  {
    value: 'Teacher',
    title: 'Öğretmen',
    description: 'Ders planı, quiz, rubrik üretir ve sınıfları yönetir.',
    icon: GraduationCap,
  },
  {
    value: 'Student',
    title: 'Öğrenci',
    description: 'Katılım koduyla sınıfa katılır, çalışır ve gelişimini izler.',
    icon: BookOpen,
  },
];

export default function RegisterForm() {
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const { loading, error, fieldErrors } = useSelector((state) => state.auth);

  const {
    register,
    watch,
    setValue,
    handleSubmit,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(registerSchema),
    defaultValues: {
      firstName: '',
      lastName: '',
      email: '',
      role: 'Teacher',
      password: '',
      confirmPassword: '',
    },
  });

  const selectedRole = watch('role');

  useEffect(() => {
    dispatch(clearAuthError());
  }, [dispatch]);

  const onSubmit = async ({ confirmPassword, ...payload }) => {
    const result = await dispatch(registerUser(payload));
    if (registerUser.fulfilled.match(result)) {
      const role = result.payload?.user?.role;
      dispatch(addToast({ type: 'success', message: 'Hesabınız oluşturuldu ve oturum açıldı.' }));
      navigate(getHomeRouteByRole(role), { replace: true });
    }
  };

  const serverFieldError = (fieldName) => {
    if (!fieldErrors) return undefined;
    const key = Object.keys(fieldErrors).find((k) => k.toLowerCase() === fieldName.toLowerCase());
    return key ? fieldErrors[key]?.[0] : undefined;
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4" noValidate>
      {error && (
        <div className="flex items-start gap-2.5 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-3 text-sm text-rose-800">
          <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
          <span>{error}</span>
        </div>
      )}

      <div className="space-y-1.5">
        <span className="block text-sm font-medium text-slate-700">Hesap Türü</span>
        <div className="grid grid-cols-2 gap-3">
          {ROLE_OPTIONS.map((option) => {
            const Icon = option.icon;
            const isSelected = selectedRole === option.value;
            return (
              <button
                key={option.value}
                type="button"
                onClick={() => setValue('role', option.value, { shouldValidate: true })}
                className={`flex flex-col items-start rounded-xl border p-3.5 text-left transition-all ${
                  isSelected
                    ? 'border-indigo-600 bg-indigo-50/70 ring-2 ring-indigo-100'
                    : 'border-slate-200 bg-white hover:border-slate-300'
                }`}
              >
                <div className="flex items-center gap-2">
                  <Icon
                    className={`h-4 w-4 ${isSelected ? 'text-indigo-600' : 'text-slate-500'}`}
                  />
                  <span
                    className={`text-sm font-semibold ${
                      isSelected ? 'text-indigo-900' : 'text-slate-800'
                    }`}
                  >
                    {option.title}
                  </span>
                </div>
                <p className="mt-1 text-xs leading-snug text-slate-500">{option.description}</p>
              </button>
            );
          })}
        </div>
        {(errors.role?.message || serverFieldError('role')) && (
          <p className="text-xs font-medium text-rose-600">
            {errors.role?.message || serverFieldError('role')}
          </p>
        )}
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        <Input
          id="firstName"
          label="Ad"
          placeholder="Ayşe"
          autoComplete="given-name"
          icon={User}
          error={errors.firstName?.message || serverFieldError('firstName')}
          {...register('firstName')}
        />
        <Input
          id="lastName"
          label="Soyad"
          placeholder="Demir"
          autoComplete="family-name"
          icon={User}
          error={errors.lastName?.message || serverFieldError('lastName')}
          {...register('lastName')}
        />
      </div>

      <Input
        id="email"
        type="email"
        label="E-posta Adresi"
        placeholder="ayse.demir@pedagoai.local"
        autoComplete="email"
        icon={Mail}
        error={errors.email?.message || serverFieldError('email')}
        {...register('email')}
      />

      <Input
        id="password"
        type="password"
        label="Parola"
        placeholder="En az 8 karakter, büyük/küçük harf, rakam ve sembol"
        autoComplete="new-password"
        icon={Lock}
        error={errors.password?.message || serverFieldError('password')}
        {...register('password')}
      />

      <Input
        id="confirmPassword"
        type="password"
        label="Parola Tekrarı"
        placeholder="Parolanızı tekrar giriniz"
        autoComplete="new-password"
        icon={Lock}
        error={errors.confirmPassword?.message}
        {...register('confirmPassword')}
      />

      <Button type="submit" loading={loading} className="mt-2 w-full">
        Hesap Oluştur
      </Button>

      <p className="text-center text-sm text-slate-600">
        Zaten hesabınız var mı?{' '}
        <Link to="/login" className="font-semibold text-indigo-600 hover:text-indigo-700">
          Giriş yapın
        </Link>
      </p>
    </form>
  );
}
