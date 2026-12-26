using System.Security.Permissions;
using BepInEx;

#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace TwoFarGone;

[BepInPlugin(GUID, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string GUID = "pjhgamma.twofargone";

    public const string Name = "Two Far Gone";

    public const string Version = "0.1.0";

    private void OnEnable() => EchoHooks.Apply();

    private void OnDisable() => EchoHooks.Undo();
}
