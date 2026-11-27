import { z } from 'zod';

export const loginSchema = z.object({
  email: z
    .string()
    .trim()
    .min(1, 'E-posta adresi zorunludur.')
    .email('Geçerli bir e-posta adresi giriniz.'),
  password: z.string().min(1, 'Parola zorunludur.'),
});

export const registerSchema = z
  .object({
    firstName: z
      .string()
      .trim()
      .min(1, 'Ad alanı zorunludur.')
      .max(100, 'Ad en fazla 100 karakter olabilir.'),
    lastName: z
      .string()
      .trim()
      .min(1, 'Soyad alanı zorunludur.')
      .max(100, 'Soyad en fazla 100 karakter olabilir.'),
    email: z
      .string()
      .trim()
      .min(1, 'E-posta adresi zorunludur.')
      .email('Geçerli bir e-posta adresi giriniz.'),
    role: z.enum(['Teacher', 'Student'], {
      errorMap: () => ({ message: 'Lütfen Öğretmen veya Öğrenci rolünü seçiniz.' }),
    }),
    password: z
      .string()
      .min(8, 'Parola en az 8 karakter olmalıdır.')
      .regex(/[A-Z]/, 'Parola en az bir büyük harf içermelidir.')
      .regex(/[a-z]/, 'Parola en az bir küçük harf içermelidir.')
      .regex(/[0-9]/, 'Parola en az bir rakam içermelidir.')
      .regex(/[^a-zA-Z0-9]/, 'Parola en az bir özel karakter içermelidir.'),
    confirmPassword: z.string().min(1, 'Parola tekrarı zorunludur.'),
  })
  .refine((data) => data.password === data.confirmPassword, {
    message: 'Parolalar birbiriyle eşleşmiyor.',
    path: ['confirmPassword'],
  });
