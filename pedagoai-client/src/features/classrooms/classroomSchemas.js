import { z } from 'zod';

export const classroomFormSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, 'Sınıf adı zorunludur.')
    .max(150, 'Sınıf adı en fazla 150 karakter olabilir.'),
  subject: z
    .string()
    .trim()
    .min(1, 'Ders alanı zorunludur.')
    .max(100, 'Ders adı en fazla 100 karakter olabilir.'),
  gradeLevel: z
    .string()
    .trim()
    .min(1, 'Sınıf düzeyi zorunludur.')
    .max(50, 'Sınıf düzeyi en fazla 50 karakter olabilir.'),
  description: z
    .string()
    .trim()
    .max(1000, 'Açıklama en fazla 1000 karakter olabilir.')
    .optional()
    .or(z.literal('')),
  isSocraticAssistantEnabled: z.boolean().default(false),
});

export const joinClassroomSchema = z.object({
  joinCode: z
    .string()
    .trim()
    .min(6, 'Katılım kodu en az 6 karakter olmalıdır.')
    .max(16, 'Katılım kodu en fazla 16 karakter olabilir.')
    .regex(/^[a-zA-Z0-9]+$/, 'Katılım kodu yalnızca harf ve rakam içerebilir.'),
});
