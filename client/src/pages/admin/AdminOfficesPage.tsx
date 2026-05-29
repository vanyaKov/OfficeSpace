import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Snackbar,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from '@mui/material';
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { api } from '../../api/client';
import type { OfficeDto } from '../../types';

interface OfficeForm {
  name: string;
  address: string;
  floor: number;
}

export function AdminOfficesPage() {
  const [offices, setOffices] = useState<OfficeDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [open, setOpen] = useState(false);
  const [editId, setEditId] = useState<string | null>(null);
  const [toast, setToast] = useState('');
  const { register, handleSubmit, reset, formState } = useForm<OfficeForm>({
    defaultValues: { name: '', address: '', floor: 1 },
  });

  const load = async () => {
    const res = await api.get<OfficeDto[]>('/api/offices');
    setOffices(res.data);
    setLoading(false);
  };

  useEffect(() => {
    load();
  }, []);

  const openCreate = () => {
    setEditId(null);
    reset({ name: '', address: '', floor: 1 });
    setOpen(true);
  };

  const openEdit = (o: OfficeDto) => {
    setEditId(o.id);
    reset({ name: o.name, address: o.address, floor: o.floor });
    setOpen(true);
  };

  const save = handleSubmit(async (data) => {
    const payload = { ...data, floor: Number(data.floor) };
    if (editId) await api.put(`/api/offices/${editId}`, payload);
    else await api.post('/api/offices', payload);
    setOpen(false);
    setToast('Сохранено');
    load();
  });

  if (loading) return <CircularProgress />;

  return (
    <>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 2 }}>
        <Typography variant="h5">Офисы</Typography>
        <Button variant="contained" onClick={openCreate}>
          Добавить офис
        </Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Название</TableCell>
            <TableCell>Адрес</TableCell>
            <TableCell>Этаж</TableCell>
            <TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {offices.map((o) => (
            <TableRow key={o.id}>
              <TableCell>{o.name}</TableCell>
              <TableCell>{o.address}</TableCell>
              <TableCell>{o.floor}</TableCell>
              <TableCell>
                <Button size="small" onClick={() => openEdit(o)}>
                  Изменить
                </Button>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>

      <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="sm">
        <DialogTitle>{editId ? 'Редактирование офиса' : 'Новый офис'}</DialogTitle>
        <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          <TextField label="Название" {...register('name', { required: true })} />
          <TextField label="Адрес" {...register('address', { required: true })} />
          <TextField
            label="Этаж"
            type="number"
            {...register('floor', { required: true, valueAsNumber: true })}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpen(false)}>Отмена</Button>
          <Button variant="contained" onClick={save} disabled={formState.isSubmitting}>
            Сохранить
          </Button>
        </DialogActions>
      </Dialog>

      <Snackbar open={!!toast} autoHideDuration={3000} onClose={() => setToast('')}>
        <Alert severity="success">{toast}</Alert>
      </Snackbar>
    </>
  );
}
