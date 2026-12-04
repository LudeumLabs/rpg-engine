namespace RpgEngine.Core;

public interface IActorFactory
{
    IActor CreateActor(Entity entity, Type actorType);
    IActor CreateActor(Entity entity, string actorTypeName);
}
