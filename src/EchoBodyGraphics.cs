using UnityEngine;

namespace TwoFarGone;

internal class EchoBodyGraphics(EchoBody echoBody) : PlayerGraphics(echoBody)
{
    public override void Update()
    {
        base.Update();

        blink = 5;
        LookAtPoint(echoBody.bodyChunks[1].pos, 1f);

        foreach (var hand in hands)
        {
            hand.reachingForObject = true;
            hand.absoluteHuntPos = echoBody.bodyChunks[1].pos;
        }

        if (lightSource == null && echoBody.room.Darkness(echoBody.mainBodyChunk.pos) > 0f)
        {
            lightSource = new(echoBody.mainBodyChunk.pos, false, Color.Lerp(new Color(1f, 1f, 1f), echoBody.ShortCutColor(), 0.5f), echoBody)
            {
                setRad = 100f,
                setAlpha = 1f,
                requireUpKeep = true,
                noGameplayImpact = true
            };
            echoBody.room.AddObject(lightSource);
        }
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);

        foreach (var sprite in sLeaser.sprites)
        {
            if (sprite.alpha > 0f)
            {
                sprite.shader = rCam.game.rainWorld.Shaders["Hologram"];
                sprite.alpha = 0.93f;
            }
        }
    }

    public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        int playerNumber = echoBody.playerState.playerNumber;
        Color playerColor = RainWorld.PlayerObjectBodyColors[playerNumber];

        base.ApplyPalette(sLeaser, rCam, palette);

        RainWorld.PlayerObjectBodyColors[playerNumber] = playerColor;
    }

    public override void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer? newContatiner)
    {
        base.AddToContainer(sLeaser, rCam, newContatiner);

        foreach (var sprite in sLeaser.sprites)
        {
            rCam.ReturnFContainer("Bloom").AddChild(sprite);
        }
    }
}
