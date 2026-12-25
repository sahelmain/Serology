using Medical_Information.API.Mappings;
using Medical_Information.API.Enums;
using Medical_Information.API.Models.Domain;
using Medical_Information.API.Models.DTO;
using Medical_Information.API.Models.ErrorHandling;
using Medical_Information.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Medical_Information.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyteInputController : ControllerBase
    {
        private readonly IAnalyteInputRepository inputRepository;

        public AnalyteInputController(IAnalyteInputRepository inputRepository)
        {
            this.inputRepository = inputRepository;
        }

        [HttpGet]
        [Route("{reportId:Guid}")]
        public async Task<IActionResult> GetInputsByStudentReport([FromRoute] Guid reportId)
        {
            var analyteInputs = await inputRepository.GetInputFromStudentReportId(reportId);

            if (analyteInputs == null)
            {
                return NotFound(new RequestErrorObject
                {
                    ErrorCode = ErrorCode.NotFound,
                    Message = "Student Do Not Exist!"
                });
            }

            return Ok(analyteInputs);
        }

        [HttpPost]
        [Route("StudentCreate/{reportId:Guid}")]
        public async Task<IActionResult> CreateInputsForStudent([FromBody] List<AnalyteInputDTO> inputList, [FromRoute] Guid reportId)
        {
            var inputListModel = inputList.Select(item => item.ToDomain()).ToList();

            await inputRepository.CreateAnalyteInputForStudent(inputListModel, reportId);

            return Ok(inputListModel);
        }
    }
}
