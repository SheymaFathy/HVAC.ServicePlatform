import { useState, useEffect } from 'react';
import { Box, Typography, Paper, Grid, Card, CardContent } from '@mui/material';
import { Assignment as AssignmentIcon, Build as BuildIcon, Person as PersonIcon, CheckCircle as CheckCircleIcon } from '@mui/icons-material';
import { AdminLayout } from '../layouts/AdminLayout';
import { LoadingSpinner } from '../components/LoadingSpinner';
import { ErrorMessage } from '../components/ErrorMessage';
import { adminApi } from '../api/adminApi';
import { servicesApi } from '../api/servicesApi';
import { AdminRequestResponse, RequestStatus } from '../types';

export const AdminDashboard = () => {
  const [stats, setStats] = useState({
    totalRequests: 0,
    pendingRequests: 0,
    inProgressRequests: 0,
    completedRequests: 0,
    totalServices: 0,
  });
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    const fetchStats = async (): Promise<void> => {
      try {
        setIsLoading(true);
        setError('');
        const [requests, services] = await Promise.all([
          adminApi.getRequests(),
          servicesApi.getServices(),
        ]);

        // Calculate statistics from fetched data (no backend stats endpoint)
        const pendingRequests = requests.filter((r) => {
          const status = typeof r.status === 'string' ? r.status : (RequestStatus[r.status] || '');
          return status === 'Pending' || status === '0' || r.status === RequestStatus.Pending;
        }).length;
        const inProgressRequests = requests.filter((r) => {
          const status = typeof r.status === 'string' ? r.status : (RequestStatus[r.status] || '');
          return status === 'InProgress' || status === '2' || r.status === RequestStatus.InProgress;
        }).length;
        const completedRequests = requests.filter((r) => {
          const status = typeof r.status === 'string' ? r.status : (RequestStatus[r.status] || '');
          return status === 'Completed' || status === '3' || r.status === RequestStatus.Completed;
        }).length;

        setStats({
          totalRequests: requests.length,
          pendingRequests,
          inProgressRequests,
          completedRequests,
          totalServices: services.length,
        });
      } catch (err: any) {
        setError(err.response?.data?.message || 'فشل تحميل بيانات لوحة التحكم. يرجى المحاولة مرة أخرى.');
      } finally {
        setIsLoading(false);
      }
    };

    fetchStats();
  }, []);

  if (isLoading) {
    return (
      <AdminLayout>
        <LoadingSpinner />
      </AdminLayout>
    );
  }

  return (
    <AdminLayout>
      <Typography variant="h4" gutterBottom>
        لوحة التحكم
      </Typography>

      {error && (
        <Box sx={{ mb: 2 }}>
          <ErrorMessage message={error} onClose={() => setError('')} />
        </Box>
      )}

      <Grid container spacing={3} sx={{ mt: 2 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" mb={2}>
                <AssignmentIcon sx={{ fontSize: 40, color: 'primary.main', ml: 2 }} />
                <Box>
                  <Typography variant="h4">{stats.totalRequests}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    إجمالي الطلبات
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" mb={2}>
                <PersonIcon sx={{ fontSize: 40, color: 'warning.main', ml: 2 }} />
                <Box>
                  <Typography variant="h4">{stats.pendingRequests}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    الطلبات المعلقة
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" mb={2}>
                <BuildIcon sx={{ fontSize: 40, color: 'info.main', ml: 2 }} />
                <Box>
                  <Typography variant="h4">{stats.inProgressRequests}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    قيد التنفيذ
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" mb={2}>
                <CheckCircleIcon sx={{ fontSize: 40, color: 'success.main', ml: 2 }} />
                <Box>
                  <Typography variant="h4">{stats.completedRequests}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    مكتملة
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" mb={2}>
                <BuildIcon sx={{ fontSize: 40, color: 'secondary.main', ml: 2 }} />
                <Box>
                  <Typography variant="h4">{stats.totalServices}</Typography>
                  <Typography variant="body2" color="text.secondary">
                    إجمالي الخدمات
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </AdminLayout>
  );
};
