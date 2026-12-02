using MVC2.Entities;
using System.Linq.Expressions;

namespace MVC2.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync (Member member, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
    }
}
