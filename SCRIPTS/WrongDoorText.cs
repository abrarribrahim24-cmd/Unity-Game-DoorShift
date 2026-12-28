using UnityEngine;
using TMPro;
using System.Collections;

public class WrongDoorText : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TMP_Text textDisplay;

    [Header("Timing")]
    [SerializeField] private float delayBeforeTyping = 1.5f;
    [SerializeField] private float charactersPerSecond = 14f;
    [SerializeField] private float stayAfterTyping = 4f;
    [SerializeField] private float fadeOutTime = 1.2f;

    [Header("Typing Sound")]
[SerializeField] private AudioSource typingAudioSource;
[SerializeField] private AudioClip typingSound;

    private Coroutine currentRoutine;

    private int[] shuffledLineIndexes;
private int shuffledLinePosition = 0;

    private readonly string[] wrongDoorLines =
    {
        "Bro... you took that long to decide? You better not be this slow when somebody asks what you actually want in life.",
        "Bro, if choosing this had a job interview, you'd still be sitting outside deciding whether you're qualified.",
        "Nah bro... you really looked that confident just to be completely wrong. That's actually impressive.",
        "Bro, you got the confidence of somebody who knows everything and the decision-making of somebody who knows absolutely nothing.",
        "You know what's crazy? You probably call yourself a good decision-maker too. That's the funniest part.",
        "Bro... your brain had a whole meeting and still came back with that shit.",
        "You overthink everything except the part where you should probably think.",
        "Nah, don't make that face. You already know you fucked that one up.",
        "Bro... you really trusted yourself? After everything we've seen so far? Bold move.",
        "You looked like you had a master plan for a second. I almost respected you. Almost.",
        "Bro, your ego is doing way more work than your brain right now.",
        "You don't need more time to think. You need a second brain.",
        "Bro... imagine being this stubborn and still having this little clue what's going on.",
        "You know what I respect about you? Absolutely nothing about that decision.",
        "Bro, you keep acting like you're calculating something. You're just staring.",
        "Nahhh... don't tell me you actually convinced yourself that was smart.",
        "Bro, I would've trusted your instincts too... if they weren't clearly trying to ruin your life.",
        "You're making decisions like you've got nothing to lose. Meanwhile your dignity is right there begging for help.",
        "Bro... the way you hesitated, even your own brain didn't wanna take responsibility for that choice.",
        "You got that “trust me, I know what I'm doing” energy right before doing something incredibly stupid.",
        "Bro, you really think being confident makes you less wrong? That's adorable.",
        "You can blame luck if you want. It's probably easier than admitting that was just you.",
        "Bro... you're gonna sit there pretending that made sense? Be serious for like five seconds.",
        "You know you're cooked when even your backup plan looks embarrassed.",
        "Bro, your decision-making needs parental supervision.",
        "Nah bro, don't get mad at me. I'm just describing what everyone else is already thinking.",
        "You really said “I've got this” with the confidence of a man who absolutely does not have this.",
        "Bro... if confidence could make decisions for you, you'd be unstoppable. Unfortunately, you're the one driving.",
        "You don't need a hint. You need common sense. And apparently that's premium content.",
        "Bro, I've seen people make better choices while half asleep.",
        "You keep trusting your gut like your gut hasn't been snitching on you this entire time.",
        "Bro... you had all that confidence and absolutely nowhere useful to put it.",
        "I swear, watching you think is like watching a loading screen with no progress bar.",
        "Bro, you change your mind so much I'm starting to think your opinion has a cooldown.",
        "You really went from “easy” to “wait...” that fast? Damn, reality hit you quick.",
        "Bro, you don't need luck. You need somebody to take the controller away from you for five minutes.",
        "Nah, keep that same confidence. It'll make the next mistake even funnier.",
        "Bro... you're treating every decision like you're the smartest person alive. That's a dangerous amount of faith in yourself.",
        "You know what's wild? You probably would've argued with somebody who told you not to do that.",
        "Bro, you're not getting unlucky. You're just consistently creative with your mistakes.",
        "I love the confidence, bro. Completely misplaced, but I love it.",
        "Bro... you really thought nobody would notice that? I noticed before you even clicked.",
        "You can stare at it all you want. It's not gonna suddenly become a better decision because you looked serious.",
        "Bro, your pride is carrying you harder than your actual skill right now.",
        "You know you're in trouble when your first instinct was probably right and you still talked yourself out of it.",
        "Bro... you had one job, and somehow your ego made it a group project.",
        "Don't worry bro, everybody makes mistakes. Yours just seem to have a subscription plan.",
        "Bro, at this point I'm not questioning your choices anymore. I'm questioning the system that gave you permission to make them.",

        "Bro... you really looked at all the options and somehow found the one that felt the most wrong.",
        "I would've backed you on that one, bro. Then you actually did it. Never mind.",
        "You know what? I'm starting to think the problem isn't the decisions. It's the person making them.",
        "Bro, you had confidence, hesitation, logic, instinct... and somehow none of them won.",
        "Nah, that wasn't a bad decision. That was a decision with personality.",
        "Bro... I could actually hear your brain buffering from over here.",
        "You had so much time to think and somehow made the kind of choice people make in a panic.",
        "Honestly, bro, I don't even know whether to laugh or congratulate you for committing that hard.",
        "You know what your biggest talent might be? Making simple things unnecessarily complicated.",
        "Bro, I would've given you advice, but I'm starting to think you'd somehow turn that into a worse decision.",
        "That was bold, bro. Not smart. Just... incredibly bold.",
        "Bro, the confidence was beautiful. The result was not.",
        "You really looked at that situation and said, “Yeah, I'm the guy for this.” Incredible self-belief.",
        "I don't know what you were thinking, but apparently thinking wasn't the main activity.",
        "Bro... you almost had me convinced you knew what you were doing. Almost.",
        "You know when people say “learn from your mistakes”? Yeah... you're gonna need that one on repeat.",
        "Bro, I'm genuinely curious how you explained that decision to yourself.",
        "You didn't make the wrong choice quickly either. You took your time with it. That's commitment.",
        "Nah bro, I can't even roast you properly. You already did most of the work yourself.",
        "Bro... your instincts need an adult in the room.",
        "You ever make a decision and immediately regret it? Yeah, I can tell.",
        "Bro, that decision had absolutely no business coming out of your head with that much confidence.",
        "You know what would've helped there? Literally one second of common sense.",
        "Bro... somewhere, somehow, your future self just sighed.",
        "I would've said “good luck,” but honestly I don't think luck is qualified for this situation.",
        "Bro, you don't make mistakes. You create limited-edition disasters.",
        "That was one of those decisions where you finish making it and just stare at the ceiling afterward.",
        "Bro, I love how committed you are to being confidently incorrect.",
        "You really don't let uncertainty stop you, huh? Unfortunately, you also don't let certainty stop you.",
        "Bro... I'm beginning to understand why your plans need plans for the plans.",
        "You had one tiny moment where you could've changed your mind. And somehow you chose violence against your own judgment.",
        "Bro, that's the kind of decision you remember at three in the morning for absolutely no reason.",
        "You know what? Maybe you were onto something. I have no idea what it was, but you were definitely onto something.",
        "Bro... I've seen less confidence from people making life-changing decisions.",
        "Your brain really said “let's gamble on this” and then handed you the controller.",
        "Nah, bro. The way you committed to that was almost inspirational. The choice itself? Absolutely not.",
        "Bro, you somehow made hesitation look confident. I don't even know how that's possible.",
        "You don't need somebody to motivate you. You need somebody to occasionally say “bro, stop.”",
        "I would've stopped you, but honestly I wanted to see where this disaster was going.",
        "Bro... you really looked at that and thought, “Yeah, that's probably fine.” That's dangerous optimism.",
        "You know you're confident when you can be wrong and still look surprised that reality disagreed with you.",
        "Bro, your ability to turn a simple situation into a personal challenge is genuinely impressive.",
        "Nahhh... you actually committed to it. I thought you were joking.",
        "Bro, I'm not saying you need supervision... but I'm also not saying you don't.",
        "You had every opportunity to make a normal decision and decided to add lore to your own problems.",
        "Bro... that wasn't instinct. That was your brain throwing a coin and pretending it had a strategy.",
        "Honestly, I respect the confidence. I just wish it occasionally came with evidence.",
        "Bro, if determination was enough, you'd be unstoppable. Unfortunately, determination can't fix everything.",
        "You really walked into that decision like you had insider information. Who gave you the information? Your imagination?",
        "Bro... I don't think you need another chance. I think you need a completely different thought process.",
        "You know what? Keep going. At this point I'm genuinely curious how much worse your decision-making can get.",

        "Bro... I genuinely thought you were about to surprise me. You did. Just not in the way I hoped.",
        "Nah, bro, you can't keep making decisions like your future self isn't gonna remember this.",
        "You know what? I'm impressed. It takes a special kind of confidence to be that wrong that casually.",
        "Bro... I would've trusted you with my life. Then I remembered I've been watching you make decisions.",
        "That pause was interesting. You looked like wisdom was about to arrive. It didn't.",
        "Bro, your brain really said “we've got options” and then immediately abandoned the meeting.",
        "You know what's worse? You probably feel like that was actually a clever move.",
        "Nahhh, bro... there's no way you looked at that and thought, “yeah, that's the one.”",
        "Bro, I don't know what kind of strategy you're running, but apparently nobody told me the rules.",
        "You had confidence. You had time. You had options. Somehow we're still here.",
        "Bro... I can respect a bad decision. What I can't respect is how proud you looked making it.",
        "You really put your whole personality into that one choice, huh?",
        "Bro, I've got a question. At what point did that start sounding like a good idea to you?",
        "Nah, because you didn't accidentally do that. You thought about it. That's the part that's killing me.",
        "Bro... your confidence deserves its own separate investigation.",
        "You know, some people learn from experience. You seem determined to collect experiences first.",
        "Bro, I would've laughed less if you at least looked uncertain. But no... you looked convinced.",
        "That was such a confident mistake. Honestly, beautiful work.",
        "Bro... your logic took the day off and your ego covered the shift.",
        "You know what I would've done? Literally anything except that.",
        "Nah bro, I'm starting to think your brain enjoys making things difficult for you.",
        "You had that look like you just figured something out. I almost got excited.",
        "Bro... I don't even need to say anything. Your face already knows.",
        "Honestly, I'm beginning to think your worst enemy might just be your own confidence.",
        "Bro, that wasn't hesitation. That was your brain desperately trying to save you at the last second.",
        "You know what's impressive? You somehow made the wrong decision look like a personal achievement.",
        "Bro... please tell me you weren't actually thinking that was gonna work.",
        "Nah, I need you to explain that one. Not because I care... I just genuinely want to understand.",
        "Bro, you ever hear yourself think and just go, “yeah, that's probably enough thinking”?",
        "You really looked that serious while making that decision. That's what makes it so much funnier.",
        "Bro... I would've trusted a coin flip more, and the coin doesn't even have opinions.",
        "You know, confidence is usually a good thing. You're making a strong argument against it.",
        "Nah bro, you can't just make a decision like that and expect me to pretend I didn't see it.",
        "Bro... you had the opportunity to be reasonable, and apparently that sounded boring.",
        "I don't know what's more impressive: the decision or the confidence behind it.",
        "Bro, your brain really looked at common sense and said, “Nah, we've done enough today.”",
        "You know what? Maybe I'm being too harsh. Give me a minute to find something nice to say.",
        "Bro... still looking for it. Give me another minute.",
        "Nahhh, the confidence after that is actually insane. I respect the commitment.",
        "You didn't just make a questionable choice. You stood behind it like it had a lawyer.",
        "Bro, I'm starting to understand why you take so long to decide. Your brain has absolutely no agreement on anything.",
        "You ever make a choice so confidently that you immediately realize you should've been less confident?",
        "Bro... somewhere between thinking and doing, something went terribly wrong.",
        "I mean... technically you made a decision. Let's celebrate the small victories.",
        "Bro, that's one way to do it. Not the way I'd recommend, but definitely one way.",
        "Nah, bro... I can't even be mad. That was almost impressive. Almost.",
        "You know what I love? Watching confidence meet reality. Every single time.",
        "Bro... you had me for a second. I genuinely thought you knew something I didn't.",
        "Honestly, bro, if your decisions were a résumé, we'd need to have a serious conversation.",
        "Alright bro... I'm not even gonna say anything. You know exactly what you just did.",

        "Bro, don't be ashamed. At this point I'm pretty sure you're gay.",
        "Relax bro, being gay isn't embarrassing. Your gameplay is.",
        "Bro, you chose the wrong door AND unlocked a whole new sexuality.",
        "Bro, I'm not saying you're gay. I'm saying the evidence is becoming difficult to ignore.",
        "Bro, congratulations. You failed the door test and accidentally came out.",

        "Bro, you can't even choose the perfect door. How are you gonna choose the perfect girl?",
        "Bro, if choosing a door takes you this long, imagine you choosing a career.",
        "You just got rejected by a door, bro. Don't take it personally.",
        "Bro, you keep looking for the right door like you haven't been looking for the right girl your whole life.",
        "If your dating decisions are anything like your door decisions, I feel sorry for your future wife.",
        "Bro, you had two options and still chose the one that hates you.",
        "You want a perfect life, but you can't even survive a hallway.",
        "Bro, your future self just watched that decision and lost all hope.",
        "You really thought you were ready to make life decisions after choosing THAT door?",
        "Bro, I wouldn't trust you to choose a door, let alone choose your soulmate."
    };

    private void Awake()
    {
        if (textDisplay == null)
        {
            textDisplay = GetComponent<TMP_Text>();
        }

        if (textDisplay == null)
        {
            Debug.LogError(
                "WrongDoorText: TMP Text is NOT assigned!"
            );

            return;
        }

        textDisplay.text = "";
        textDisplay.enabled = false;
    }

    public void ShowRandomLine()
{
    if (wrongDoorLines.Length == 0)
        return;

    if (shuffledLineIndexes == null ||
        shuffledLineIndexes.Length != wrongDoorLines.Length ||
        shuffledLinePosition >= shuffledLineIndexes.Length)
    {
        CreateNewShuffle();
    }

    int randomIndex =
        shuffledLineIndexes[shuffledLinePosition];

    shuffledLinePosition++;

    ShowLine(wrongDoorLines[randomIndex]);
}

private void CreateNewShuffle()
{
    shuffledLineIndexes =
        new int[wrongDoorLines.Length];

    for (int i = 0; i < shuffledLineIndexes.Length; i++)
    {
        shuffledLineIndexes[i] = i;
    }

    for (int i = shuffledLineIndexes.Length - 1; i > 0; i--)
    {
        int randomIndex =
            Random.Range(0, i + 1);

        int temp =
            shuffledLineIndexes[i];

        shuffledLineIndexes[i] =
            shuffledLineIndexes[randomIndex];

        shuffledLineIndexes[randomIndex] =
            temp;
    }

    shuffledLinePosition = 0;
}

    public void ShowLine(string line)
    {
        if (textDisplay == null)
            return;

        if (string.IsNullOrEmpty(line))
            return;

        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        currentRoutine =
            StartCoroutine(TypeLine(line));
    }

    private IEnumerator TypeLine(string line)
    {
        yield return new WaitForSeconds(
            delayBeforeTyping
        );

        textDisplay.enabled = true;
        textDisplay.text = "";

        Color textColor =
            textDisplay.color;

        textColor.a = 1f;
        textDisplay.color = textColor;

        float delay =
            1f / charactersPerSecond;

        foreach (char character in line)
{
    textDisplay.text += character;

    if (typingAudioSource != null &&
        typingSound != null &&
        !char.IsWhiteSpace(character))
    {
        typingAudioSource.PlayOneShot(typingSound);
    }

    yield return new WaitForSeconds(delay);
}

        yield return new WaitForSeconds(
            stayAfterTyping
        );

        float timer = 0f;

        while (timer < fadeOutTime)
        {
            timer += Time.deltaTime;

            float progress =
                Mathf.Clamp01(
                    timer / fadeOutTime
                );

            textColor.a =
                1f - progress;

            textDisplay.color =
                textColor;

            yield return null;
        }

        textDisplay.text = "";
        textDisplay.enabled = false;

        textColor.a = 1f;
        textDisplay.color = textColor;

        currentRoutine = null;
    }
}