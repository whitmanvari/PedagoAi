import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { AlertCircle, KeyRound, PlusCircle } from 'lucide-react';
import Button from '../../components/common/Button';
import { joinClassroomSchema } from './classroomSchemas';

export default function JoinClassroomCard({ onJoin, loading }) {
  const [serverError, setServerError] = useState(null);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(joinClassroomSchema),
    defaultValues: { joinCode: '' },
  });

  const onSubmit = async ({ joinCode }) => {
    setServerError(null);
    const errorMessage = await onJoin(joinCode.trim().toUpperCase());
    if (errorMessage) {
      setServerError(errorMessage);
    } else {
      reset();
    }
  };

  return (
    <div className="rounded-2xl border border-emerald-200 bg-white p-6 shadow-sm">
      <div className="flex flex-col gap-5 lg:flex-row lg:items-center lg:justify-between">
        <div className="flex items-start gap-3.5">
          <div className="flex h-11 w-11 shrink-0 items-center justify-center rounded-xl bg-emerald-50 text-emerald-600">
            <KeyRound className="h-5 w-5" />
          </div>
          <div>
            <h2 className="text-base font-bold text-slate-900">Katılım Kodu ile Sınıfa Katıl</h2>
            <p className="mt-0.5 text-sm text-slate-600">
              Öğretmeninin paylaştığı 8 karakterlik sınıf kodunu girerek hemen katılabilirsin.
            </p>
          </div>
        </div>

        <form
          onSubmit={handleSubmit(onSubmit)}
          className="flex w-full flex-col gap-2.5 sm:flex-row lg:w-auto"
          noValidate
        >
          <div className="flex-1 sm:w-60">
            <input
              type="text"
              placeholder="Örn. AB3K7M9P"
              maxLength={16}
              className={`block w-full rounded-lg border bg-white px-3.5 py-2.5 font-mono text-sm font-semibold uppercase tracking-widest text-slate-900 placeholder:font-sans placeholder:font-normal placeholder:normal-case placeholder:tracking-normal placeholder:text-slate-400 focus:outline-none focus:ring-2 ${
                errors.joinCode || serverError
                  ? 'border-rose-400 focus:border-rose-500 focus:ring-rose-200'
                  : 'border-slate-300 focus:border-emerald-500 focus:ring-emerald-100'
              }`}
              {...register('joinCode')}
            />
          </div>
          <Button type="submit" loading={loading} className="bg-emerald-600 hover:bg-emerald-700 focus-visible:ring-emerald-500">
            <PlusCircle className="h-4 w-4" />
            Sınıfa Katıl
          </Button>
        </form>
      </div>

      {(errors.joinCode?.message || serverError) && (
        <div className="mt-3 flex items-center gap-2 text-xs font-medium text-rose-600">
          <AlertCircle className="h-4 w-4 shrink-0" />
          <span>{errors.joinCode?.message || serverError}</span>
        </div>
      )}
    </div>
  );
}
