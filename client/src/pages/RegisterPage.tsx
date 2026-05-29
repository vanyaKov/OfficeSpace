import { Alert, Box, Button, Paper, TextField, Typography } from '@mui/material';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from 'react-router-dom';
import axios from 'axios';
import { api } from '../api/client';
import { useAuthStore } from '../store/authStore';
import type { AuthResponse } from '../types';
import { useState } from 'react';

interface Form {
  email: string;
  password: string;
  fullName: string;
}

export function RegisterPage() {
  const navigate = useNavigate();
  const setSession = useAuthStore((s) => s.setSession);
  const [error, setError] = useState('');
  const { register, handleSubmit, formState } = useForm<Form>();

  const onSubmit = handleSubmit(async (data) => {
    setError('');
    try {
      const res = await api.post<AuthResponse>('/api/auth/register', data);
      setSession(res.data);
      navigate('/');
    } catch (e) {
      if (axios.isAxiosError(e)) {
        const data = e.response?.data as { title?: string; errors?: Record<string, string[]> };
        if (data?.errors) {
          const messages = Object.values(data.errors).flat();
          setError(messages.join(' ') || data.title || 'Ошибка регистрации');
        } else {
          setError(data?.title ?? 'Не удалось зарегистрироваться');
        }
      } else {
        setError('Не удалось подключиться к серверу');
      }
    }
  });

  return (
    <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '100vh', p: 2 }}>
      <Paper sx={{ p: 4, width: '100%', maxWidth: 420 }}>
        <Typography variant="h5" gutterBottom>
          Регистрация
        </Typography>
        {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
        <Box component="form" onSubmit={onSubmit} sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
          <TextField label="ФИО" {...register('fullName', { required: 'Укажите имя', minLength: { value: 2, message: 'Минимум 2 символа' } })} error={!!formState.errors.fullName} helperText={formState.errors.fullName?.message} />
          <TextField label="Email" {...register('email', { required: 'Укажите email', pattern: { value: /^\S+@\S+$/i, message: 'Некорректный email' } })} error={!!formState.errors.email} helperText={formState.errors.email?.message} />
          <TextField label="Пароль" type="password" {...register('password', { required: 'Укажите пароль', minLength: { value: 8, message: 'Минимум 8 символов' } })} error={!!formState.errors.password} helperText={formState.errors.password?.message} />
          <Button type="submit" variant="contained" disabled={formState.isSubmitting}>Создать аккаунт</Button>
        </Box>
        <Typography variant="body2" sx={{ mt: 2 }}>
          Уже есть аккаунт? <Link to="/login">Войти</Link>
        </Typography>
      </Paper>
    </Box>
  );
}
