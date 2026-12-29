namespace TwoFarGone;

internal partial class Echo
{
    private static readonly Dictionary<string, string[]> _dissolveLines = new()
    {
        ["energy"] = ["Playing with you was the best!", "Thank you for all the fun!", "Don't be sad! I had so much fun!"],
        ["bravery"] = ["We made it together.", "Thank you for staying with me.", "It doesn't hurt. I promise."],
        ["aggression"] = ["I'd pick you again, every time.", "Thank you. For real.", "Don't go blaming yourself, okay?"],
        ["sympathy"] = ["I'm so happy I met you.", "Thank you for taking care of me.", "It's okay to miss me."],
        ["dominance"] = ["Aren't you glad you met me?", "I'll say thanks, just this once.", "You're the best! After me, of course."],
        ["nervous"] = ["I was never lonely with you...", "Thank you for not leaving me behind...", "It's warm... I'm okay..."]
    };

    private static readonly Dictionary<string, string[]> _birthLines = new()
    {
        ["energy"] = ["I didn't leave!", "Let's keep playing!", "It's not over yet!"],
        ["bravery"] = ["Still here.", "It doesn't hurt anymore.", "I'll protect you."],
        ["aggression"] = ["Who said I'm leaving?", "Why are you crying, dummy?", "You're not getting rid of me."],
        ["sympathy"] = ["Don't cry.", "It's not your fault.", "You're not hurt, are you?"],
        ["dominance"] = ["Where would I go?", "You'd be bored without me.", "You think that could stop me?"],
        ["nervous"] = ["I'm still around...", "I can see you with my eyes closed...", "I'm glad I'm not alone..."]
    };

    private static readonly Dictionary<string, string[]> _killedBirthLines = new()
    {
        ["energy"] = ["You startled me!", "Nothing can hit me now!", "We can still play!"],
        ["bravery"] = ["That was nothing.", "I already forgot about it.", "I'm still on your side."],
        ["aggression"] = ["That's old news.", "That barely hurt, dummy.", "I'm not mad at you."],
        ["sympathy"] = ["I don't hate you.", "Don't be sorry.", "Be nice to yourself, too."],
        ["dominance"] = ["I forgive you. I'm great like that.", "I won't sulk over this.", "I accept apologies in snacks."],
        ["nervous"] = ["I'm okay, so don't cry...", "I still like you...", "Hold me tight..."]
    };

    private static readonly Dictionary<string, string[]> _carryLines = new()
    {
        ["energy"] = ["I'm right here!", "Look at me, not that!", "Hehe, that tickles!"],
        ["bravery"] = ["I'm okay.", "You can put me down.", "I left all the hurt behind."],
        ["aggression"] = ["Don't make that face.", "I'm totally fine.", "Quit staring at it."],
        ["sympathy"] = ["Thanks for holding me.", "Am I too heavy?", "You're warm, even from here."],
        ["dominance"] = ["Carry me gently.", "I'm cute even asleep, right?", "Put me somewhere nice, okay?"],
        ["nervous"] = ["I look so comfy...", "It's nice being held like this...", "Let's rest a little..."]
    };

    private static readonly Dictionary<string, string[]> _ghostLines = new()
    {
        ["energy"] = ["Whoa, so big!", "Hi, hi!", "It's floating too!"],
        ["bravery"] = ["Like me.", "Let's get closer.", "I'm not lonely."],
        ["aggression"] = ["I'm not scared at all.", "Get behind me.", "We won't end up alone like that."],
        ["sympathy"] = ["I think it's all alone.", "Let's keep it company.", "I'm glad I have you."],
        ["dominance"] = ["I'm cuter.", "And I have a friend.", "Big deal."],
        ["nervous"] = ["I-It's too big...", "I'll stay behind you...", "Can I hold your tail...?"]
    };

    private static readonly Dictionary<string, string[]> _grabbedLines = new()
    {
        ["energy"] = ["Wiggle!", "Tickle it!", "Get out of there!"],
        ["bravery"] = ["Fight!", "Don't give up!", "Don't be scared!"],
        ["aggression"] = ["You'll pay for this!", "Stab it!", "Let my friend go!"],
        ["sympathy"] = ["Don't get hurt!", "Don't hurt them!", "Please be okay!"],
        ["dominance"] = ["Put them down right now!", "Do you know who I am?", "Now you've made me mad!"],
        ["nervous"] = ["No, no, no!", "Please let go!", "Don't take them away!"]
    };

    private static readonly Dictionary<string, string[]> _drownLines = new()
    {
        ["energy"] = ["Swim!", "Paddle, paddle! Splash!", "Kick harder!"],
        ["bravery"] = ["Stay calm.", "Look up!", "You can do it!"],
        ["aggression"] = ["Snap out of it!", "Don't dawdle!", "Don't you dare lose to water!"],
        ["sympathy"] = ["You need to breathe!", "Just a little more!", "I'm rooting for you!"],
        ["dominance"] = ["Hurry!", "You're stronger than water!", "My friend never loses!"],
        ["nervous"] = ["Air... air...", "Up, up...", "Don't sink..."]
    };

    private static readonly Dictionary<string, string[]> _sleepLines = new()
    {
        ["energy"] = ["I'm not sleepy! Yaaawn...", "Today was so much fun!", "Let's play again in our dreams!"],
        ["bravery"] = ["Sleep well.", "I'll keep watch.", "The rain doesn't scare me."],
        ["aggression"] = ["Just go to sleep already.", "Wake me and I'll be mad.", "The rain can't get in."],
        ["sympathy"] = ["Dream with me.", "Get some rest.", "You did great today."],
        ["dominance"] = ["This is my spot.", "I'll sleep if you pat me.", "Bet you'll dream about me."],
        ["nervous"] = ["Stay close...", "It's warm sleeping next to you...", "Today wasn't scary..."]
    };

    private static readonly Dictionary<string, string[]> _wakeLines = new()
    {
        ["energy"] = ["Let's go!", "It's morning!", "What are we playing today?"],
        ["bravery"] = ["Ready.", "I was waiting for you.", "Let's go farther today."],
        ["aggression"] = ["Morning already?", "I'm coming, like it or not.", "Don't get hurt today."],
        ["sympathy"] = ["Did you sleep well?", "Any good dreams?", "I'm happy to see you again."],
        ["dominance"] = ["You dreamed of me, right?", "Wake up, sleepyhead!", "I'll lead the way today."],
        ["nervous"] = ["I woke up, and you're still here...", "Can't we sleep a little more...?", "We're together today too, right?"]
    };

    private static readonly Dictionary<string, string[]> _meowLines = new()
    {
        ["energy"] = ["Over here, over here!", "Meow, meow!", "Meowing contest!"],
        ["bravery"] = ["Here.", "I'm right behind you.", "Don't worry."],
        ["aggression"] = ["I'm listening, okay?", "I'm not going anywhere.", "You called, so I came."],
        ["sympathy"] = ["I hear you.", "I missed you too.", "Call for me anytime."],
        ["dominance"] = ["You called?", "You like me that much?", "Your favorite is here!"],
        ["nervous"] = ["Yes, I'm here...", "You were calling me, right...?", "I'm happy you called..."]
    };
}
