import { useState, useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import {
  Box,
  Typography,
  Paper,
  TextField,
  Button,
  MenuItem,
  Alert,
} from '@mui/material';
import { UserLayout } from '../../layouts/UserLayout';
import { LoadingSpinner } from '../../components/LoadingSpinner';
import { ErrorMessage } from '../../components/ErrorMessage';
import { servicesApi } from '../../api/servicesApi';
import { userApi } from '../../api/userApi';
import { Service, CreateServiceRequest } from '../../types';

export const UserCreateRequest = () => {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const [services, setServices] = useState<Service[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [error, setError] = useState<string>('');
  const [success, setSuccess] = useState<string>('');

  const [formData, setFormData] = useState<CreateServiceRequest>({
    customerName: '',
    customerEmail: '',
    serviceId: 0,
    acCount: 1,
  });

  useEffect(() => {
    const fetchServices = async (): Promise<void> => {
      try {
        setIsLoading(true);
        setError('');
        const data = await servicesApi.getServices();
        setServices(data);
        
        // Pre-select service if provided in URL
        const serviceIdParam = searchParams.get('serviceId');
        if (serviceIdParam) {
          const serviceId = parseInt(serviceIdParam, 10);
          if (!isNaN(serviceId)) {
            setFormData((prev) => ({ ...prev, serviceId }));
          }
        }
      } catch (err: any) {
        setError(err.response?.data?.message || 'فشل تحميل الخدمات. يرجى المحاولة مرة أخرى.');
      } finally {
        setIsLoading(false);
      }
    };

    fetchServices();
  }, [searchParams]);

  const handleSubmit = async (e: React.FormEvent): Promise<void> => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setIsSubmitting(true);

    try {
      if (formData.serviceId === 0) {
        setError('يرجى اختيار خدمة');
        setIsSubmitting(false);
        return;
      }

      await userApi.createServiceRequest(formData);
      setSuccess('تم إنشاء طلب الخدمة بنجاح!');
      setTimeout(() => {
        navigate('/user/my-requests');
      }, 1500);
    } catch (err: any) {
      setError(err.response?.data?.message || 'فشل إنشاء طلب الخدمة. يرجى المحاولة مرة أخرى.');
    } finally {
      setIsSubmitting(false);
    }
  };

  if (isLoading) {
    return (
      <UserLayout>
        <LoadingSpinner />
      </UserLayout>
    );
  }

  return (
    <UserLayout>
      <Paper sx={{ p: 3, maxWidth: 600, mx: 'auto' }}>
        <Typography variant="h4" gutterBottom>
          طلب خدمة
        </Typography>

        {error && (
          <Box sx={{ mb: 2 }}>
            <ErrorMessage message={error} onClose={() => setError('')} />
          </Box>
        )}

        {success && (
          <Alert severity="success" sx={{ mb: 2 }}>
            {success}
          </Alert>
        )}

        <Box component="form" onSubmit={handleSubmit}>
          <TextField
            fullWidth
            label="اسم العميل"
            value={formData.customerName}
            onChange={(e) => setFormData({ ...formData, customerName: e.target.value })}
            margin="normal"
            required
          />
          <TextField
            fullWidth
            label="البريد الإلكتروني للعميل"
            type="email"
            value={formData.customerEmail}
            onChange={(e) => setFormData({ ...formData, customerEmail: e.target.value })}
            margin="normal"
            required
          />
          <TextField
            fullWidth
            select
            label="الخدمة"
            value={formData.serviceId}
            onChange={(e) => setFormData({ ...formData, serviceId: Number(e.target.value) })}
            margin="normal"
            required
          >
            <MenuItem value={0}>اختر خدمة</MenuItem>
            {services.map((service) => (
              <MenuItem key={service.id} value={service.id}>
                {service.name}
              </MenuItem>
            ))}
          </TextField>
          <TextField
            fullWidth
            label="عدد وحدات التكييف"
            type="number"
            value={formData.acCount}
            onChange={(e) => setFormData({ ...formData, acCount: parseInt(e.target.value, 10) || 1 })}
            margin="normal"
            required
            inputProps={{ min: 1 }}
          />
          <Button
            type="submit"
            fullWidth
            variant="contained"
            sx={{ mt: 3 }}
            disabled={isSubmitting}
          >
            {isSubmitting ? 'جاري إنشاء الطلب...' : 'إنشاء الطلب'}
          </Button>
        </Box>
      </Paper>
    </UserLayout>
  );
};
