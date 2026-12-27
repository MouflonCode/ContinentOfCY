using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game.Tests;

internal sealed class ChatScene
{
    private ChatScene(ChatService chat, GameSession speaker)
    {
        Chat = chat;
        Speaker = speaker;
    }

    public ChatService Chat { get; }
    public GameSession Speaker { get; }

    public static ChatScene Solo(LoopbackLink link)
    {
        var world = EmptyWorld();
        var speaker = Attach(world, link, Hero(6, "TownHero", 0f, 0f), 5);
        return new ChatScene(new ChatService(world), speaker);
    }

    public static ChatScene Crowd(LoopbackLink speaker, LoopbackLink nearby, LoopbackLink far)
    {
        var world = EmptyWorld();
        var hero = Attach(world, speaker, Hero(6, "TownHero", 0f, 0f), 5);
        Attach(world, nearby, Hero(7, "NearHero", 4f, 0f), 8);
        Attach(world, far, Hero(9, "FieldHero", 50f, 50f), 10);
        return new ChatScene(new ChatService(world), hero);
    }

    private static GameSession Attach(GameWorld world, LoopbackLink link, CharacterInfo hero, int accountId)
    {
        var entity = world.AddPlayer(hero);
        var session = new GameSession(link.Connection, entity, accountId);
        world.Attach(session);
        return session;
    }

    private static CharacterInfo Hero(int id, string name, float x, float z)
    {
        return new CharacterInfo { Id = id, Name = name, X = x, Z = z };
    }

    private static GameWorld EmptyWorld()
    {
        return new GameWorld(new SpawnCatalog
        {
            Maps =
            {
                new MapSpawns { Id = "test" }
            }
        });
    }
}
