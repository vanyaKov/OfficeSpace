import {
  AppBar,
  Box,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemText,
  Toolbar,
  Typography,
  useMediaQuery,
  useTheme,
} from '@mui/material';
import MenuIcon from '@mui/icons-material/Menu';
import { useState } from 'react';
import { Link, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { useAuthStore } from '../../store/authStore';

const drawerWidth = 240;

export function AppLayout() {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));
  const [open, setOpen] = useState(!isMobile);
  const { user, isAdmin, logout } = useAuthStore();
  const location = useLocation();
  const navigate = useNavigate();

  const links = [
    { to: '/', label: 'Ресурсы' },
    { to: '/bookings', label: 'Мои брони' },
    ...(isAdmin
      ? [
          { to: '/admin/offices', label: 'Админ: офисы' },
          { to: '/admin/resources', label: 'Админ: ресурсы' },
          { to: '/admin/bookings', label: 'Админ: брони' },
          { to: '/admin/users', label: 'Админ: пользователи' },
        ]
      : []),
  ];

  const drawer = (
    <Box sx={{ pt: 2 }}>
      <Typography variant="subtitle2" sx={{ px: 2, pb: 1, color: 'text.secondary' }}>
        OfficeSpace
      </Typography>
      <List>
        {links.map((l) => (
          <ListItemButton
            key={l.to}
            component={Link}
            to={l.to}
            selected={location.pathname === l.to}
            onClick={() => isMobile && setOpen(false)}
          >
            <ListItemText primary={l.label} />
          </ListItemButton>
        ))}
      </List>
    </Box>
  );

  return (
    <Box sx={{ display: 'flex', minHeight: '100vh' }}>
      <AppBar position="fixed" sx={{ zIndex: (t) => t.zIndex.drawer + 1 }}>
        <Toolbar>
          {isMobile && (
            <IconButton color="inherit" edge="start" onClick={() => setOpen((v) => !v)} sx={{ mr: 1 }}>
              <MenuIcon />
            </IconButton>
          )}
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            {user?.fullName ?? 'OfficeSpace'}
          </Typography>
          <Typography
            variant="body2"
            sx={{ cursor: 'pointer', mr: 2 }}
            onClick={() => {
              logout();
              navigate('/login');
            }}
          >
            Выйти
          </Typography>
        </Toolbar>
      </AppBar>
      <Drawer
        variant={isMobile ? 'temporary' : 'persistent'}
        open={open}
        onClose={() => setOpen(false)}
        sx={{
          width: drawerWidth,
          flexShrink: 0,
          [`& .MuiDrawer-paper`]: { width: drawerWidth, boxSizing: 'border-box' },
        }}
      >
        <Toolbar />
        {drawer}
      </Drawer>
      <Box component="main" sx={{ flexGrow: 1, p: 3, width: { md: `calc(100% - ${drawerWidth}px)` } }}>
        <Toolbar />
        <Outlet />
      </Box>
    </Box>
  );
}
