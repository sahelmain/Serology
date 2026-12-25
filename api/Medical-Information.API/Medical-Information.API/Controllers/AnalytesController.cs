using Medical_Information.API.Mappings;
using Medical_Information.API.Models.Domain;
using Medical_Information.API.Models.DTO;
using Medical_Information.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Medical_Information.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalytesController : ControllerBase
    {
        private readonly IAnalyteRepository analyteRepository;

        public AnalytesController(IAnalyteRepository analyteRepository)
        {
            this.analyteRepository = analyteRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAnalytes()
        {
            var analyteModel = await analyteRepository.GetAllAnalytesAsync();

            return Ok(analyteModel);
        }

        [HttpPost]
        [Route("{lotId:Guid}")]
        public async Task<IActionResult> CreateAnalyte([FromRoute] Guid lotId, [FromBody] AddAnalyteRequestDTO dto)
        {
            var analyteModel = dto.ToDomain();

            await analyteRepository.CreateAnalyteAsync(analyteModel);

            var analyteDTO = analyteModel.ToDto();

            return CreatedAtAction("Get", new { id = analyteDTO.AnalyteID }, analyteDTO);
        }

        [HttpGet]
        [Route("{lotId:Guid}")]
        public async Task<IActionResult> GetAllAnalytesFromQCLot([FromRoute] Guid lotId)
        {
            var analyteModels = await analyteRepository.GetAllAnalytesFromQCLotAsync(lotId);

            var analyteDTO = analyteModels.Select(item => item.ToDto()).ToList();

            return Ok(analyteDTO);
        }
    }
}
