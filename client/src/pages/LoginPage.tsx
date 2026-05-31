import {
  Alert,
  Box,
  Button,
  Paper,
  TextField,
  Typography,
} from "@mui/material";
import { useForm } from "react-hook-form";
import { Link, useNavigate } from "react-router-dom";
import { api } from "../api/client";
import { useAuthStore } from "../store/authStore";
import type { AuthResponse } from "../types";
import { useState } from "react";

interface Form {
  email: string;
  password: string;
}

export function LoginPage() {
  const navigate = useNavigate();
  const setSession = useAuthStore((s) => s.setSession);
  const [error, setError] = useState("");
  const { register, handleSubmit, formState } = useForm<Form>();

  const onSubmit = handleSubmit(async (data) => {
    setError("");
    try {
      const res = await api.post<AuthResponse>("/api/auth/login", data);
      setSession(res.data);
      navigate("/");
    } catch {
      setError("Неверный email или пароль");
    }
  });

  return (
    <Box
      sx={{
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        minHeight: "100vh",
        p: 2,
      }}
    >
      <Paper sx={{ p: 4, width: "100%", maxWidth: 420 }}>
        <Typography variant="h5" gutterBottom>
          Вход в OfficeSpace
        </Typography>
        {error && (
          <Alert severity="error" sx={{ mb: 2 }}>
            {error}
          </Alert>
        )}
        <Box
          component="form"
          onSubmit={onSubmit}
          sx={{ display: "flex", flexDirection: "column", gap: 2 }}
        >
          <TextField
            label="Email"
            {...register("email", {
              required: "Укажите email",
              pattern: { value: /^\S+@\S+$/i, message: "Некорректный email" },
            })}
            error={!!formState.errors.email}
            helperText={formState.errors.email?.message}
          />
          <TextField
            label="Пароль"
            type="password"
            {...register("password", { required: "Укажите пароль" })}
            error={!!formState.errors.password}
            helperText={formState.errors.password?.message}
          />
          <Button
            type="submit"
            variant="contained"
            disabled={formState.isSubmitting}
          >
            Войти
          </Button>
        </Box>
        <Typography variant="body2" sx={{ mt: 2 }}>
          Нет аккаунта? <Link to="/register">Регистрация</Link>
        </Typography>
      </Paper>
    </Box>
  );
}
