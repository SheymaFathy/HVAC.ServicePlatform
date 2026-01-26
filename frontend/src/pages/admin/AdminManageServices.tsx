import { useState, useEffect } from 'react';
import {
  Box,
  Typography,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Button,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Alert,
} from '@mui/material';
import { Edit as EditIcon, Delete as DeleteIcon, Add as AddIcon } from '@mui/icons-material';
import { AdminLayout } from '../../layouts/AdminLayout';
import { LoadingSpinner } from '../../components/LoadingSpinner';
import { EmptyState } from '../../components/EmptyState';
import { ErrorMessage } from '../../components/ErrorMessage';
import { servicesApi, CreateServiceDto, UpdateServiceDto } from '../../api/servicesApi';
import { Service } from '../../types';

export const AdminManageServices = () => {
  const [services, setServices] = useState<Service[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');
  const [success, setSuccess] = useState<string>('');
  const [dialogOpen, setDialogOpen] = useState<boolean>(false);
  const [editingService, setEditingService] = useState<Service | null>(null);
  const [formData, setFormData] = useState<CreateServiceDto & { isActive?: boolean }>({
    code: '',
    nameAr: '',
    nameEn: '',
    descriptionAr: '',
    descriptionEn: '',
    basePrice: 0,
  });

  useEffect(() => {
    fetchServices();
  }, []);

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

  const handleOpenDialog = (service?: Service): void => {
    if (service) {
      setEditingService(service);
      setFormData({
        code: service.code,
        nameAr: service.nameAr,
        nameEn: service.nameEn,
        descriptionAr: '', // Not in response, will be empty
        descriptionEn: '', // Not in response, will be empty
        basePrice: service.basePrice,
        isActive: service.isActive,
      });
    } else {
      setEditingService(null);
      setFormData({
        code: '',
        nameAr: '',
        nameEn: '',
        descriptionAr: '',
        descriptionEn: '',
        basePrice: 0,
      });
    }
    setDialogOpen(true);
  };

  const handleCloseDialog = (): void => {
    setDialogOpen(false);
    setEditingService(null);
    setFormData({
      code: '',
      nameAr: '',
      nameEn: '',
      descriptionAr: '',
      descriptionEn: '',
      basePrice: 0,
    });
  };

  const handleSubmit = async (): Promise<void> => {
    try {
      setError('');
      setSuccess('');
      if (editingService) {
        const updateData: UpdateServiceDto = {
          nameAr: formData.nameAr,
          nameEn: formData.nameEn,
          descriptionAr: formData.descriptionAr,
          descriptionEn: formData.descriptionEn,
          basePrice: formData.basePrice,
          isActive: formData.isActive ?? true,
        };
        await servicesApi.updateService(editingService.id, updateData);
        setSuccess('تم تحديث الخدمة بنجاح!');
      } else {
        const createData: CreateServiceDto = {
          code: formData.code,
          nameAr: formData.nameAr,
          nameEn: formData.nameEn,
          descriptionAr: formData.descriptionAr,
          descriptionEn: formData.descriptionEn,
          basePrice: formData.basePrice,
        };
        await servicesApi.createService(createData);
        setSuccess('تم إنشاء الخدمة بنجاح!');
      }
      handleCloseDialog();
      fetchServices();
    } catch (err: any) {
      setError(err.response?.data?.message || 'فشل حفظ الخدمة. يرجى المحاولة مرة أخرى.');
    }
  };

  const handleDelete = async (id: number): Promise<void> => {
    if (!window.confirm('هل أنت متأكد من أنك تريد حذف هذه الخدمة؟')) {
      return;
    }

    try {
      setError('');
      setSuccess('');
      await servicesApi.deleteService(id);
        setSuccess('تم حذف الخدمة بنجاح!');
      fetchServices();
    } catch (err: any) {
      setError(err.response?.data?.message || 'فشل حذف الخدمة. يرجى المحاولة مرة أخرى.');
    }
  };

  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
    }).format(amount);
  };

  return (
    <AdminLayout>
      <Paper sx={{ p: 3 }}>
        <Box display="flex" justifyContent="space-between" alignItems="center" mb={3}>
          <Typography variant="h4">إدارة الخدمات</Typography>
          <Button
            variant="contained"
            endIcon={<AddIcon />}
            onClick={() => handleOpenDialog()}
          >
            إضافة خدمة
          </Button>
        </Box>

        {error && (
          <Box sx={{ mb: 2 }}>
            <ErrorMessage message={error} onClose={() => setError('')} />
          </Box>
        )}

        {success && (
          <Alert severity="success" sx={{ mb: 2 }} onClose={() => setSuccess('')}>
            {success}
          </Alert>
        )}

        {isLoading ? (
          <LoadingSpinner />
        ) : services.length === 0 ? (
          <EmptyState message="لا توجد خدمات متاحة" />
        ) : (
          <TableContainer>
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell>الرقم</TableCell>
                  <TableCell>الكود</TableCell>
                  <TableCell>الاسم (عربي)</TableCell>
                  <TableCell>الاسم (إنجليزي)</TableCell>
                  <TableCell>السعر الأساسي</TableCell>
                  <TableCell>نشط</TableCell>
                  <TableCell>الإجراءات</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {services.map((service) => (
                  <TableRow key={service.id}>
                    <TableCell>{service.id}</TableCell>
                    <TableCell>{service.code}</TableCell>
                    <TableCell>{service.nameAr}</TableCell>
                    <TableCell>{service.nameEn}</TableCell>
                    <TableCell>{formatCurrency(service.basePrice)}</TableCell>
                    <TableCell>{service.isActive ? 'نعم' : 'لا'}</TableCell>
                    <TableCell>
                      <IconButton
                        color="primary"
                        onClick={() => handleOpenDialog(service)}
                        sx={{ ml: 1 }}
                      >
                        <EditIcon />
                      </IconButton>
                      <IconButton
                        color="error"
                        onClick={() => handleDelete(service.id)}
                      >
                        <DeleteIcon />
                      </IconButton>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
        )}

        <Dialog open={dialogOpen} onClose={handleCloseDialog} maxWidth="sm" fullWidth>
          <DialogTitle>{editingService ? 'تعديل الخدمة' : 'إضافة خدمة'}</DialogTitle>
          <DialogContent>
            {!editingService && (
              <TextField
                fullWidth
                label="الكود"
                value={formData.code}
                onChange={(e) => setFormData({ ...formData, code: e.target.value })}
                margin="normal"
                required
              />
            )}
            <TextField
              fullWidth
              label="الاسم (عربي)"
              value={formData.nameAr}
              onChange={(e) => setFormData({ ...formData, nameAr: e.target.value })}
              margin="normal"
              required
            />
            <TextField
              fullWidth
              label="الاسم (إنجليزي)"
              value={formData.nameEn}
              onChange={(e) => setFormData({ ...formData, nameEn: e.target.value })}
              margin="normal"
              required
            />
            <TextField
              fullWidth
              label="الوصف (عربي)"
              value={formData.descriptionAr}
              onChange={(e) => setFormData({ ...formData, descriptionAr: e.target.value })}
              margin="normal"
              required
              multiline
              rows={3}
            />
            <TextField
              fullWidth
              label="الوصف (إنجليزي)"
              value={formData.descriptionEn}
              onChange={(e) => setFormData({ ...formData, descriptionEn: e.target.value })}
              margin="normal"
              required
              multiline
              rows={3}
            />
            <TextField
              fullWidth
              label="السعر الأساسي"
              type="number"
              value={formData.basePrice}
              onChange={(e) => setFormData({ ...formData, basePrice: parseFloat(e.target.value) || 0 })}
              margin="normal"
              required
              inputProps={{ min: 0, step: 0.01 }}
            />
            {editingService && (
              <TextField
                fullWidth
                select
                label="نشط"
                value={formData.isActive ? 'true' : 'false'}
                onChange={(e) => setFormData({ ...formData, isActive: e.target.value === 'true' })}
                margin="normal"
                required
                SelectProps={{
                  native: true,
                }}
              >
                <option value="true">نعم</option>
                <option value="false">لا</option>
              </TextField>
            )}
          </DialogContent>
          <DialogActions>
            <Button onClick={handleCloseDialog}>إلغاء</Button>
            <Button onClick={handleSubmit} variant="contained">
              {editingService ? 'تحديث' : 'إنشاء'}
            </Button>
          </DialogActions>
        </Dialog>
      </Paper>
    </AdminLayout>
  );
};
