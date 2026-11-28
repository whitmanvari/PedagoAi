import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  CheckCircle2,
  RefreshCw,
  Search,
  UserCheck,
  UserX,
  Users,
} from 'lucide-react';
import { adminService } from '../../services/adminService';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ConfirmDialog from '../../components/common/ConfirmDialog';

const ROLE_BADGE = {
  Teacher: 'bg-indigo-50 text-indigo-700',
  Student: 'bg-emerald-50 text-emerald-700',
  Admin: 'bg-amber-50 text-amber-800',
};

const ROLE_LABEL = {
  Teacher: 'Öğretmen',
  Student: 'Öğrenci',
  Admin: 'Yönetici',
};

export default function AdminUsersPage() {
  const dispatch = useDispatch();
  const currentUser = useSelector((state) => state.auth.user);

  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [roleFilter, setRoleFilter] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [search, setSearch] = useState('');
  const [targetUser, setTargetUser] = useState(null);
  const [updating, setUpdating] = useState(false);

  const loadUsers = async () => {
    setLoading(true);
    setError(null);
    try {
      const params = {};
      if (roleFilter) params.role = roleFilter;
      if (statusFilter === 'active') params.isActive = true;
      if (statusFilter === 'inactive') params.isActive = false;
      if (search.trim()) params.search = search.trim();

      const res = await adminService.getUsers(params);
      setUsers(res.data || []);
    } catch (err) {
      setError(err?.response?.data?.message || 'Kullanıcı listesi yüklenemedi.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadUsers();
  }, [roleFilter, statusFilter]);

  const handleSearchSubmit = (event) => {
    event.preventDefault();
    loadUsers();
  };

  const handleConfirmToggle = async () => {
    if (!targetUser) return;
    setUpdating(true);
    try {
      const nextStatus = !targetUser.isActive;
      const res = await adminService.updateUserStatus(targetUser.id, nextStatus);
      setUsers((prev) => prev.map((u) => (u.id === targetUser.id ? res.data : u)));
      dispatch(
        addToast({
          type: 'success',
          message: nextStatus
            ? `${targetUser.firstName} ${targetUser.lastName} aktifleştirildi.`
            : `${targetUser.firstName} ${targetUser.lastName} pasife alındı.`,
        })
      );
      setTargetUser(null);
    } catch (err) {
      dispatch(
        addToast({
          type: 'error',
          message: err?.response?.data?.message || 'Kullanıcı durumu güncellenemedi.',
        })
      );
    } finally {
      setUpdating(false);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:flex-row lg:items-center lg:justify-between">
        <div>
          <span className="inline-flex items-center gap-1.5 rounded-full bg-amber-50 px-3 py-1 text-xs font-semibold text-amber-800">
            <Users className="h-3.5 w-3.5" />
            Kullanıcı Yönetimi
          </span>
          <h1 className="mt-2 text-2xl font-bold tracking-tight text-slate-900">
            Kayıtlı Kullanıcılar ve Roller
          </h1>
          <p className="mt-1 text-sm text-slate-600">
            Platformdaki tüm kullanıcıları rol ve hesap durumuna göre filtreleyin, gerektiğinde
            erişimi pasife alın.
          </p>
        </div>

        <Button variant="secondary" onClick={loadUsers} disabled={loading}>
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Yenile
        </Button>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
        <form
          onSubmit={handleSearchSubmit}
          className="grid grid-cols-1 gap-3 md:grid-cols-12"
        >
          <div className="relative md:col-span-6">
            <Search className="pointer-events-none absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
            <input
              type="text"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Ad, soyad veya e-posta ile ara..."
              className="w-full rounded-xl border border-slate-200 py-2.5 pl-10 pr-4 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
            />
          </div>

          <select
            value={roleFilter}
            onChange={(e) => setRoleFilter(e.target.value)}
            className="rounded-xl border border-slate-200 px-3.5 py-2.5 text-sm font-medium text-slate-700 focus:border-indigo-500 focus:outline-none md:col-span-2"
          >
            <option value="">Tüm Roller</option>
            <option value="Teacher">Öğretmen</option>
            <option value="Student">Öğrenci</option>
            <option value="Admin">Yönetici</option>
          </select>

          <select
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
            className="rounded-xl border border-slate-200 px-3.5 py-2.5 text-sm font-medium text-slate-700 focus:border-indigo-500 focus:outline-none md:col-span-2"
          >
            <option value="">Tüm Durumlar</option>
            <option value="active">Aktif</option>
            <option value="inactive">Pasif</option>
          </select>

          <div className="md:col-span-2">
            <Button type="submit" className="w-full">
              Filtrele
            </Button>
          </div>
        </form>
      </div>

      {loading && <LoadingSpinner message="Kullanıcılar yükleniyor..." />}

      {!loading && error && (
        <div className="flex items-center justify-between rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          <div className="flex items-center gap-2.5">
            <AlertCircle className="h-5 w-5 text-rose-600" />
            <span>{error}</span>
          </div>
          <Button variant="secondary" onClick={loadUsers}>
            Tekrar Dene
          </Button>
        </div>
      )}

      {!loading && !error && users.length === 0 && (
        <EmptyState
          icon={Users}
          title="Eşleşen kullanıcı bulunamadı"
          description="Arama veya rol filtresini değiştirerek tekrar deneyebilirsiniz."
        />
      )}

      {!loading && !error && users.length > 0 && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <div className="overflow-x-auto p-6">
            <table className="min-w-full divide-y divide-slate-200 text-left text-sm">
              <thead>
                <tr className="text-xs font-semibold uppercase tracking-wider text-slate-500">
                  <th className="pb-3 pr-4">Kullanıcı</th>
                  <th className="pb-3 pr-4">E-posta</th>
                  <th className="pb-3 pr-4">Rol</th>
                  <th className="pb-3 pr-4">Durum</th>
                  <th className="pb-3 pr-4">Kayıt Tarihi</th>
                  <th className="pb-3 text-right">İşlem</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {users.map((u) => {
                  const isSelf = currentUser?.id === u.id;
                  return (
                    <tr key={u.id} className="hover:bg-slate-50/70">
                      <td className="py-3.5 pr-4 font-semibold text-slate-900">
                        {u.firstName} {u.lastName}
                      </td>
                      <td className="py-3.5 pr-4 text-slate-600">{u.email}</td>
                      <td className="py-3.5 pr-4">
                        <span
                          className={`inline-flex rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                            ROLE_BADGE[u.role] || 'bg-slate-100 text-slate-700'
                          }`}
                        >
                          {ROLE_LABEL[u.role] || u.role}
                        </span>
                      </td>
                      <td className="py-3.5 pr-4">
                        <span
                          className={`inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                            u.isActive
                              ? 'bg-emerald-50 text-emerald-700'
                              : 'bg-rose-50 text-rose-700'
                          }`}
                        >
                          <CheckCircle2 className="h-3 w-3" />
                          {u.isActive ? 'Aktif' : 'Pasif'}
                        </span>
                      </td>
                      <td className="py-3.5 pr-4 text-slate-500">
                        {new Date(u.createdAt).toLocaleDateString('tr-TR', {
                          day: '2-digit',
                          month: 'short',
                          year: 'numeric',
                        })}
                      </td>
                      <td className="py-3.5 text-right">
                        {isSelf ? (
                          <span className="text-xs font-medium text-slate-400">Aktif Oturum</span>
                        ) : (
                          <button
                            type="button"
                            onClick={() => setTargetUser(u)}
                            className={`inline-flex items-center gap-1.5 rounded-lg border px-3 py-1.5 text-xs font-semibold transition-colors ${
                              u.isActive
                                ? 'border-slate-200 text-slate-700 hover:border-rose-200 hover:bg-rose-50 hover:text-rose-700'
                                : 'border-emerald-200 bg-emerald-50 text-emerald-700 hover:bg-emerald-100'
                            }`}
                          >
                            {u.isActive ? (
                              <>
                                <UserX className="h-3.5 w-3.5" />
                                Pasife Al
                              </>
                            ) : (
                              <>
                                <UserCheck className="h-3.5 w-3.5" />
                                Aktifleştir
                              </>
                            )}
                          </button>
                        )}
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        </div>
      )}

      <ConfirmDialog
        isOpen={Boolean(targetUser)}
        onClose={() => setTargetUser(null)}
        onConfirm={handleConfirmToggle}
        title={targetUser?.isActive ? 'Kullanıcıyı Pasife Al' : 'Kullanıcıyı Aktifleştir'}
        message={
          targetUser
            ? `${targetUser.firstName} ${targetUser.lastName} (${targetUser.email}) hesabını ${
                targetUser.isActive ? 'pasife almak' : 'yeniden aktifleştirmek'
              } istediğinize emin misiniz?`
            : ''
        }
        confirmLabel={targetUser?.isActive ? 'Pasife Al' : 'Aktifleştir'}
        loading={updating}
      />
    </div>
  );
}
