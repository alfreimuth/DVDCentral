using ALF.DVDCentral.API.Helpers;

namespace ALF.DVDCentral.API.Controllers
{
    // T - Entity type - Director
    // U - Manager Type - DirectorManager
    // V - DbContext type - DVDCentralEntities

    [Route("api/[controller]")]
    [ApiController]
    public class GenericController<T, U, V> : ControllerBase where V : DbContext
    {
        protected DbContextOptions<V> options;
        protected readonly ILogger logger;
        dynamic manager;

        public GenericController(ILogger logger, DbContextOptions<V> options)
        {
            this.options = options;
            this.logger = logger;
            this.manager = (U)Activator.CreateInstance(typeof(U), options, logger)!;
        }

        /// <summary>
        /// Get the list of entities
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<T>>> Get()
        {
            try
            {
                return Ok(await manager.LoadAsync());
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Get a single entity of type <typeparamref name="T"/> by id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<T>> Get(Guid id)
        {
            try
            {
                return Ok(await manager.LoadByIdAsync(id));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Inserts a new entity of type <typeparamref name="T"/> into the data store. 
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        /// <param name="rollback">Should I rollback?</param>
        /// <returns>Returns the id of the new entity.</returns>
        [Authorize]
        [HttpPost("{rollback?}")]
        public async Task<ActionResult> Post([FromBody] T entity, bool rollback = false)
        {
            try
            {
                Guid id = await manager.InsertAsync(entity, rollback);
                return Ok(id);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        
        /// <summary>
        /// Edits an existing entity of type <typeparamref name="T"/> in the data store.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <param name="rollback"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPut("{id}/{rollback?}")]
        public async Task<ActionResult> Put(Guid id, [FromBody] T entity, bool rollback = false)
        {
            try
            {
                int rowsaffected = await manager.UpdateAsync(entity, rollback);

                // Create a small bit of json to return
                var result = new Dictionary<string, string>();
                result.Add("rowsaffected", rowsaffected.ToString());
                return Ok(result);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Deletes an existing entity of type <typeparamref name="T"/> in the data store.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="rollback"></param>
        /// <returns></returns>
        [Authorize]
        [HttpDelete("{id}/{rollback?}")]
        public async Task<ActionResult> Delete(Guid id, bool rollback = false)
        {
            try
            {
                int rowsaffected = await manager.DeleteAsync(id, rollback);

                // Create a small bit of json to return
                var result = new Dictionary<string, string>();
                result.Add("rowsaffected", rowsaffected.ToString());
                return Ok(result);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
