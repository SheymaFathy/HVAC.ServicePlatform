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
  Chip,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
  TextField,
  Alert,
} from '@mui/material';
import { Assignment as AssignmentIcon } from '@mui/icons-material';
import { AdminLayout } from '../layouts/AdminLayout';
import { LoadingSpinner } from '../components/LoadingSpinner';
import { EmptyState } from '../components/EmptyState';
import { ErrorMessage } from '../components/ErrorMessage';
import { adminApi } from '../api/adminApi';
import { AdminRequestResponse, RequestStatus } from '../types';


const getStatusLabel = (status: string | RequestStatus): string => {
  const statusStr = typeof status === 'string' ? status : RequestStatus[status] || '';
  switch (statusStr) {
    case 'Pending':
    case '0':
      return 'قيد الانتظار';
    case 'Assigned':
    case '1':
      return 'تم التعيين';
    case 'InProgress':
    case '2':
      return 'قيد التنفيذ';
    case 'Completed':
    case '3':
      return 'مكتمل';
    case 'Cancelled':
    case '4':
      return 'ملغي';
    default:
      return 'غير معروف';
  }
};

const getStatusColor = (status: string | RequestStatus): 'default' | 'primary' | 'warning' | 'success' | 'error' => {
  const statusStr = typeof status === 'string' ? status : RequestStatus[status] || '';
  switch (statusStr) {
    case 'Pending':
    case '0':
      return 'default';
    case 'Assigned':
    case '1':
      return 'primary';
    case 'InProgress':
    case '2':
      return 'warning';
    case 'Completed':
    case '3':
      return 'success';
    case 'Cancelled':
    case '4':
      return 'error';
    default:
      return 'default';
  }
};

export const AdminRequests = () => {
  const [requests, setRequests] = useState<AdminRequestResponse[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');
  const [success, setSuccess] = useState<string>('');
  const [assignDialog, setAssignDialog] = useState<{
    open: boolean;
    requestId: number | null;
    engineerId: string;
  }>({ open: false, requestId: null, engineerId: '' });

  useEffect(() => {
    fetchRequests();
  }, []);

  const fetchRequests = async (): Promise<void> => {
    try {
      setIsLoading(true);
      setError('');
      const data = await adminApi.getRequests();
      setRequests(data);
    } catch (err: any) {
        setError(err.response?.data?.message || 'فشل تحميل الطلبات. يرجى المحاولة مرة أخرى.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleOpenAssignDialog = (requestId: number): void => {
    setAssignDialog({ open: true, requestId, engineerId: '' });
  };

  const handleCloseAssignDialog = (): void => {
    setAssignDialog({ open: false, requestId: null, engineerId: '' });
  };

  const handleAssignEngineer = async (): Promise<void> => {
    if (!assignDialog.requestId || !assignDialog.engineerId) {
      setError('يرجى إدخال رقم المهندس');
      return;
    }

    const engineerId = parseInt(assignDialog.engineerId, 10);
    if (isNaN(engineerId)) {
      setError('يجب أن يكون رقم المهندس رقماً');
      return;
    }

    try {
      setError('');
      setSuccess('');
      await adminApi.assignEngineer(assignDialog.requestId, engineerId);
        setSuccess('تم تعيين المهندس بنجاح!');
      handleCloseAssignDialog();
      fetchRequests();
    } catch (err: any) {
        setError(err.response?.data?.message || 'فشل تعيين المهندس. يرجى المحاولة مرة أخرى.');
    }
  };

  const formatDate = (dateString: string): string => {
    return new Date(dateString).toLocaleString();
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
        <Typography variant="h4" gutterBottom>
          عرض كل الطلبات
        </Typography>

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
        ) : requests.length === 0 ? (
          <EmptyState message="لا توجد طلبات خدمة" />
        ) : (
          <TableContainer>
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell>الرقم</TableCell>
                  <TableCell>اسم العميل</TableCell>
                  <TableCell>البريد الإلكتروني</TableCell>
                  <TableCell>اسم الخدمة</TableCell>
                  <TableCell>عدد المكيفات</TableCell>
                  <TableCell>السعر المقدر</TableCell>
                  <TableCell>الحالة</TableCell>
                  <TableCell>المهندس</TableCell>
                  <TableCell>تاريخ الإنشاء</TableCell>
                  <TableCell>الإجراءات</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {requests.map((request) => (
                  <TableRow key={request.id}>
                    <TableCell>{request.id}</TableCell>
                    <TableCell>{request.customerName}</TableCell>
                    <TableCell>{request.customerEmail}</TableCell>
                    <TableCell>{request.serviceName}</TableCell>
                    <TableCell>{request.acCount}</TableCell>
                    <TableCell>{formatCurrency(request.estimatedPrice)}</TableCell>
                    <TableCell>
                      <Chip
                        label={getStatusLabel(request.status)}
                        color={getStatusColor(request.status)}
                        size="small"
                      />
                    </TableCell>
                    <TableCell>{request.engineerName || 'لم يتم التعيين'}</TableCell>
                    <TableCell>{formatDate(request.createdAt)}</TableCell>
                    <TableCell>
                      {(() => {
                        const statusStr = typeof request.status === 'string' ? request.status : RequestStatus[request.status] || '';
                        const isPending = statusStr === 'Pending' || statusStr === '0';
                        return isPending ? (
                          <Button
                            size="small"
                            variant="contained"
                            color="primary"
                            endIcon={<AssignmentIcon />}
                            onClick={() => handleOpenAssignDialog(request.id)}
                          >
                            تعيين مهندس
                          </Button>
                        ) : null;
                      })()}
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
        )}

        <Dialog open={assignDialog.open} onClose={handleCloseAssignDialog}>
          <DialogTitle>تعيين مهندس للطلب</DialogTitle>
          <DialogContent>
            <DialogContentText>
              أدخل رقم المهندس لتعيينه لهذا الطلب.
            </DialogContentText>
            <TextField
              autoFocus
              margin="dense"
              label="رقم المهندس"
              type="number"
              fullWidth
              variant="standard"
              value={assignDialog.engineerId}
              onChange={(e) => setAssignDialog({ ...assignDialog, engineerId: e.target.value })}
            />
          </DialogContent>
          <DialogActions>
            <Button onClick={handleCloseAssignDialog}>إلغاء</Button>
            <Button onClick={handleAssignEngineer} variant="contained">
              تعيين
            </Button>
          </DialogActions>
        </Dialog>
      </Paper>
    </AdminLayout>
  );
};
