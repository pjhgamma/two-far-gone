using UnityEngine;

namespace TwoFarGone;

internal class EchoDistortion : CosmeticSprite
{
    private const int Duration = 40;

    private readonly EchoBody _echoBody;

    private int _time;

    public EchoDistortion(EchoBody echoBody)
    {
        _echoBody = echoBody;
        pos = echoBody.mainBodyChunk.pos;
        lastPos = pos;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);

        pos = _echoBody.mainBodyChunk.pos;

        if (++_time >= Duration || _echoBody.room != room)
        {
            Destroy();
        }
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = [new FSprite("Futile_White") { shader = rCam.game.rainWorld.Shaders["GhostDistortion"] }];

        AddToContainer(sLeaser, rCam, rCam.ReturnFContainer("Bloom"));
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        sLeaser.sprites[0].SetPosition(Vector2.Lerp(lastPos, pos, timeStacker) - camPos);
        sLeaser.sprites[0].scale = Mathf.Sin((_time + timeStacker) / Duration * Mathf.PI) * 100f / 16f;

        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
    }
}
