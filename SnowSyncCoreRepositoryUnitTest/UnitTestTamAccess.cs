using SnowSyncCoreRepository.Tam;
using System;
using System.Linq;
using TamAccess.Base;
using Xunit;

public class UnitTestTamAccess
{
    [Fact]
    public void GetTamTriggerEventsTest()
    {
        var tamAccess = new TamCtx("TAMAccessEntitiesINT");
        try
        {
            tamAccess.BeginTransaction();

            var id = tamAccess.Ctx.tamInventarTriggerevents.OrderBy(evt => evt.timestamp).ThenBy(evt => evt.id).First();
            id.status = null;
            tamAccess.Ctx.SaveChanges(); // do not commit yet

            var ids = tamAccess.GetNewestTriggeredInventarIds();
            Assert.NotNull(ids);
            Assert.Equal(id.inventarId, ids[0].Value);

        }
        finally
        {
            tamAccess.RollBack();
        }
    }

    [Fact]
    public void GetNewestInventarTriggereventsTest()
    {
        var tamAccess = new TamCtx("TAMAccessEntitiesINT");
        try
        {
            tamAccess.BeginTransaction();

            var id = tamAccess.Ctx.tamInventarTriggerevents.OrderBy(evt => evt.timestamp).ThenBy(evt => evt.id).First();
            id.status = null;
            tamAccess.Ctx.SaveChanges(); // do not commit yet

            var ids = tamAccess.GetNewestTriggeredInventarIds();
            if (ids.Count > 0)
            {
                var events = tamAccess.GetNewestInventarTriggerevents(ids[0].Value);
                Assert.NotNull(events);
                Assert.True(events.Count > 0);
            }
        } finally
        {
            tamAccess.RollBack();
        }
    }

    [Fact]
    public void GetBookingDate()
    {
        var tam = new TamCtx("TAMAccessEntities"); // Tam(connStr);
        var Inventar = tam.GetInvBookingDate(2112142);
    }
}
