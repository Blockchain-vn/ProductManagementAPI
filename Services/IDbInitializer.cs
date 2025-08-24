using System.Threading.Tasks;

namespace ProductManagement.API.Services
{
    public interface IDbInitializer
    {
        Task Initialize();
    }
}
