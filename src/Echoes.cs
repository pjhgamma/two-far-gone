using System.Globalization;
using System.Runtime.CompilerServices;
using MoreSlugcats;

namespace TwoFarGone;

internal class Echoes
{
    private const string SaveKey = "TWOFARGONEECHO<svB>";

    private const string SaveSeparator = "<cA>";

    private static readonly ConditionalWeakTable<RainWorldGame, Echoes> _echoesOf = new();

    private readonly List<Echo> _echoes = [];

    public static Echoes Of(RainWorldGame game) => _echoesOf.GetValue(game, Load);

    public static void Detach(RainWorldGame game) => _echoesOf.Remove(game);

    public static IEnumerable<AbstractCreature> FriendsOf(AbstractCreature abstractSlugpup)
    {
        SocialMemory socialMemory = abstractSlugpup.state.socialMemory;

        return abstractSlugpup.world.game.Players.Where(abstractPlayer => socialMemory.GetLike(abstractPlayer.ID) > 0.5f && socialMemory.GetTempLike(abstractPlayer.ID) > 0.5f);
    }

    public void Add(AbstractCreature abstractSlugpup, bool isFriend = false)
    {
        if (!_echoes.Any(echo => echo.ID == abstractSlugpup.ID))
        {
            AbstractCreature? friend = FindLeastFollowed(FriendsOf(abstractSlugpup));
            bool isKilledByPlayer = abstractSlugpup.realizedCreature?.killTag?.creatureTemplate.type == CreatureTemplate.Type.Slugcat;

            _echoes.Add(new Echo(abstractSlugpup.ID, abstractSlugpup.state.ToString()) { AbstractPlayer = friend, IsFriend = isFriend || friend != null, IsNew = true, IsKilledByPlayer = isKilledByPlayer });
            EchoSync.Send(abstractSlugpup, false);
        }
    }

    public void Remove(AbstractCreature abstractSlugpup)
    {
        if (_echoes.Find(echo => echo.ID == abstractSlugpup.ID) is { } echo)
        {
            echo.Destroy();
            _echoes.Remove(echo);
            EchoSync.Send(abstractSlugpup, true);
        }
    }

    public void Update(RainWorldGame game)
    {
        List<AbstractCreature> alivePlayers = game.AlivePlayers;

        foreach (var echo in _echoes)
        {
            if (!alivePlayers.Contains(echo.AbstractPlayer!))
            {
                echo.AbstractPlayer = FindLeastFollowed(alivePlayers) ?? echo.AbstractPlayer;
            }
        }

        foreach (var abstractPlayer in game.Players)
        {
            if (abstractPlayer.realizedCreature is Player player)
            {
                List<Echo> echoes = _echoes.FindAll(echo => echo.AbstractPlayer == abstractPlayer);

                for (int i = 0; i < echoes.Count; ++i)
                {
                    float phase = (i + (float)player.playerState.playerNumber / game.Players.Count) / echoes.Count;

                    echoes[i].Follow(player, phase, echoes.Count);
                }
            }
        }
    }

    public void MeowBack(Player player, SoundID playerMeow, float volume)
    {
        foreach (var echo in _echoes)
        {
            if (echo.AbstractPlayer == player.abstractCreature)
            {
                echo.MeowBack(playerMeow, volume);
            }
        }
    }

    public void Save(SaveState saveState)
    {
        saveState.unrecognizedSaveStrings.RemoveAll(line => line.StartsWith(SaveKey, StringComparison.Ordinal));

        foreach (var echo in _echoes)
        {
            if (echo.IsFriend)
            {
                saveState.unrecognizedSaveStrings.Add(SaveKey + string.Join(SaveSeparator, echo.ID, echo.ID.altSeed, echo.SlugpupState));
            }
        }
    }

    private static Echoes Load(RainWorldGame game)
    {
        Echoes echoes = new();

        if (game.session is StoryGameSession session)
        {
            foreach (var line in session.saveState.unrecognizedSaveStrings)
            {
                if (line.StartsWith(SaveKey, StringComparison.Ordinal))
                {
                    string[] savedEcho = line.Substring(SaveKey.Length).Split([SaveSeparator], 3, StringSplitOptions.None);

                    echoes.Add(EntityID.FromString(savedEcho[0]), int.Parse(savedEcho[1], CultureInfo.InvariantCulture), savedEcho[2]);
                }
            }

            if (session.saveStateNumber == MoreSlugcatsEnums.SlugcatStatsName.Artificer && session.saveState.cycleNumber == 0 && !game.rainWorld.ExpeditionMode && echoes._echoes.Count == 0)
            {
                foreach (var seed in new[] { 1000, 1001 })
                {
                    echoes.Add(game.GetNewID(), seed, "");
                }
            }
        }

        return echoes;
    }

    private void Add(EntityID id, int altSeed, string slugpupState)
    {
        id.setAltSeed(altSeed);
        _echoes.Add(new Echo(id, slugpupState) { IsFriend = true });
    }

    private AbstractCreature? FindLeastFollowed(IEnumerable<AbstractCreature> players) => players.OrderBy(abstractPlayer => _echoes.Count(echo => echo.AbstractPlayer == abstractPlayer)).FirstOrDefault();
}
