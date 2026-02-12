
using Microsoft.EntityFrameworkCore;
using Loco.Data;
using Loco.Data.Models.Locomotives;
using Loco.Data.Models.History;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Loco.Service.Core
{
    public class LocomotiveService : ILocomotiveService
    {
        private readonly LocoDbContext _ctx;
        public LocomotiveService(LocoDbContext ctx){_ctx=ctx;}
        public async Task<IEnumerable<Locomotive>> All()=>await _ctx.Locomotives.AsNoTracking().ToListAsync();
        public async Task<Locomotive?> Get(int id)=>await _ctx.Locomotives.Include(x=>x.History).FirstOrDefaultAsync(x=>x.Id==id);
        public async Task<int> Create(Locomotive m,string? note,string actor){ m.CreatedByEmail=actor; m.CreatedAtUtc=DateTime.UtcNow; _ctx.Locomotives.Add(m); _ctx.LocomotiveHistories.Add(new LocomotiveHistory{ Locomotive=m, ActorEmail=actor, Action="Created", ActionAtUtc=DateTime.UtcNow, EditNote=note}); await _ctx.SaveChangesAsync(); return m.Id; }
        public async Task Edit(Locomotive m,string? note,string actor){ var e=await _ctx.Locomotives.FirstAsync(x=>x.Id==m.Id); e.Number=m.Number; e.LocomotiveType=m.LocomotiveType; e.MeasuringUnit=m.MeasuringUnit; e.Note=m.Note; e.LastModifiedByEmail=actor; e.LastModifiedAtUtc=DateTime.UtcNow; _ctx.LocomotiveHistories.Add(new LocomotiveHistory{ LocomotiveId=e.Id, ActorEmail=actor, Action="Edited", ActionAtUtc=DateTime.UtcNow, EditNote=note}); await _ctx.SaveChangesAsync(); }
        public async Task Delete(int id,string actor){ var e=await _ctx.Locomotives.FirstAsync(x=>x.Id==id); _ctx.LocomotiveHistories.Add(new LocomotiveHistory{ LocomotiveId=e.Id, ActorEmail=actor, Action="Deleted", ActionAtUtc=DateTime.UtcNow}); _ctx.Locomotives.Remove(e); await _ctx.SaveChangesAsync(); }
    }
}
