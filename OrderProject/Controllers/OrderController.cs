
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderProject.Services;
using OrderProject.Models;
using OrderProject.Enums;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OrderProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderServices _services;
        public OrderController(IOrderServices services)
        {
            _services = services;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderAsync(Order ord)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            if(ord == null)
            {
                return BadRequest(ord);
            }

            var o = await _services.CreateOrder(ord);
            return CreatedAtAction(nameof(GetOrder), new { id = ord.OrderId }, o) ;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            if (id == 0)
            {
                return BadRequest("Please enter Id value");
            }

            var ord = await _services.GetOrderById(id);

            if (ord == null)
                return NotFound();

            return Ok(ord);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
           return Ok(await _services.GetAllOrder());
           
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrders(int id, Order o)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            

            if(id != o.OrderId)
            {
                return BadRequest("ID Mismatch");
            }

            var result = await _services.UpdateOrder(id, o);

            if (result == ResultStatus.OrderAlreadyCompleted)
                return BadRequest("Its a completed order");
            else if (result == ResultStatus.NotFound)
                return NotFound();
            else
                return Ok(o);

        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            if (id == 0)
            {
                return BadRequest("Please enter ID value");
            }

           var result = await _services.DeleteOrder(id);

            if(result == ResultStatus.Success)
            {
                return NoContent(); 
            }
            else if (result == ResultStatus.NotFound)
            {
                return NotFound(); // No record found
            }
            else 
                return BadRequest("Completed Order cannot be deleted");
   
        }

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> CompleteOrder(int id)
        {
            var result = await _services.CompleteOrder(id);

            if(result == ResultStatus.NotFound)
            {
                return NotFound();
            }

            if (result == ResultStatus.OrderAlreadyCompleted)
            {
                return BadRequest("Order was already completed");
            }

            if (result == ResultStatus.CancelledOrder)
            {
                return BadRequest("Order was cancelled earlier"); 
            }
            return NoContent();
        
        }


        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var result = await _services.CancelOrder(id);

            if (result == ResultStatus.NotFound)
                return NotFound();

            if (result == ResultStatus.OrderAlreadyCompleted)
                return BadRequest("Order was already completed");

            if (result == ResultStatus.CancelledOrder)
                return BadRequest("Order was cancelled earlier") ;

            return NoContent();
        }


    }
}
