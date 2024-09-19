using Backend.Models;

namespace Backend.Repositories
{
    public interface IDemoRepository
    {
        public Task<bool> ConfirmDemo(ConfirmDemo request);
    }
}
