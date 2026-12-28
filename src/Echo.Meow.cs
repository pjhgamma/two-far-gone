using Random = UnityEngine.Random;

namespace TwoFarGone;

internal partial class Echo
{
    private SoundID? _meow;

    private float _meowVolume;

    private int _meowDuration;

    private int _meowCounter;

    public void MeowBack(SoundID playerMeow, float volume)
    {
        bool isShort = playerMeow.value.EndsWith("Short", StringComparison.Ordinal);

        _meow = new SoundID(isShort ? "SlugcatMeowPupShort" : "SlugcatMeowPup");
        _meowVolume = volume;
        _meowDuration = isShort ? 6 : 10;
        _meowCounter = _meowDuration + Random.Range(20, 60);
    }

    private void UpdateMeow()
    {
        if (--_meowCounter == _meowDuration)
        {
            room.PlaySound(_meow!, _body!.mainBodyChunk.pos, _meowVolume * _body.Alpha, 1.3f);
        }

        _body!.IsMeowing = _meowCounter > 0 && _meowCounter <= _meowDuration;
    }
}
