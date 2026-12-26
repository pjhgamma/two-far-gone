using System.Runtime.CompilerServices;

namespace TwoFarGone;

internal class Echoes
{
    private static readonly ConditionalWeakTable<RainWorldGame, Echoes> _echoesOf = new();

    private readonly List<Echo> _echoes = [];

    public static Echoes Of(RainWorldGame game) => _echoesOf.GetOrCreateValue(game);

    public static void Detach(RainWorldGame game) => _echoesOf.Remove(game);

    public void Add(AbstractCreature abstractSlugpup)
    {
        if (!_echoes.Any(echo => echo.ID == abstractSlugpup.ID))
        {
            _echoes.Add(new Echo(abstractSlugpup.ID, abstractSlugpup.state.ToString()));
        }
    }

    public void Remove(EntityID id)
    {
        if (_echoes.Find(echo => echo.ID == id) is { } echo)
        {
            echo.Destroy();
            _echoes.Remove(echo);
        }
    }

    public void Update(RainWorldGame game)
    {
        if (game.Players.FirstOrDefault()?.realizedCreature is Player player)
        {
            for (int i = 0; i < _echoes.Count; ++i)
            {
                _echoes[i].Follow(player, (float)i / _echoes.Count);
            }
        }
    }
}
