using UnityEngine;
using VoidSea;
using Random = UnityEngine.Random;

namespace TwoFarGone;

internal partial class Echo(EntityID id, string slugpupState) : UpdatableAndDeletable, IDrawable
{
    private EchoBody? _body;

    private Vector2 _playerPosition;

    private float _phase;

    private float _spread;

    private VoidSeaScene? _voidSea;

    public EntityID ID { get; } = id;

    public string SlugpupState { get; } = slugpupState;

    public AbstractCreature? AbstractPlayer { get; set; }

    public bool IsFriend { get; set; }

    public bool IsNew { get; set; }

    public bool IsKilledByPlayer { get; set; }

    private GraphicsModule Graphics => _body!.graphicsModule;

    public override void Update(bool eu)
    {
        base.Update(eu);

        _body!.Move(CarouselPoint(room.game.clock));
        _body.Fade = Mathf.MoveTowards(_body.Fade, AbstractPlayer!.realizedCreature?.room == room && !AbstractPlayer.state.dead ? 1f : 0f, 0.05f);
        IsNew &= _body.Fade < 1f;
        UpdateDissolve();

        if (_body.dissolved < 1f)
        {
            UpdateMeow();
            UpdateChat();
        }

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

    public void Follow(Player player, float phase, int count)
    {
        _phase = phase;
        _spread = (count - 1) * 0.1f + 1f;

        if (player.room == null)
        {
            _playerPosition = room?.game.shortcuts.OnScreenPositionOfInShortCutCreature(room, player) ?? _playerPosition;

            return;
        }

        _playerPosition = player.mainBodyChunk.pos;

        if (room != player.room)
        {
            bool isSpawning = IsNew && _body == null;

            room?.RemoveObject(this);
            _body ??= new(player.room, _playerPosition, ID, SlugpupState);
            _body.EnterRoom(player.room, CarouselPoint(player.room.game.clock));
            player.room.AddObject(this);
            _voidSea = player.room.updateList.OfType<VoidSeaScene>().FirstOrDefault();

            if (isSpawning)
            {
                player.room.AddObject(new EchoDistortion(_body));
            }
        }
    }

    private Vector2 CarouselPoint(int clock)
    {
        float revolutions = clock / 40f * 64.68f / 60f / 4f;
        float angle = (revolutions + _phase) * Mathf.PI * 2f;
        float size = room?.shelterDoor?.IsClosing == true ? 0.5f : Mathf.Sin(revolutions * Mathf.PI) * 0.2f + 1f;

        return _playerPosition + new Vector2(Mathf.Cos(angle) * 55f, Mathf.Sin(angle) * 34f) * size * _spread;
    }

    private void UpdateDissolve()
    {
        if (_voidSea == null || _body!.dissolved >= 1f)
        {
            return;
        }

        float depth = _voidSea.Inverted ? _playerPosition.y - room.PixelHeight : -_playerPosition.y;

        _body.dissolved = Mathf.Max(_body.dissolved, Mathf.InverseLerp(0f, 6000f, depth));

        if (_body.dissolved >= 1f)
        {
            room.AddObject(new EchoDistortion(_body));
        }
    }

    private static int ReactionDelay() => Random.Range(20, 60);
}
