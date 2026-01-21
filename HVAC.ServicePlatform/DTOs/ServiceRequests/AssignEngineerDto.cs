namespace HVAC.ServicePlatform.DTOs.ServiceRequests
{


    // admin assigns engineer to service request on swagger
    public class AssignEngineerDto
    {
        public int EngineerId { get; set; }
        public int ServiceRequestId { get; set; }

    }
}
