import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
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
import type { OfficeDto, ResourceDto, ResourceType } from '../../types';
import { formatResourceType } from '../../utils/formatResourceType';

interface ResourceForm {
  name: string;
  description?: string;
  type: ResourceType;
  officeId: string;
  isActive: boolean;
}

export function AdminResourcesPage() {
  const [resources, setResources] = useState<ResourceDto[]>([]);
  const [offices, setOffices] = useState<OfficeDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [open, setOpen] = useState(false);
  const [editId, setEditId] = useState<string | null>(null);
  const [toast, setToast] = useState('');
  const { register, handleSubmit, reset, setValue, watch, formState } = useForm<ResourceForm>({
    defaultValues: { type: 'Desk', isActive: true },
  });

  const load = async () => {
    const [res, off] = await Promise.all([
      api.get<ResourceDto[]>('/api/resources?activeOnly=false'),
      api.get<OfficeDto[]>('/api/offices'),
    ]);
    setResources(res.data);
    setOffices(off.data);
    setLoading(false);
  };

  useEffect(() => {
    load();
  }, []);

  const openCreate = () => {
    setEditId(null);
    reset({ name: '', description: '', type: 'Desk', officeId: offices[0]?.id ?? '', isActive: true });
    setOpen(true);
  };

  const openEdit = (r: ResourceDto) => {
    setEditId(r.id);
    reset({ name: r.name, description: r.description ?? '', type: r.type, officeId: r.officeId, isActive: r.isActive });
    setOpen(true);
  };

  const save = handleSubmit(async (data) => {
    const payload = { ...data, description: data.description || null };
    if (editId) await api.put(`/api/resources/${editId}`, payload);
    else await api.post('/api/resources', payload);
    setOpen(false);
    setToast('Сохранено');
    load();
  });

  const remove = async (id: string) => {
    await api.delete(`/api/resources/${id}`);
    setToast('Удалено');
    load();
  };

  if (loading) return <CircularProgress />;

  return (
    <>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 2 }}>
        <Typography variant="h5">Управление ресурсами</Typography>
        <Button variant="contained" onClick={openCreate}>
          Добавить
        </Button>
      </Box>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Название</TableCell>
            <TableCell>Тип</TableCell>
            <TableCell>Офис</TableCell>
            <TableCell>Активен</TableCell>
            <TableCell />
          </TableRow>
        </TableHead>
        <TableBody>
          {resources.map((r) => (
            <TableRow key={r.id}>
              <TableCell>{r.name}</TableCell>
              <TableCell>{formatResourceType(r.type)}</TableCell>
              <TableCell>{r.officeName}</TableCell>
              <TableCell>{r.isActive ? 'Да' : 'Нет'}</TableCell>
              <TableCell>
                <Button size="small" onClick={() => openEdit(r)}>
                  Изменить
                </Button>
                <Button size="small" color="error" onClick={() => remove(r.id)}>
                  Удалить
                </Button>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>

      <Dialog open={open} onClose={() => setOpen(false)} fullWidth>
        <DialogTitle>{editId ? 'Редактирование' : 'Новый ресурс'}</DialogTitle>
        <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          <TextField label="Название" {...register('name', { required: true })} />
          <TextField label="Описание" {...register('description')} />
          <FormControl>
            <InputLabel>Тип</InputLabel>
            <Select label="Тип" value={watch('type')} onChange={(e) => setValue('type', e.target.value as ResourceType)}>
              <MenuItem value="Desk">Desk</MenuItem>
              <MenuItem value="MeetingRoom">MeetingRoom</MenuItem>
              <MenuItem value="Device">Device</MenuItem>
            </Select>
          </FormControl>
          <FormControl>
            <InputLabel>Офис</InputLabel>
            <Select label="Офис" value={watch('officeId')} onChange={(e) => setValue('officeId', e.target.value)}>
              {offices.map((o) => (
                <MenuItem key={o.id} value={o.id}>
                  {o.name} — {o.address}, этаж {o.floor}
                </MenuItem>
              ))}
            </Select>
          </FormControl>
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
