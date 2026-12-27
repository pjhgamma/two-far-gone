using System.Text.RegularExpressions;
using MoreSlugcats;
using UnityEngine;

namespace TwoFarGone;

internal class EchoBody : Player
{
    public EchoBody(Room room, Vector2 position, EntityID id, string slugpupState) : base(AbstractSlugpup(room, position, id, slugpupState), room.world)
    {
        CollideWithTerrain = false;
        gravity = 0f;
        customPlayerGravity = 0f;
        airFriction = 0.9f;
        waterFriction = 0.9f;
        bodyMode = BodyModeIndex.ZeroG;
        animation = AnimationIndex.ZeroGSwim;
        glowing = false;
        objectInStomach = null;
    }

    public override void InitiateGraphicsModule()
    {
        graphicsModule ??= new EchoBodyGraphics(this);
    }

    public void Move(Vector2 position)
    {
        mainBodyChunk.vel += Vector2.ClampMagnitude((position - mainBodyChunk.pos) * 0.015f, 3f);

        foreach (var chunk in bodyChunks)
        {
            chunk.Update();
        }

        foreach (var connection in bodyChunkConnections)
        {
            connection.Update();
        }
    }

    public void EnterRoom(Room newRoom, Vector2 position)
    {
        room = newRoom;
        abstractCreature.world = newRoom.world;
        abstractCreature.pos = newRoom.GetWorldCoordinate(position);
        abstractCreature.abstractAI.NewWorld(newRoom.world);

        foreach (var chunk in bodyChunks)
        {
            chunk.HardSetPosition(position + Vector2.down * chunk.index * bodyChunkConnections[0].distance);
            chunk.vel = Vector2.zero;
        }

        InitiateGraphicsModule();
        graphicsModule.Reset();
    }

    private static AbstractCreature AbstractSlugpup(Room room, Vector2 position, EntityID id, string slugpupState)
    {
        AbstractCreature abstractSlugpup = new(room.world, StaticWorld.GetCreatureTemplate(MoreSlugcatsEnums.CreatureTemplateType.SlugNPC), null, room.GetWorldCoordinate(position), id);

        abstractSlugpup.state.LoadFromString(Regex.Split(slugpupState, "<cB>"));

        return abstractSlugpup;
    }
}
