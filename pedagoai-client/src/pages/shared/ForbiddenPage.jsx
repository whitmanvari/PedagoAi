import { Link } from 'react-router-dom';
import { useSelector } from 'react-redux';
import { ShieldAlert } from 'lucide-react';
import { getHomeRouteByRole } from '../../components/guards/GuestRoute';

export default function ForbiddenPage() {
  const { role, isAuthenticated } = useSelector((state) => state.auth);
  const target = isAuthenticated ? getHomeRouteByRole(role) : '/login';

  return (
    <div className="flex min-h-screen flex-col items-center justify-center bg-slate-50 px-6 text-center">
      <div className="flex h-16 w-16 items-center justify-center rounded-2xl bg-rose-100 text-rose-600">
        <ShieldAlert className="h-8 w-8" />
      </div>
      <h1 className="mt-5 text-2xl font-bold text-slate-900">Erişim Yetkiniz Bulunmuyor (403)</h1>
      <p className="mt-2 max-w-md text-sm text-slate-600">
        Bu sayfa farklı bir kullanıcı rolü için sınırlandırılmıştır. Kendi çalışma alanınıza
        dönebilirsiniz.
      </p>
      <Link
        to={target}
        className="mt-6 inline-flex items-center rounded-lg bg-indigo-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-indigo-700"
      >
        Çalışma Alanıma Dön
      </Link>
    </div>
  );
}
