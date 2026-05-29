import {
  Alert,
  Box,
  Button,
  Card,
  CardActions,
  CardContent,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Snackbar,
  TextField,
  Typography,
} from '@mui/material';
import { DateTimePicker } from '@mui/x-date-pickers/DateTimePicker';
import axios from 'axios';
import dayjs, { type Dayjs } from 'dayjs';
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { api } from '../api/client';
import type { ResourceDto } from '../types';
import { formatResourceType } from '../utils/formatResourceType';

export function ResourcesPage() {
  const [resources, setResources] = useState<ResourceDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [selected, setSelected] = useState<ResourceDto | null>(null);
  const [start, setStart] = useState<Dayjs | null>(dayjs().add(1, 'hour').minute(0));
  const [end, setEnd] = useState<Dayjs | null>(dayjs().add(2, 'hour').minute(0));
  const [notes, setNotes] = useState('');
  const [toast, setToast] = useState<{ msg: string; ok: boolean } | null>(null);
  const { handleSubmit, formState, reset } = useForm();

  useEffect(() => {
    api
      .get<ResourceDto[]>('/api/resources')
      .then((r) => setResources(r.data))
      .finally(() => setLoading(false));
  }, []);

  const book = handleSubmit(async () => {
    if (!selected || !start || !end) return;
    if (!end.isAfter(start)) {
      setToast({ msg: 'Время окончания должно быть позже начала', ok: false });
      return;
    }
    const hours = end.diff(start, 'hour', true);
    if (hours > 12) {
      setToast({ msg: `Слишком долгий интервал (${hours.toFixed(1)} ч). Максимум — 12 часов.`, ok: false });
      return;
    }
    try {
      await api.post('/api/bookings', {
        resourceId: selected.id,
        startUtc: start.toISOString(),
        endUtc: end.toISOString(),
        notes: notes || null,
      });
      setToast({ msg: 'Бронирование создано', ok: true });
      setSelected(null);
      reset();
    } catch (e) {
      let msg = 'Не удалось забронировать';
      if (axios.isAxiosError(e)) {
        const data = e.response?.data as { title?: string; errors?: Record<string, string[]> };
        if (data?.errors) {
          msg = Object.values(data.errors).flat().join(' ') || data.title || msg;
        } else if (data?.title) {
          msg = data.title;
        }
      }
      setToast({ msg, ok: false });
    }
  });

  if (loading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', p: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  return (
    <>
      <Typography variant="h5" gutterBottom>
        Доступные ресурсы
      </Typography>
      <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', sm: '1fr 1fr', md: '1fr 1fr 1fr' }, gap: 2 }}>
        {resources.map((r) => (
          <Card key={r.id}>
              <CardContent>
                <Typography variant="h6">{r.name}</Typography>
                <Typography color="text.secondary">{formatResourceType(r.type)}</Typography>
                <Typography variant="body2">{r.officeName}</Typography>
                {r.description && <Typography variant="body2">{r.description}</Typography>}
              </CardContent>
              <CardActions>
                <Button size="small" onClick={() => setSelected(r)}>
                  Забронировать
                </Button>
              </CardActions>
          </Card>
        ))}
      </Box>

      <Dialog open={!!selected} onClose={() => setSelected(null)} fullWidth maxWidth="sm">
        <DialogTitle>Бронирование: {selected?.name}</DialogTitle>
        <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          <DateTimePicker label="Начало" value={start} onChange={setStart} />
          <DateTimePicker label="Окончание" value={end} onChange={setEnd} />
          <TextField label="Комментарий" value={notes} onChange={(e) => setNotes(e.target.value)} multiline />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setSelected(null)}>Отмена</Button>
          <Button variant="contained" onClick={book} disabled={formState.isSubmitting}>
            Подтвердить
          </Button>
        </DialogActions>
      </Dialog>

      <Snackbar open={!!toast} autoHideDuration={4000} onClose={() => setToast(null)}>
        <Alert severity={toast?.ok ? 'success' : 'error'}>{toast?.msg}</Alert>
      </Snackbar>
    </>
  );
}
