import { Box, Typography, Paper, Grid, Card, CardContent } from '@mui/material';
import { Build as BuildIcon, Add as AddIcon, List as ListIcon } from '@mui/icons-material';
import { UserLayout } from '../../layouts/UserLayout';
import { useNavigate } from 'react-router-dom';

export const UserHome = () => {
  const navigate = useNavigate();

  return (
    <UserLayout>
      <Paper sx={{ p: 4 }}>
        <Typography variant="h4" gutterBottom>
          Welcome to HVAC Service Platform
        </Typography>
        <Typography variant="body1" color="text.secondary" sx={{ mb: 4 }}>
          Request professional HVAC services for your home or business.
        </Typography>

        <Grid container spacing={3}>
          <Grid item xs={12} md={4}>
            <Card
              sx={{
                cursor: 'pointer',
                '&:hover': { boxShadow: 6 },
                height: '100%',
              }}
              onClick={() => navigate('/user/services')}
            >
              <CardContent>
                <Box display="flex" alignItems="center" mb={2}>
                  <BuildIcon sx={{ fontSize: 40, color: 'primary.main', mr: 2 }} />
                  <Typography variant="h5">View Services</Typography>
                </Box>
                <Typography variant="body2" color="text.secondary">
                  Browse our available HVAC services and pricing.
                </Typography>
              </CardContent>
            </Card>
          </Grid>

          <Grid item xs={12} md={4}>
            <Card
              sx={{
                cursor: 'pointer',
                '&:hover': { boxShadow: 6 },
                height: '100%',
              }}
              onClick={() => navigate('/user/create-request')}
            >
              <CardContent>
                <Box display="flex" alignItems="center" mb={2}>
                  <AddIcon sx={{ fontSize: 40, color: 'primary.main', mr: 2 }} />
                  <Typography variant="h5">Request Service</Typography>
                </Box>
                <Typography variant="body2" color="text.secondary">
                  Create a new service request for your HVAC needs.
                </Typography>
              </CardContent>
            </Card>
          </Grid>

          <Grid item xs={12} md={4}>
            <Card
              sx={{
                cursor: 'pointer',
                '&:hover': { boxShadow: 6 },
                height: '100%',
              }}
              onClick={() => navigate('/user/my-requests')}
            >
              <CardContent>
                <Box display="flex" alignItems="center" mb={2}>
                  <ListIcon sx={{ fontSize: 40, color: 'primary.main', mr: 2 }} />
                  <Typography variant="h5">My Requests</Typography>
                </Box>
                <Typography variant="body2" color="text.secondary">
                  View and track your service requests.
                </Typography>
              </CardContent>
            </Card>
          </Grid>
        </Grid>
      </Paper>
    </UserLayout>
  );
};
