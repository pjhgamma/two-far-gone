using UnityEngine;

namespace TwoFarGone;

internal class Echo(EntityID id, string slugpupState) : UpdatableAndDeletable, IDrawable
{
    private EchoBody? _body;

    private Vector2 _playerPosition;

    private float _phase;

    public EntityID ID { get; } = id;

    public string SlugpupState { get; } = slugpupState;

    public AbstractCreature? AbstractPlayer { get; set; }

    public bool IsFriend { get; set; }

    private GraphicsModule Graphics => _body!.graphicsModule;

    public override void Update(bool eu)
    {
        base.Update(eu);

        _body!.Move(CarouselPoint(room.game.clock));
        Graphics.Update();
    }

    public override void Destroy()
    {
        base.Destroy();

        _body?.Destroy();
    }

    public void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) => Graphics.InitiateSprites(sLeaser, rCam);

    public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) => Graphics.DrawSprites(sLeaser, rCam, timeStacker, camPos);

    public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) => Graphics.ApplyPalette(sLeaser, rCam, palette);

    public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer? newContatiner) => Graphics.AddToContainer(sLeaser, rCam, newContatiner);

    public void Follow(Player player, float phase)
    {
        _phase = phase;

        if (player.room == null)
        {
            return;
        }

        _playerPosition = player.mainBodyChunk.pos;

        if (room != player.room)
        {
            room?.RemoveObject(this);
            _body ??= new(player.room, _playerPosition, ID, SlugpupState);
            _body.EnterRoom(player.room, CarouselPoint(player.room.game.clock));
            player.room.AddObject(this);
        }
    }

    private Vector2 CarouselPoint(int clock)
    {
        float angle = (clock / 40f * 64.68f / 60f / 4f + _phase) * Mathf.PI * 2f;

        return _playerPosition + new Vector2(Mathf.Cos(angle) * 55f, Mathf.Sin(angle) * 34f);
    }
}
