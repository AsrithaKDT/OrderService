using CodeFirstApp.Models;
using CodeFirstApp.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CodeFirstApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
      
            private readonly IOrderService _orderservice;

            public OrderController(IOrderService orderservice)
            {
                _orderservice = orderservice;
            }



            // GET: api/<OrdersController>
            [HttpGet]
            public async Task<ActionResult<IEnumerable<Order>>> Get()
            {
                var result = await _orderservice.GetAllAsync();
                return Ok(result);
            }

            // GET api/<OrdersController>/5
            [HttpGet("{id}")]
            public async Task<ActionResult<Order>> Get(int id)
            {
                var result = await _orderservice.GetByIdAsync(id);
                return Ok(result);
            }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] Order order)
        {
            var result = await _orderservice.CreateAsync(order);
            return CreatedAtAction(nameof(Get), new { id = result.OrderId }, result);
        }


        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
            public async Task<ActionResult> Put(int id, [FromBody] Order value)
            {
                var result = await _orderservice.UpdateAsync(id, value);
                return result ? NoContent() : BadRequest();
            }

            // DELETE api/<OrdersController>/5
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var result = await _orderservice.DeleteAsync(id);
                return result ? NoContent() : BadRequest();
            }
        }
    }
