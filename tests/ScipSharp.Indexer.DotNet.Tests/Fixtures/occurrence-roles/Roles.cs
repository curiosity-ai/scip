using System;

namespace Roles;

public class Failure : Exception
{
}

public class Other : Exception
{
}

public struct Point
{
    public int X;
    public readonly int Length() => X;
    public void Move() => X++;
}

public class Service
{
    public int Count;
    public string Name { get; set; } = "";
    public Point Origin;
    public event Action? Done;

    public Service()
    {
    }

    public void Work()
    {
    }

    public static Service Create() => new Service();

    public void Fail() => throw new Failure();

    public string Get() => Name ?? throw new Other();

    public static void Fill(out int value, ref int both, in int read) => value = both + read;
}

public static class Extensions
{
    public static int Twice(this Service service) => service.Count * 2;
}

public class Client
{
    [Obsolete(nameof(Old))]
    public void Old()
    {
    }

    public unsafe void Run(Service service, Exception error)
    {
        var created = Service.Create();
        service.Work();
        created?.Work();
        var twice = service.Twice();
        Action handler = service.Work;
        handler();
        service.Done += handler;
        var initialized = new Service { Name = "x" };
        service.Count = 1;
        service.Count += 2;
        service.Count++;
        var copy = service.Count;
        service.Name = service.Name + "!";
        int a = 0, b = 0, c = 0;
        Service.Fill(out a, ref b, in c);
        (a, b) = (b, a);
        service.Origin.X = 3;
        var length = service.Origin.Length();
        service.Origin.Move();
        var label = nameof(service.Count);
        int* pointer = &c;
        ref int alias = ref service.Count;
        Service.Fill(value: out a, both: ref b, read: in c);
        try
        {
            service.Fail();
        }
        catch (Failure failure)
        {
            throw;
        }
        catch (Other)
        {
            throw error;
        }
    }
}
