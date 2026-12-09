
namespace GestordePasantiasEmpresariales.Domain.Core
{
    public abstract class BaseEntity
    {
        public bool IsActive { get; set; } = true;

        protected BaseEntity()
        {
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
