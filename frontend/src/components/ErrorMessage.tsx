import { Alert, AlertTitle } from '@mui/material';

interface ErrorMessageProps {
  title?: string;
  message: string;
  onClose?: () => void;
}

export const ErrorMessage = ({ title = 'Error', message, onClose }: ErrorMessageProps) => {
  return (
    <Alert severity="error" onClose={onClose}>
      <AlertTitle>{title}</AlertTitle>
      {message}
    </Alert>
  );
};
