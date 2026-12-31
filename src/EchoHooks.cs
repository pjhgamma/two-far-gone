using MoreSlugcats;
using UnityEngine;

namespace TwoFarGone;

internal static class EchoHooks
{
    public static void Apply()
    {
        On.RainWorldGame.Update += On_RainWorldGame_Update;
        On.RainWorldGame.ShutDownProcess += On_RainWorldGame_ShutDownProcess;
        On.AbstractCreature.Die += On_AbstractCreature_Die;
        On.BodyPart.PushOutOfTerrain += On_BodyPart_PushOutOfTerrain;
        On.Player.Update += On_Player_Update;
        On.SaveState.BringUpToDate += On_SaveState_BringUpToDate;
        On.Room.PlaySound_SoundID_BodyChunk_bool_float_float += On_Room_PlaySound;
    }

    public static void Undo()
    {
        On.RainWorldGame.Update -= On_RainWorldGame_Update;
        On.RainWorldGame.ShutDownProcess -= On_RainWorldGame_ShutDownProcess;
        On.AbstractCreature.Die -= On_AbstractCreature_Die;
        On.BodyPart.PushOutOfTerrain -= On_BodyPart_PushOutOfTerrain;
        On.Player.Update -= On_Player_Update;
        On.SaveState.BringUpToDate -= On_SaveState_BringUpToDate;
        On.Room.PlaySound_SoundID_BodyChunk_bool_float_float -= On_Room_PlaySound;
    }

    private static void On_RainWorldGame_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self)
    {
        orig(self);

        if (self.processActive && !self.GamePaused && !self.wasAnArtificerDream)
        {
            Echoes.Of(self).Update(self);
        }
    }

    private static void On_RainWorldGame_ShutDownProcess(On.RainWorldGame.orig_ShutDownProcess orig, RainWorldGame self)
    {
        orig(self);

        Echoes.Detach(self);
    }

    private static void On_AbstractCreature_Die(On.AbstractCreature.orig_Die orig, AbstractCreature self)
    {
        if (self.state.alive && self.creatureTemplate.type == MoreSlugcatsEnums.CreatureTemplateType.SlugNPC && !self.world.game.wasAnArtificerDream)
        {
            Echoes.Of(self.world.game).Add(self);
        }

        orig(self);
    }

    private static void On_BodyPart_PushOutOfTerrain(On.BodyPart.orig_PushOutOfTerrain orig, BodyPart self, Room room, Vector2 basePoint)
    {
        if (self.owner is not EchoBodyGraphics)
        {
            orig(self, room, basePoint);
        }
    }

    private static void On_Player_Update(On.Player.orig_Update orig, Player self, bool eu)
    {
        orig(self, eu);

        if (self.isNPC && self.State.alive && !self.abstractCreature.world.game.wasAnArtificerDream && EchoSync.IsLocal(self.abstractCreature))
        {
            Echoes.Of(self.abstractCreature.world.game).Remove(self.abstractCreature);
        }
    }

    private static void On_SaveState_BringUpToDate(On.SaveState.orig_BringUpToDate orig, SaveState self, RainWorldGame game)
    {
        orig(self, game);

        Echoes.Of(game).Save(self);
    }

    private static ChunkSoundEmitter On_Room_PlaySound(On.Room.orig_PlaySound_SoundID_BodyChunk_bool_float_float orig, Room self, SoundID soundId, BodyChunk chunk, bool loop, float vol, float pitch)
    {
        if (chunk?.owner is Player { isNPC: false } player && soundId.value.StartsWith("SlugcatMeow", StringComparison.Ordinal))
        {
            Echoes.Of(self.game).MeowBack(player, soundId, vol);
        }

        return orig(self, soundId, chunk, loop, vol, pitch);
    }
}
