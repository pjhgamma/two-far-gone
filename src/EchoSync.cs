using RainMeadow;

namespace TwoFarGone;

internal static class EchoSync
{
    private static bool IsMeadowActive => ModManager.ActiveMods.Any(mod => mod.id == "henpemaz_rainmeadow");

    public static bool IsLocal(AbstractCreature abstractSlugpup) => !IsMeadowActive || IsLocalInMeadow(abstractSlugpup);

    public static void Send(AbstractCreature abstractSlugpup, bool isAlive)
    {
        if (IsMeadowActive)
        {
            Broadcast(abstractSlugpup, isAlive);
        }
    }

    private static bool IsLocalInMeadow(AbstractCreature abstractSlugpup) => abstractSlugpup.IsLocal();

    private static void Broadcast(AbstractCreature abstractSlugpup, bool isAlive)
    {
        if (OnlineManager.lobby != null && OnlinePhysicalObject.map.TryGetValue(abstractSlugpup, out OnlinePhysicalObject onlineSlugpup) && onlineSlugpup.isMine)
        {
            bool isFriend = Echoes.FriendsOf(abstractSlugpup).Any();

            foreach (var player in OnlineManager.players)
            {
                if (!player.isMe)
                {
                    player.InvokeRPC(Receive, onlineSlugpup, isAlive, isFriend);
                }
            }
        }
    }

    [SoftRPCMethod]
    private static void Receive(OnlinePhysicalObject? onlineSlugpup, bool isAlive, bool isFriend)
    {
        if (onlineSlugpup?.apo is AbstractCreature abstractSlugpup)
        {
            Echoes echoes = Echoes.Of(abstractSlugpup.world.game);

            if (isAlive)
            {
                echoes.Remove(abstractSlugpup);
            }
            else
            {
                echoes.Add(abstractSlugpup, isFriend);
            }
        }
    }
}
