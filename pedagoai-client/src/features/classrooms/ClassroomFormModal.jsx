import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { AlertCircle } from 'lucide-react';
import Modal from '../../components/common/Modal';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import { classroomFormSchema } from './classroomSchemas';

export default function ClassroomFormModal({
  isOpen,
  onClose,
  onSubmitForm,
  initialValues = null,
  loading = false,
}) {
  const isEditMode = Boolean(initialValues);
  const [serverError, setServerError] = useState(null);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(classroomFormSchema),
    defaultValues: {
      name: '',
      subject: '',
      gradeLevel: '',
      description: '',
      isSocraticAssistantEnabled: false,
    },
  });

  useEffect(() => {
    if (isOpen) {
      setServerError(null);
      reset({
        name: initialValues?.name || '',
        subject: initialValues?.subject || '',
        gradeLevel: initialValues?.gradeLevel || '',
        description: initialValues?.description || '',
        isSocraticAssistantEnabled: Boolean(initialValues?.isSocraticAssistantEnabled),
      });
    }
  }, [isOpen, initialValues, reset]);

  const handleFormSubmit = async (values) => {
    setServerError(null);
    const errorMessage = await onSubmitForm({
      ...values,
      description: values.description?.trim() || null,
    });
    if (errorMessage) {
      setServerError(errorMessage);
    }
  };

  return (
    <Modal
      isOpen={isOpen}
      onClose={onClose}
      title={isEditMode ? 'Sınıfı Düzenle' : 'Yeni Sınıf Oluştur'}
      subtitle={
        isEditMode
          ? 'Sınıf bilgilerini ve Sokratik asistan ayarını güncelleyin.'
          : 'Sınıf oluşturduğunuzda öğrencileriniz için benzersiz bir katılım kodu üretilir.'
      }
    >
      <form onSubmit={handleSubmit(handleFormSubmit)} className="space-y-4" noValidate>
        {serverError && (
          <div className="flex items-start gap-2 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-sm text-rose-800">
            <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
            <span>{serverError}</span>
          </div>
        )}

        <Input
          id="classroom-name"
          label="Sınıf Adı"
          placeholder="Örn. 10-A Matematik"
          error={errors.name?.message}
          {...register('name')}
        />

        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <Input
            id="classroom-subject"
            label="Ders"
            placeholder="Örn. Matematik"
            error={errors.subject?.message}
            {...register('subject')}
          />
          <Input
            id="classroom-grade"
            label="Sınıf Düzeyi"
            placeholder="Örn. 10. Sınıf"
            error={errors.gradeLevel?.message}
            {...register('gradeLevel')}
          />
        </div>

        <div className="space-y-1.5">
          <label htmlFor="classroom-description" className="block text-sm font-medium text-slate-700">
            Açıklama (Opsiyonel)
          </label>
          <textarea
            id="classroom-description"
            rows={3}
            placeholder="Ders kapsamı veya dönem notları..."
            className={`block w-full rounded-lg border bg-white px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:outline-none focus:ring-2 ${
              errors.description
                ? 'border-rose-400 focus:border-rose-500 focus:ring-rose-200'
                : 'border-slate-300 focus:border-indigo-500 focus:ring-indigo-100'
            }`}
            {...register('description')}
          />
          {errors.description && (
            <p className="text-xs font-medium text-rose-600">{errors.description.message}</p>
          )}
        </div>

        <label className="flex cursor-pointer items-start gap-3 rounded-xl border border-slate-200 bg-slate-50 p-3.5">
          <input
            type="checkbox"
            className="mt-0.5 h-4 w-4 rounded border-slate-300 text-indigo-600 focus:ring-indigo-500"
            {...register('isSocraticAssistantEnabled')}
          />
          <div>
            <span className="block text-sm font-semibold text-slate-800">
              Sokratik AI Öğrenme Asistanına İzin Ver
            </span>
            <span className="mt-0.5 block text-xs text-slate-500">
              Etkinleştirildiğinde, izin verdiğiniz etkinliklerde öğrenciler yönlendirici ipuçları
              alabilir.
            </span>
          </div>
        </label>

        <div className="flex items-center justify-end gap-3 pt-2">
          <Button variant="secondary" onClick={onClose} disabled={loading}>
            Vazgeç
          </Button>
          <Button type="submit" loading={loading}>
            {isEditMode ? 'Değişiklikleri Kaydet' : 'Sınıfı Oluştur'}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
