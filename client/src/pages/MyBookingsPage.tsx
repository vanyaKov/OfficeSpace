import { Alert, Box, Button, CircularProgress, Snackbar, Table, TableBody, TableCell, TableHead, TableRow, Typography } from '@mui/material';
import { useEffect, useState } from 'react';
import { api } from '../api/client';
import type { BookingDto } from '../types';

export function MyBookingsPage() {
  const [bookings, setBookings] = useState<BookingDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [toast, setToast] = useState('');

  const load = () =>
    api
      .get<BookingDto[]>('/api/bookings/my')
      .then((r) => setBookings(r.data))
      .finally(() => setLoading(false));

  useEffect(() => {
    load();
  }, []);

  const cancel = async (id: string) => {
    await api.post(`/api/bookings/${id}/cancel`);
    setToast('Бронь отменена');
    load();
  };

  if (loading) return <CircularProgress />;

  return (
    <>
      <Typography variant="h5" gutterBottom>
        Мои бронирования
      </Typography>
      <Box sx={{ overflowX: 'auto' }}>
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>Ресурс</TableCell>
              <TableCell>Начало (UTC)</TableCell>
              <TableCell>Конец (UTC)</TableCell>
              <TableCell>Статус</TableCell>
              <TableCell />
            </TableRow>
          </TableHead>
          <TableBody>
            {bookings.map((b) => (
              <TableRow key={b.id}>
                <TableCell>
                  {b.resourceName} ({b.resourceType})
                </TableCell>
                <TableCell>{new Date(b.startUtc).toLocaleString()}</TableCell>
                <TableCell>{new Date(b.endUtc).toLocaleString()}</TableCell>
                <TableCell>{b.isCancelled ? 'Отменена' : 'Активна'}</TableCell>
                <TableCell>
                  {!b.isCancelled && (
                    <Button size="small" color="error" onClick={() => cancel(b.id)}>
                      Отменить
                    </Button>
                  )}
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </Box>
      <Snackbar open={!!toast} autoHideDuration={3000} onClose={() => setToast('')}>
        <Alert severity="success">{toast}</Alert>
      </Snackbar>
    </>
  );
}
