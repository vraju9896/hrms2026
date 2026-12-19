using Microsoft.AspNetCore.Mvc;
using SharedService.Data;
using SharedService.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SharedService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BanksController : ControllerBase
    {
        private readonly IRepository<Bank> _repository;
        public BanksController(IRepository<Bank> repository)
        {
            _repository = repository;
        }


        // GET: api/<BanksController>
        [HttpGet]
        public async Task<IEnumerable<Bank>> Get()
        {
            try
            {
                return await _repository.GetAllAsync();
                //return new string[] { "value1", "value2" };
            }
            catch (Exception e)
            {
                throw;
            }
            
        }

        // GET api/<BanksController>/5
        [HttpGet("{id}")]
        public async Task<Bank> Get(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // POST api/<BanksController>
        [HttpPost]
        public async void Post([FromBody] Bank bank)
        {
            await _repository.AddAsync(bank);
        }

        // PUT api/<BanksController>/5
        [HttpPut("{id}")]
        public async void Put(int id, [FromBody] Bank bank)
        {
            await _repository.UpdateAsync(bank);
        }

        // DELETE api/<BanksController>/5
        [HttpDelete("{id}")]
        public async void Delete(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
