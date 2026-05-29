import { CircularProgress, Table, TableBody, TableCell, TableHead, TableRow, Typography } from '@mui/material';
import { useEffect, useState } from 'react';
import { api } from '../../api/client';
import type { BookingDto } from '../../types';

export function AdminBookingsPage() {
  const [bookings, setBookings] = useState<BookingDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api
      .get<BookingDto[]>('/api/bookings?activeOnly=false')
      .then((r) => setBookings(r.data))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <CircularProgress />;

  return (
    <>
      <Typography variant="h5" gutterBottom>
        Все бронирования
      </Typography>
      <Table size="small">
        <TableHead>
          <TableRow>
            <TableCell>Сотрудник</TableCell>
            <TableCell>Ресурс</TableCell>
            <TableCell>Начало</TableCell>
            <TableCell>Конец</TableCell>
            <TableCell>Статус</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {bookings.map((b) => (
            <TableRow key={b.id}>
              <TableCell>{b.userFullName}</TableCell>
              <TableCell>{b.resourceName}</TableCell>
              <TableCell>{new Date(b.startUtc).toLocaleString()}</TableCell>
              <TableCell>{new Date(b.endUtc).toLocaleString()}</TableCell>
              <TableCell>{b.isCancelled ? 'Отменена' : 'Активна'}</TableCell>
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </>
  );
}
