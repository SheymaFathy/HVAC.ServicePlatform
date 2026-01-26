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
} from '@mui/material';
import { UserLayout } from '../../layouts/UserLayout';
import { LoadingSpinner } from '../../components/LoadingSpinner';
import { EmptyState } from '../../components/EmptyState';
import { ErrorMessage } from '../../components/ErrorMessage';
import { userApi } from '../../api/userApi';
import { ServiceRequest, RequestStatus } from '../../types';

const getStatusColor = (status: RequestStatus): 'default' | 'primary' | 'warning' | 'success' | 'error' => {
  switch (status) {
    case RequestStatus.Pending:
      return 'default';
    case RequestStatus.Assigned:
      return 'primary';
    case RequestStatus.InProgress:
      return 'warning';
    case RequestStatus.Completed:
      return 'success';
    case RequestStatus.Cancelled:
      return 'error';
    default:
      return 'default';
  }
};

const getStatusLabel = (status: RequestStatus): string => {
  switch (status) {
    case RequestStatus.Pending:
      return 'قيد الانتظار';
    case RequestStatus.Assigned:
      return 'تم التعيين';
    case RequestStatus.InProgress:
      return 'قيد التنفيذ';
    case RequestStatus.Completed:
      return 'مكتمل';
    case RequestStatus.Cancelled:
      return 'ملغي';
    default:
      return 'غير معروف';
  }
};

export const UserMyRequests = () => {
  const [requests, setRequests] = useState<ServiceRequest[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    const fetchRequests = async (): Promise<void> => {
      try {
        setIsLoading(true);
        setError('');
        const data = await userApi.getMyRequests();
        setRequests(data);
      } catch (err: any) {
        setError(err.response?.data?.message || 'فشل تحميل الطلبات. يرجى المحاولة مرة أخرى.');
      } finally {
        setIsLoading(false);
      }
    };

    fetchRequests();
  }, []);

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
    <UserLayout>
      <Paper sx={{ p: 3 }}>
        <Typography variant="h4" gutterBottom>
          طلباتي
        </Typography>

        {error && (
          <Box sx={{ mb: 2 }}>
            <ErrorMessage message={error} onClose={() => setError('')} />
          </Box>
        )}

        {isLoading ? (
          <LoadingSpinner />
        ) : requests.length === 0 ? (
          <EmptyState message="ليس لديك طلبات خدمة" />
        ) : (
          <TableContainer>
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell>الرقم</TableCell>
                  <TableCell>رقم الخدمة</TableCell>
                  <TableCell>عدد المكيفات</TableCell>
                  <TableCell>السعر المقدر</TableCell>
                  <TableCell>الحالة</TableCell>
                  <TableCell>تاريخ الإنشاء</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {requests.map((request) => (
                  <TableRow key={request.id}>
                    <TableCell>{request.id}</TableCell>
                    <TableCell>{request.serviceId}</TableCell>
                    <TableCell>{request.acCount}</TableCell>
                    <TableCell>{formatCurrency(request.estimatedPrice)}</TableCell>
                    <TableCell>
                      <Chip
                        label={getStatusLabel(request.status)}
                        color={getStatusColor(request.status)}
                        size="small"
                      />
                    </TableCell>
                    <TableCell>{formatDate(request.createdAt)}</TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
        )}
      </Paper>
    </UserLayout>
  );
};
