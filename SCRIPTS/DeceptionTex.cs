using UnityEngine;
using TMPro;

public class DeceptionText : MonoBehaviour
{
    [SerializeField] private TMP_Text deceptionText;

    private readonly string[] deceptionLines =
    {
        // =========================================================
        // DIRECT DOOR CLAIMS
        // =========================================================

        "DOOR 1 WAS CORRECT.",
        "DOOR 2 WAS CORRECT.",
        "DOOR 3 WAS CORRECT.",
        "DOOR 4 WAS CORRECT.",

        "DOOR 1 WAS WRONG.",
        "DOOR 2 WAS WRONG.",
        "DOOR 3 WAS WRONG.",
        "DOOR 4 WAS WRONG.",

        "CHOOSE DOOR 1.",
        "CHOOSE DOOR 2.",
        "CHOOSE DOOR 3.",
        "CHOOSE DOOR 4.",

        "THE CORRECT DOOR IS 1.",
        "THE CORRECT DOOR IS 2.",
        "THE CORRECT DOOR IS 3.",
        "THE CORRECT DOOR IS 4.",

        "DON'T CHOOSE DOOR 1.",
        "DON'T CHOOSE DOOR 2.",
        "DON'T CHOOSE DOOR 3.",
        "DON'T CHOOSE DOOR 4.",

        "DOOR 1 IS LYING.",
        "DOOR 2 IS LYING.",
        "DOOR 3 IS LYING.",
        "DOOR 4 IS LYING.",

        "DOOR 1 IS TELLING THE TRUTH.",
        "DOOR 2 IS TELLING THE TRUTH.",
        "DOOR 3 IS TELLING THE TRUTH.",
        "DOOR 4 IS TELLING THE TRUTH.",

        // =========================================================
        // NUMBER / LOGIC CLUES
        // =========================================================

        "THE CORRECT DOOR HAS AN EVEN NUMBER.",
        "THE CORRECT DOOR HAS AN ODD NUMBER.",
        "THE HIGHEST NUMBER IS CORRECT.",
        "THE LOWEST NUMBER IS CORRECT.",
        "THE HIGHEST NUMBER IS WRONG.",
        "THE LOWEST NUMBER IS WRONG.",

        "THE CORRECT DOOR IS NOT THE HIGHEST.",
        "THE CORRECT DOOR IS NOT THE LOWEST.",
        "THE CORRECT DOOR IS IN THE MIDDLE.",
        "THE CORRECT DOOR IS ON THE LEFT.",
        "THE CORRECT DOOR IS ON THE RIGHT.",

        "THE NUMBER IS THE CLUE.",
        "THE NUMBER IS NOT THE CLUE.",
        "IGNORE THE NUMBERS.",
        "LOOK AT THE NUMBERS.",
        "COUNT THE NUMBERS.",
        "DON'T COUNT THE NUMBERS.",

        "THE CORRECT NUMBER CONTAINS 5.",
        "THE CORRECT NUMBER CONTAINS 7.",
        "THE CORRECT NUMBER ENDS IN 0.",
        "THE CORRECT NUMBER ENDS IN 5.",
        "THE CORRECT NUMBER IS DIVISIBLE BY 3.",
        "THE CORRECT NUMBER IS DIVISIBLE BY 5.",
        "THE CORRECT NUMBER IS PRIME.",
        "THE CORRECT NUMBER IS NOT PRIME.",

        "THE NUMBER IS TELLING YOU EVERYTHING.",
        "THE NUMBER IS LYING TO YOU.",
        "THE NUMBERS CANNOT BE TRUSTED.",
        "THE NUMBERS NEVER LIE.",

        // =========================================================
        // NAME / WORD CLUES
        // =========================================================

        "THE NAME IS THE CLUE.",
        "THE NAME IS NOT THE CLUE.",
        "IGNORE THE NAMES.",
        "READ THE NAMES.",
        "COUNT THE LETTERS.",
        "DON'T COUNT THE LETTERS.",

        "THE LONGEST NAME IS CORRECT.",
        "THE SHORTEST NAME IS CORRECT.",
        "THE LONGEST NAME IS WRONG.",
        "THE SHORTEST NAME IS WRONG.",

        "THE CORRECT DOOR HAS TWO WORDS.",
        "THE CORRECT DOOR HAS THREE WORDS.",
        "THE CORRECT DOOR HAS THE STRANGEST NAME.",
        "THE CORRECT DOOR HAS THE MOST NORMAL NAME.",
        "THE CORRECT DOOR HAS THE LONGEST WORD.",
        "THE CORRECT DOOR HAS THE SHORTEST WORD.",

        "THE FIRST LETTER MATTERS.",
        "THE LAST LETTER MATTERS.",
        "THE MIDDLE LETTER MATTERS.",
        "THE LETTERS ARE LYING.",
        "THE WORDS ARE LYING.",

        // =========================================================
        // POSITION / RELATIONSHIP
        // =========================================================

        "THE CORRECT DOOR IS NEXT TO THE WRONG ONE.",
        "THE CORRECT DOOR IS BETWEEN TWO WRONG DOORS.",
        "THE CORRECT DOOR IS ON THE EDGE.",
        "THE CORRECT DOOR IS NOT ON THE EDGE.",
        "THE CORRECT DOOR IS BESIDE THE STRANGEST DOOR.",
        "THE CORRECT DOOR IS BESIDE THE SMALLEST NUMBER.",
        "THE CORRECT DOOR IS BESIDE THE BIGGEST NUMBER.",

        "THE LEFT DOOR KNOWS.",
        "THE RIGHT DOOR KNOWS.",
        "THE MIDDLE DOOR KNOWS.",
        "THE DOOR BESIDE IT KNOWS.",
        "THE DOOR OPPOSITE IT KNOWS.",

        // =========================================================
        // TRUTH / LIE LOGIC
        // =========================================================

        "THIS MESSAGE IS TRUE.",
        "THIS MESSAGE IS FALSE.",
        "THIS LINE IS LYING.",
        "THIS LINE IS TELLING THE TRUTH.",

        "EVERYTHING ABOVE IS A LIE.",
        "NOTHING ABOVE IS A LIE.",
        "SOME OF THIS IS TRUE.",
        "NONE OF THIS IS TRUE.",
        "ONE DOOR IS TELLING THE TRUTH.",
        "TWO DOORS ARE TELLING THE TRUTH.",
        "ONE DOOR IS LYING.",
        "TWO DOORS ARE LYING.",

        "THE WALL IS LYING.",
        "THE WALL IS TELLING THE TRUTH.",
        "THE DOORS ARE LYING.",
        "THE DOORS ARE TELLING THE TRUTH.",
        "THE NUMBERS ARE LYING.",
        "THE NAMES ARE LYING.",

        "TRUST THE WALL.",
        "DO NOT TRUST THE WALL.",
        "TRUST THE DOORS.",
        "DO NOT TRUST THE DOORS.",
        "TRUST THE NUMBERS.",
        "DO NOT TRUST THE NUMBERS.",

        // =========================================================
        // GUT FEELING
        // =========================================================

        "TRUST YOUR GUT.",
        "TRUST YOUR FIRST THOUGHT.",
        "IGNORE YOUR FIRST THOUGHT.",
        "YOUR GUT KNOWS.",
        "YOUR GUT IS WRONG.",
        "YOUR GUT IS RIGHT.",
        "DON'T THINK. JUST CHOOSE.",
        "THINK BEFORE YOU CHOOSE.",
        "STOP THINKING.",
        "THINK HARDER.",
        "DON'T OVERTHINK THIS.",
        "YOU'RE OVERTHINKING IT.",
        "YOU'RE NOT THINKING ENOUGH.",
        "YOUR FIRST INSTINCT IS CORRECT.",
        "YOUR FIRST INSTINCT IS WRONG.",

        // =========================================================
        // CONFIDENCE MANIPULATION
        // =========================================================

        "YOU KNOW THE ANSWER.",
        "YOU ALREADY KNOW.",
        "YOU HAVE DONE THIS BEFORE.",
        "YOU HAVE SEEN THIS PATTERN.",
        "YOU FOUND THE PATTERN.",
        "THERE IS NO PATTERN.",
        "YOU'RE LOOKING FOR A PATTERN THAT DOESN'T EXIST.",
        "YOU'RE MISSING THE PATTERN.",
        "YOU'RE MAKING THIS HARDER THAN IT IS.",
        "YOU'RE MAKING THIS EASIER THAN IT IS.",

        "YOU HAVE ENOUGH INFORMATION.",
        "YOU DON'T HAVE ENOUGH INFORMATION.",
        "YOU HAVE EVERYTHING YOU NEED.",
        "YOU DON'T KNOW ENOUGH YET.",
        "YOU SHOULD KNOW THIS.",
        "YOU SHOULD HAVE FIGURED IT OUT.",

        "YOU WERE GOING TO CHOOSE 1.",
        "YOU WERE GOING TO CHOOSE 2.",
        "YOU WERE GOING TO CHOOSE 3.",
        "YOU WERE GOING TO CHOOSE 4.",

        "YOU'RE ABOUT TO CHANGE YOUR MIND.",
        "DON'T CHANGE YOUR MIND.",
        "YOU CHANGED YOUR MIND.",
        "STOP HESITATING.",
        "WHY ARE YOU STILL STARING?",

        // =========================================================
        // DIRECT MANIPULATION
        // =========================================================

        "JUST PICK ONE.",
        "PICK THE OBVIOUS ONE.",
        "PICK THE LEAST OBVIOUS ONE.",
        "PICK THE DOOR YOU TRUST.",
        "PICK THE DOOR YOU DON'T TRUST.",
        "PICK THE DOOR YOU HATE.",
        "PICK THE DOOR YOU LIKE.",
        "PICK THE MIDDLE.",
        "PICK THE LEFT.",
        "PICK THE RIGHT.",
        "LOOK CLOSER.",
        "DON'T LOOK CLOSER.",
        "READ THE DOORS.",
        "IGNORE THE DOORS.",
        "LOOK AT THE WALL.",
        "IGNORE THE WALL.",
        "MAKE YOUR DECISION.",
        "STOP HESITATING.",
        "DO IT.",
        "DON'T DO IT.",

        // =========================================================
        // PLAYER PSYCHOLOGY
        // =========================================================

        "I KNOW WHAT YOU'RE THINKING.",
        "YOU THINK I DON'T KNOW.",
        "YOU DON'T TRUST YOURSELF.",
        "YOU TRUST THIS GAME TOO MUCH.",
        "YOU THINK YOU'RE SMART.",
        "YOU THINK YOU'RE SMARTER THAN THIS GAME.",
        "PROVE IT.",
        "PROVE THAT YOU CAN THINK.",
        "YOU'RE TRYING TOO HARD.",
        "YOU'RE NOT TRYING HARD ENOUGH.",

        "YOU'RE TOO SLOW.",
        "YOU'RE TOO FAST.",
        "THAT TOOK TOO LONG.",
        "YOU DIDN'T THINK LONG ENOUGH.",
        "YOU'RE AFRAID TO CHOOSE.",
        "YOU'RE AFRAID OF BEING WRONG.",
        "YOU'RE AFRAID OF LOSING POINTS.",
        "YOU'RE PLAYING IT SAFE.",

        "YOU WILL PICK THE WRONG ONE.",
        "YOU WILL PICK THE RIGHT ONE.",
        "YOU ARE ABOUT TO CHOOSE WRONG.",
        "YOU ARE ABOUT TO CHOOSE RIGHT.",
        "YOU WILL REGRET THAT CHOICE.",
        "YOU ALREADY REGRET IT.",

        // =========================================================
        // RAGEBAIT
        // =========================================================

        "THAT WAS YOUR BEST IDEA?",
        "I EXPECTED BETTER.",
        "YOU CALL THAT THINKING?",
        "NO WAY YOU FELL FOR THAT.",
        "YOU ACTUALLY BELIEVED ME?",
        "HAHA. LOOK AT YOU THINKING.",
        "BRO... THINK.",
        "BRO... PLEASE.",
        "IT'S LITERALLY JUST A DOOR.",
        "BRO, IT'S TWO DOORS.",
        "HOW ARE YOU LOSING TO WOOD?",
        "THE DOOR IS SMARTER THAN YOU.",
        "THE DOOR HAS MORE CONFIDENCE THAN YOU.",
        "YOU'RE BEING OUTSMARTED BY A WALL.",
        "YOUR COMPETITION IS A DOOR.",
        "AND THE DOOR IS WINNING.",
        "THIS SHOULD NOT BE THIS HARD.",
        "WHY ARE YOU MAKING THIS SO HARD?",
        "YOU'RE REALLY GOING TO PICK THAT?",
        "ARE YOU SURE ABOUT THAT?",
        "REALLY?",
        "THAT'S YOUR CHOICE?",
        "GOOD LUCK WITH THAT.",
        "OH NO...",
        "YOU'RE GOING TO REGRET THAT.",
        "I WOULDN'T DO THAT.",
        "BUT YOU DO YOU.",

        // =========================================================
        // GAMER / EGO
        // =========================================================

        "ARE YOU SURE YOU'RE A GAMER?",
        "GAMER LICENSE UNDER REVIEW.",
        "SKILL ISSUE DETECTED.",
        "YOUR GAMER LICENSE HAS EXPIRED.",
        "THIS IS WHAT YOU CALL SKILL?",
        "YOU'RE PLAYING LIKE IT'S YOUR FIRST DAY.",
        "YOU REALLY THINK YOU'RE GOOD AT THIS?",
        "DON'T EMBARRASS YOURSELF.",
        "YOUR EGO PICKED THAT DOOR.",
        "YOUR EGO IS WRONG.",
        "YOUR CONFIDENCE IS DOING ALL THE WORK.",
        "YOUR CONFIDENCE IS WRONG.",
        "YOUR BRAIN IS BUFFERING.",
        "YOUR BRAIN HAS LEFT THE CHAT.",
        "YOUR INNER GAMER IS CRYING.",
        "YOU'RE LOSING TO FOUR RECTANGLES.",
        "FOUR RECTANGLES. THAT'S YOUR OPPONENT.",
        "THE DOORS DON'T EVEN HAVE BRAINS.",
        "AND SOMEHOW YOU'RE STILL NERVOUS.",
        "NOOB DETECTED.",

        // =========================================================
        // ABSURD / RANDOM
        // =========================================================

        "THE FLOOR KNOWS THE ANSWER.",
        "THE CEILING DISAGREES.",
        "THE WALL HAS A DEGREE.",
        "THE CARPET VOTED FOR DOOR 3.",
        "THE SPOON KNOWS WHAT YOU DID.",
        "THE TOILET HAS BETTER JUDGEMENT THAN YOU.",
        "THE BANANA HAS BEEN INFORMED.",
        "YOUR SOCK KNOWS THE CORRECT DOOR.",
        "THE CEILING IS DISAPPOINTED.",
        "THE FLOOR HAS LOST FAITH IN YOU.",
        "THE WALL JUST LAUGHED AT YOU.",
        "THE DOORS ARE HAVING A MEETING.",
        "THE LEFT WALL WANTS A DIVORCE.",
        "THE RIGHT WALL HAS LAWYERS.",
        "THE FLOOR IS WATCHING.",
        "THE CEILING IS TAKING NOTES.",
        "SOMEONE TOLD THE DOORS YOUR PASSWORD.",
        "THE CARPET HAS CHOSEN.",
        "THE SPOON SAID NO.",
        "WHY IS THE WALL WET?",
        "WHY IS THE FLOOR JUDGING YOU?",
        "THE CEILING PICKED DOOR 3.",
        "THE FLOOR HATES DOOR 2.",
        "THE WALL WANTS DOOR 1.",
        "A DOOR HAS ALREADY WON.",
        "ONE OF THESE DOORS IS EMBARRASSED.",
        "THE WRONG DOOR IS WATCHING YOU.",
        "THE RIGHT DOOR IS SCARED.",
        "THE LAST PLAYER FAILED.",
        "THE LAST PLAYER KNEW.",

        // =========================================================
        // PERSONAL / ABSURD BAIT
        // =========================================================

        "ARE YOU AFRAID OF DOORS?",
        "WHY DID YOU BLINK?",
        "DID YOU JUST ASK THE DOOR FOR HELP?",
        "YOUR MOM WOULD PICK BETTER.",
        "YOUR DAD IS WATCHING.",
        "YOUR FUTURE SELF IS DISAPPOINTED.",
        "YOUR PAST SELF EXPECTED MORE.",
        "YOUR MOUSE KNOWS YOU'RE SCARED.",
        "YOUR KEYBOARD IS JUDGING YOU.",
        "THE COMPUTER KNOWS YOU'RE A NOOB.",
        "YOU PAID FOR A COMPUTER TO DO THIS?",
        "YOUR CAT WOULD PICK FASTER.",
        "A RANDOM MONKEY WOULD HAVE BETTER ODDS.",
        "THE MONKEY HAS BEEN PROMOTED.",
        "THE DOORS REQUESTED A BETTER PLAYER.",
        "DID THE DOOR HURT YOUR FEELINGS?",
        "WHY ARE YOU BLUSHING?",
        "BRO, IT'S WOOD.",

        // =========================================================
        // DRAMATIC
        // =========================================================

        "ONE CHOICE WILL DEFINE YOU.",
        "YOUR NEXT CHOICE MATTERS.",
        "THERE IS NO SECOND CHANCE.",
        "MAKE THE RIGHT CHOICE.",
        "CHOOSE WISELY.",
        "THIS IS WHERE YOU FAIL.",
        "THIS IS WHERE YOU WIN.",
        "YOUR LUCK ENDS HERE.",
        "YOUR LUCK STARTS HERE.",
        "YOU WERE WARNED.",
        "YOU CANNOT SAY YOU DIDN'T KNOW.",
        "THIS WAS YOUR LAST WARNING.",
        "YOU HAVE ONE JOB.",
        "DO NOT DISAPPOINT YOURSELF.",
        "THIS CHOICE MATTERS.",
        "EVERY CHOICE COUNTS.",
        "YOUR SCORE REMEMBERS.",
        "THE GAME REMEMBERS.",
        "YOU WILL REMEMBER THIS CHOICE.",

        // =========================================================
        // PURE CHAOS
        // =========================================================

        "THIS MESSAGE IS IMPORTANT.",
        "THIS MESSAGE IS COMPLETELY USELESS.",
        "IGNORE EVERYTHING I JUST SAID.",
        "ACTUALLY, DON'T IGNORE IT.",
        "WAIT.",
        "NO, GO.",
        "DON'T MOVE.",
        "WHY ARE YOU STILL HERE?",
        "THIS WASN'T SUPPOSED TO HAPPEN.",
        "NEVER MIND.",
        "I CHANGED MY MIND.",
        "YOU DIDN'T SEE THAT.",
        "DON'T ASK QUESTIONS.",
        "ASK QUESTIONS.",
        "THERE IS A REASON.",
        "THERE IS NO REASON.",
        "YOU'LL UNDERSTAND LATER.",
        "YOU WON'T UNDERSTAND LATER.",
        "SOMETHING IS WRONG.",
        "EVERYTHING IS FINE.",
        "THIS IS FINE.",
        "PROBABLY.",
        "GOOD LUCK, BRO.",
        "YOU'RE ON YOUR OWN.",
        "TRUST YOURSELF.",
        "TRUST NOBODY.",
        "HEH...",
        "NOOB."
    };

    private void Awake()
    {
        if (deceptionText == null)
        {
            deceptionText = GetComponent<TMP_Text>();
        }
    }

    public void ShowRandomLine()
    {
        if (deceptionText == null)
        {
            Debug.LogError(
                "DeceptionText: TMP Text is not assigned!"
            );

            return;
        }

        int randomIndex =
            Random.Range(0, deceptionLines.Length);

        deceptionText.text =
            deceptionLines[randomIndex];

        Debug.Log(
            "DECEPTION LINE: " +
            deceptionLines[randomIndex]
        );
    }
}