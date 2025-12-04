namespace Invent.Persistence.Interfaces
{
    public interface IInventRepositorie
    {
        public Task<Domain.Response.ActionResult> GetAll();
        public Task<Domain.Response.ActionResult> GetById(int id);
        public Task<Domain.Response.ActionResult> Create(Domain.Entities.Invent invent);
        public Task<Domain.Response.ActionResult> Update(Domain.Entities.Invent invent);
        public Task<Domain.Response.ActionResult> Delete(int id);
    }
}
