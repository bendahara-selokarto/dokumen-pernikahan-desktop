using PernikahanApp.Domain.Entities;

namespace PernikahanApp.Application.Abstractions
{
    public interface IPernikahanRepository
    {
        void Insert(Pernikahan data);
        Pernikahan? GetLast();
    }
}
