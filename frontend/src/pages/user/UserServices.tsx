import { useState, useEffect } from 'react';
import {
  Box,
  Typography,
  Paper,
  Grid,
  Card,
  CardContent,
  CardActions,
  Button,
} from '@mui/material';
import { UserLayout } from '../../layouts/UserLayout';
import { LoadingSpinner } from '../../components/LoadingSpinner';
import { ErrorMessage } from '../../components/ErrorMessage';
import { EmptyState } from '../../components/EmptyState';
import { servicesApi } from '../../api/servicesApi';
import { Service } from '../../types';
import { useNavigate } from 'react-router-dom';

export const UserServices = () => {
  const [services, setServices] = useState<Service[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');
  const navigate = useNavigate();

  useEffect(() => {
    const fetchServices = async (): Promise<void> => {
      try {
        setIsLoading(true);
        setError('');
        const data = await servicesApi.getServices();
        setServices(data);
      } catch (err: any) {
        setError(err.response?.data?.message || 'فشل تحميل الخدمات. يرجى المحاولة مرة أخرى.');
      } finally {
        setIsLoading(false);
      }
    };

    fetchServices();
  }, []);

  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
    }).format(amount);
  };

  return (
    <UserLayout>
      <Paper sx={{ p: 3 }}>
        <Typography variant="h4" gutterBottom>
          الخدمات المتاحة
        </Typography>

        {error && (
          <Box sx={{ mb: 2 }}>
            <ErrorMessage message={error} onClose={() => setError('')} />
          </Box>
        )}

        {isLoading ? (
          <LoadingSpinner />
        ) : services.length === 0 ? (
          <EmptyState message="لا توجد خدمات متاحة" />
        ) : (
          <Grid container spacing={3} sx={{ mt: 2 }}>
            {services.map((service) => (
              <Grid item xs={12} sm={6} md={4} key={service.id}>
                <Card sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
                  <CardContent sx={{ flexGrow: 1 }}>
                    <Typography variant="h6" gutterBottom>
                      {service.nameAr}
                    </Typography>
                    <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
                      {service.nameEn}
                    </Typography>
                    <Typography variant="body1" sx={{ fontWeight: 'bold' }}>
                      السعر الأساسي: {formatCurrency(service.basePrice)}
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                      الكود: {service.code}
                    </Typography>
                  </CardContent>
                  <CardActions>
                    <Button
                      size="small"
                      variant="contained"
                      onClick={() => navigate(`/user/request?serviceId=${service.id}`)}
                    >
                      طلب هذه الخدمة
                    </Button>
                  </CardActions>
                </Card>
              </Grid>
            ))}
          </Grid>
        )}
      </Paper>
    </UserLayout>
  );
};
