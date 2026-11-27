import { Link } from 'react-router-dom';
import { useSelector } from 'react-redux';
import { Compass } from 'lucide-react';
import { getHomeRouteByRole } from '../../components/guards/GuestRoute';

export default function NotFoundPage() {
  const { role, isAuthenticated } = useSelector((state) => state.auth);
  const target = isAuthenticated ? getHomeRouteByRole(role) : '/login';

  return (
    <div className="flex min-h-screen flex-col items-center justify-center bg-slate-50 px-6 text-center">
      <div className="flex h-16 w-16 items-center justify-center rounded-2xl bg-indigo-100 text-indigo-600">
        <Compass className="h-8 w-8" />
      </div>
      <h1 className="mt-5 text-2xl font-bold text-slate-900">Sayfa Bulunamadı (404)</h1>
      <p className="mt-2 max-w-md text-sm text-slate-600">
        Aradığınız sayfa mevcut değil veya taşınmış olabilir.
      </p>
      <Link
        to={target}
        className="mt-6 inline-flex items-center rounded-lg bg-indigo-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-indigo-700"
      >
        Ana Sayfaya Dön
      </Link>
    </div>
  );
}
