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
} from '@mui/material';
import { PlayArrow as StartIcon, CheckCircle as CompleteIcon } from '@mui/icons-material';
import { EngineerLayout } from '../../layouts/EngineerLayout';
import { LoadingSpinner } from '../../components/LoadingSpinner';
import { EmptyState } from '../../components/EmptyState';
import { ErrorMessage } from '../../components/ErrorMessage';
import { engineerApi } from '../../api/engineerApi';
import { EngineerRequest, RequestStatus } from '../../types';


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

export const EngineerRequests = () => {
  const [requests, setRequests] = useState<EngineerRequest[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>('');
  const [actionDialog, setActionDialog] = useState<{
    open: boolean;
    requestId: number | null;
    action: 'start' | 'complete' | null;
  }>({ open: false, requestId: null, action: null });

  useEffect(() => {
    const fetchRequests = async (): Promise<void> => {
      try {
        setIsLoading(true);
        setError('');
        const data = await engineerApi.getAssignedRequests();
        setRequests(data);
      } catch (err: any) {
        setError(err.response?.data?.message || 'فشل تحميل الطلبات. يرجى المحاولة مرة أخرى.');
      } finally {
        setIsLoading(false);
      }
    };

    fetchRequests();
  }, []);

  const handleStartRequest = (requestId: number): void => {
    setActionDialog({ open: true, requestId, action: 'start' });
  };

  const handleCompleteRequest = (requestId: number): void => {
    setActionDialog({ open: true, requestId, action: 'complete' });
  };

  const confirmAction = async (): Promise<void> => {
    if (!actionDialog.requestId || !actionDialog.action) return;

    try {
      setError('');
      if (actionDialog.action === 'start') {
        await engineerApi.startRequest(actionDialog.requestId);
      } else if (actionDialog.action === 'complete') {
        await engineerApi.completeRequest(actionDialog.requestId);
      }

      // Refresh the list
      const data = await engineerApi.getAssignedRequests();
      setRequests(data);
      setActionDialog({ open: false, requestId: null, action: null });
    } catch (err: any) {
      setError(err.response?.data?.message || 'فشل تحديث الطلب. يرجى المحاولة مرة أخرى.');
      setActionDialog({ open: false, requestId: null, action: null });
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
    <EngineerLayout>
      <Paper sx={{ p: 3 }}>
        <Typography variant="h4" gutterBottom>
          الطلبات الموكلة لي
        </Typography>

        {error && (
          <Box sx={{ mb: 2 }}>
            <ErrorMessage message={error} onClose={() => setError('')} />
          </Box>
        )}

        {isLoading ? (
          <LoadingSpinner />
        ) : requests.length === 0 ? (
          <EmptyState message="لا توجد طلبات موكلة" />
        ) : (
          <>
            <TableContainer>
              <Table>
              <TableHead>
                <TableRow>
                  <TableCell>الرقم</TableCell>
                  <TableCell>اسم الخدمة</TableCell>
                  <TableCell>عدد المكيفات</TableCell>
                  <TableCell>السعر المقدر</TableCell>
                  <TableCell>السعر النهائي</TableCell>
                  <TableCell>الحالة</TableCell>
                  <TableCell>التاريخ المفضل</TableCell>
                  <TableCell>الإجراءات</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {requests.map((request) => {
                  const statusStr = typeof request.status === 'string' ? request.status : '';
                  const isAssigned = statusStr === 'Assigned' || statusStr === '1';
                  const isInProgress = statusStr === 'InProgress' || statusStr === '2';
                  
                  return (
                    <TableRow key={request.id}>
                      <TableCell>{request.id}</TableCell>
                      <TableCell>{request.serviceName}</TableCell>
                      <TableCell>{request.acCount}</TableCell>
                      <TableCell>{formatCurrency(request.estimatedPrice)}</TableCell>
                      <TableCell>{request.finalPrice ? formatCurrency(request.finalPrice) : '-'}</TableCell>
                      <TableCell>
                        <Chip
                          label={getStatusLabel(request.status)}
                          color={getStatusColor(request.status)}
                          size="small"
                        />
                      </TableCell>
                      <TableCell>{formatDate(request.preferredDateTime)}</TableCell>
                      <TableCell>
                        <Box sx={{ display: 'flex', gap: 1 }}>
                          {isAssigned && (
                            <Button
                              size="small"
                              variant="contained"
                              color="primary"
                              endIcon={<StartIcon />}
                              onClick={() => handleStartRequest(request.id)}
                            >
                              بدء العمل
                            </Button>
                          )}
                          {isInProgress && (
                            <Button
                              size="small"
                              variant="contained"
                              color="success"
                              endIcon={<CompleteIcon />}
                              onClick={() => handleCompleteRequest(request.id)}
                            >
                              إنهاء العمل
                            </Button>
                          )}
                        </Box>
                      </TableCell>
                    </TableRow>
                  );
                })}
                </TableBody>
              </Table>
            </TableContainer>

            <Dialog open={actionDialog.open} onClose={() => setActionDialog({ open: false, requestId: null, action: null })}>
              <DialogTitle>
                {actionDialog.action === 'start' ? 'بدء العمل' : 'إنهاء العمل'}
              </DialogTitle>
              <DialogContent>
                <DialogContentText>
                  هل أنت متأكد من أنك تريد {actionDialog.action === 'start' ? 'بدء' : 'إنهاء'} هذا الطلب؟
                </DialogContentText>
              </DialogContent>
              <DialogActions>
                <Button onClick={() => setActionDialog({ open: false, requestId: null, action: null })}>
                  إلغاء
                </Button>
                <Button onClick={confirmAction} variant="contained" autoFocus>
                  تأكيد
                </Button>
              </DialogActions>
            </Dialog>
          </>
        )}
      </Paper>
    </EngineerLayout>
  );
};
