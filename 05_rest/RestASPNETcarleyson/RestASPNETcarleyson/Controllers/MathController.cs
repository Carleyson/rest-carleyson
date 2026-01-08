using Microsoft.AspNetCore.Mvc;
using RestASPNETcarleyson.Services;
using RestASPNETcarleyson.Utils;

namespace RestASPNETcarleyson.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {
        private readonly MathService _mathService;
        public MathController(MathService mathService)
        {
            _mathService = mathService;
        }

        [HttpGet("sum/{firstNumber}/{secondNumber}")]
        public IActionResult sum(string firstNumber, string secondNumber)
        {
            if (NumberHelper.IsNumeric(firstNumber) && NumberHelper.IsNumeric(secondNumber))
            {
                var sum = _mathService.Sum(
                    NumberHelper.ConvertToDecimal(firstNumber), 
                    NumberHelper.ConvertToDecimal(secondNumber));
                return Ok(sum);
            }
            return BadRequest("Invalid input");

        }
        [HttpGet("subtraction/{firstNumber}/{secondNumber}")]
        public IActionResult subtraction(string firstNumber, string secondNumber)
        {
            if (NumberHelper.IsNumeric(firstNumber) && NumberHelper.IsNumeric(secondNumber))
            {
                var subtraction = _mathService.Subtraction(
                    NumberHelper.ConvertToDecimal(firstNumber), 
                    NumberHelper.ConvertToDecimal(secondNumber));
                return Ok(subtraction);
            }
            return BadRequest("Invalid input");

        }


    }
}
