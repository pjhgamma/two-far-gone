using CreatureChat;
using MoreSlugcats;
using UnityEngine;
using Watcher;
using Random = UnityEngine.Random;

namespace TwoFarGone;

internal partial class Echo
{
    private readonly Dictionary<Dictionary<string, string[]>, int> _ownTopicCounters = [];

    private Dictionary<string, string[]>? _lines;

    private int _priority;

    private HUD.HudPart? _dialogBox;

    private (bool IsHappening, Dictionary<string, string[]> Lines, float Shake)[] OwnTopics =>
    [
        (_body!.dissolved >= 0.5f, _dissolveLines, 0f),
        (IsNew, IsKilledByPlayer ? _killedBirthLines : _birthLines, 0.5f),
        (AbstractPlayer!.realizedCreature is Player player && player.grasps.Any(grasp => grasp?.grabbed.abstractPhysicalObject.ID == ID), _carryLines, 0.5f)
    ];

    private (Dictionary<string, string[]>? Lines, float Shake, int Priority) SharedTopic => this switch
    {
        { room.world.worldGhost: { } ghost } when ghost.ghostRoom == room.abstractRoom => (_ghostLines, 0f, 4),
        { AbstractPlayer.realizedCreature: Player { dangerGrasp: not null } } => (_grabbedLines, 1f, 3),
        { AbstractPlayer.realizedCreature: Player { airInLungs: < 0.2f } } => (_drownLines, 1f, 3),
        { room.shelterDoor.IsClosing: true } => (_sleepLines, 0.5f, 2),
        { room.shelterDoor.IsOpening: true } => (_wakeLines, 0.5f, 2),
        { _body.IsMeowing: true } => (_meowLines, 0.5f, 1),
        _ => (null, 0f, 0)
    };

    private void UpdateChat()
    {
        if ((room.game.cameras[0].hud?.owner as Player)?.room != room || AbstractPlayer!.state.dead || !ModManager.ActiveMods.Any(mod => mod.id == "CreatureChat"))
        {
            return;
        }

        SayAll();
        SayFirst();
    }

    private void SayAll()
    {
        foreach (var (isHappening, lines, shake) in OwnTopics)
        {
            if (isHappening && !_ownTopicCounters.ContainsKey(lines))
            {
                _ownTopicCounters.Add(lines, ReactionDelay());
            }

            if (_ownTopicCounters.ContainsKey(lines) && --_ownTopicCounters[lines] == 0)
            {
                Say(lines, shake);
            }
        }
    }

    private void SayFirst()
    {
        (Dictionary<string, string[]>? lines, float shake, int priority) = SharedTopic;

        if (lines == null || lines == _lines)
        {
            _lines = lines;

            return;
        }

        List<Echo> echoes = [.. room.updateList.OfType<Echo>().Where(echo => echo.AbstractPlayer == AbstractPlayer)];

        foreach (var echo in echoes)
        {
            if (echo._dialogBox is CreatureDialogBox { ShowingAMessage: true } dialogBox)
            {
                if (priority > echo._priority)
                {
                    dialogBox.EndCurrentMessageNow();

                    break;
                }

                if (lines == echo._lines)
                {
                    _lines = lines;
                }

                return;
            }
        }

        List<Echo> candidates = echoes.FindAll(echo => echo.SharedTopic.Lines == lines);
        Echo chosenEcho = candidates[Random.Range(0, candidates.Count)];

        _lines = lines;
        chosenEcho._lines = lines;
        chosenEcho._priority = priority;
        chosenEcho._dialogBox = chosenEcho.Say(lines, shake);
    }

    private HUD.HudPart Say(Dictionary<string, string[]> lines, float shake)
    {
        HUD.HUD hud = room.game.cameras[0].hud;
        CreatureDialogBox dialogBox = new(hud, _body);
        string[] personalityLines = PersonalityLines(lines);
        string color = ColorUtility.ToHtmlStringRGBA(_body!.LightColor);
        string text = HasMark(room.game) ? room.game.rainWorld.inGameTranslator.Translate(personalityLines[Random.Range(0, personalityLines.Length)]) : "...";

        dialogBox.NewMessage($"<color#{color}><shake{shake}>{text}", 60);

        if (HUDModuleManager.HUDModules.TryGetValue(hud, out var module))
        {
            module.creatureDialogBoxes.Add(dialogBox);
        }

        return dialogBox;
    }

    private string[] PersonalityLines(Dictionary<string, string[]> lines)
    {
        AbstractCreature.Personality p = _body!.abstractCreature.personality;
        (float Value, string Name)[] traits = [(p.energy, "energy"), (p.bravery, "bravery"), (p.aggression, "aggression"), (p.sympathy, "sympathy"), (p.dominance, "dominance"), (p.nervous, "nervous")];
        float threshold = Math.Min(0.6f, traits.Max().Value);

        return [.. traits.Where(trait => trait.Value >= threshold).SelectMany(trait => lines[trait.Name])];
    }

    private static bool HasMark(RainWorldGame game)
    {
        return game.session is StoryGameSession { saveState: var saveState }
            && (saveState.deathPersistentSaveData.theMark
                || saveState.saveStateNumber == MoreSlugcatsEnums.SlugcatStatsName.Saint
                || (ModManager.Watcher && saveState.saveStateNumber == WatcherEnums.SlugcatStatsName.Watcher));
    }
}
