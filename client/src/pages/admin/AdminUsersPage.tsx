import {
  CircularProgress,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  Snackbar,
  Alert,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material';
import { useEffect, useState } from 'react';
import { api } from '../../api/client';
import type { UserDto } from '../../types';

export function AdminUsersPage() {
  const [users, setUsers] = useState<UserDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');

  const load = () =>
    api
      .get<UserDto[]>('/api/users')
      .then((r) => setUsers(r.data))
      .finally(() => setLoading(false));

  useEffect(() => {
    load();
  }, []);

  const changeRole = async (id: string, roleName: string) => {
    await api.put(`/api/users/${id}/role`, { roleName });
    setToast('Роль обновлена');
    load();
  };

  if (loading) return <CircularProgress />;

  return (
    <>
      <Typography variant="h5" gutterBottom>
        Пользователи
      </Typography>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Email</TableCell>
            <TableCell>Имя</TableCell>
            <TableCell>Роль</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {users.map((u) => (
            <TableRow key={u.id}>
              <TableCell>{u.email}</TableCell>
              <TableCell>{u.fullName}</TableCell>
              <TableCell>
                <FormControl size="small" sx={{ minWidth: 120 }}>
                  <InputLabel>Роль</InputLabel>
                  <Select
                    label="Роль"
                    value={u.roles[0] ?? 'User'}
                    onChange={(e) => changeRole(u.id, e.target.value)}
                  >
                    <MenuItem value="User">User</MenuItem>
                    <MenuItem value="Admin">Admin</MenuItem>
                  </Select>
                </FormControl>
              </TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
      <Snackbar open={!!toast} autoHideDuration={3000} onClose={() => setToast('')}>
        <Alert severity="success">{toast}</Alert>
      </Snackbar>
    </>
  );
}
