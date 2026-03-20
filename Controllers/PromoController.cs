[ApiController]
[Route("api/[controller]")]
public class PromoController : ControllerBase
{
    // step 1: inject the service
    

    [HttpPost("consume/batch")]
    public async Task<IActionResult> ConsumeBatch([FromBody] List<OrderRequest> orders)
    {
        // step 2: create the endpoint, make call to the service
        throw new NotImplementedException();
    }
}