using UnityEngine;
using System.Collections.Generic;

public class DoorEncounter : MonoBehaviour
{
    [Header("Door Setup")]
    [SerializeField] private Transform[] doorPoints;
    [SerializeField] private DoorInteraction[] doors;
    [SerializeField] private GameObject[] blockers;

    [Header("Monster")]
    [SerializeField] private MonsterController monsterController;

    [Header("Deception")]
    [SerializeField] private DeceptionText deceptionText;

    [Header("Encounter Distance")]
    [SerializeField] private float minEncounterDistance = 35f;
    [SerializeField] private float maxEncounterDistance = 133f;

    [Header("Final Ending")]
    [SerializeField] private GameObject encounterFloor;

    private bool isActive = false;
    private bool encounterCompleted = false;

    private int correctDoorIndex = -1;

    private readonly string[] doorLines =
    {
        // =========================================================
        // NUMBER / LOGIC-LIKE NAMES
        // =========================================================

        "Even Steven",
        "Odd Man Out",
        "Lucky Seven",
        "Unlucky Seven",
        "Forty-Two",
        "Not Forty-Two",
        "The Bigger One",
        "The Smaller One",
        "Highest Bidder",
        "Lowest Bidder",
        "Half Price",
        "Double Trouble",
        "Prime Suspect",
        "Not Prime",
        "Three Times",
        "Divisible Dude",
        "Almost Even",
        "Almost Odd",
        "One Off",
        "Wrong Number",
        "Perfect Number",
        "Bad Number",
        "Good Number",
        "Number Two",
        "Number One",
        "Count Me",
        "Don't Count Me",

        // =========================================================
        // DIRECT / SUSPICIOUS NAMES
        // =========================================================

        "The Correct One",
        "Definitely Correct",
        "Probably Correct",
        "Correct-ish",
        "Trust Me",
        "Don't Trust Me",
        "Trust Yourself",
        "Your Choice",
        "Your Other Choice",
        "The Obvious One",
        "The Other One",
        "The Least Obvious",
        "The One You Want",
        "The One You Hate",
        "Your Gut",
        "Your Brain",
        "Your Ego",
        "Your Mistake",
        "Your Answer",
        "Not Your Answer",
        "Pick Me",
        "Don't Pick Me",
        "Choose Me",
        "Ignore Me",
        "Look Here",
        "Look Away",
        "This One",
        "Not This One",
        "Definitely Not",
        "Definitely Maybe",

        // =========================================================
        // CONTRADICTORY NAMES
        // =========================================================

        "Right Left",
        "Left Right",
        "Wrong Right",
        "Right Wrong",
        "Yes No",
        "No Yes",
        "True False",
        "False True",
        "Do Don't",
        "Don't Do",
        "Correct Wrong",
        "Wrong Correct",
        "Safe Danger",
        "Danger Safe",
        "Open Closed",
        "Closed Open",
        "First Last",
        "Last First",
        "Before After",
        "After Before",

        // =========================================================
        // POSITION-LIKE NAMES
        // =========================================================

        "Left Side",
        "Right Side",
        "Middle Child",
        "Edge Lord",
        "Center Point",
        "The Left One",
        "The Right One",
        "The Middle One",
        "First Place",
        "Last Place",
        "Next Door",
        "Other Door",
        "Door Next Door",
        "The Door Beside Me",
        "Not Beside Me",

        // =========================================================
        // LETTER / WORD-LIKE NAMES
        // =========================================================

        "Three Letters",
        "Four Letters",
        "Seven Letters",
        "Long Name",
        "Short Name",
        "Two Words",
        "Three Words",
        "First Letter",
        "Last Letter",
        "Middle Letter",
        "Odd Letters",
        "Even Letters",
        "Letter Count",
        "Count The Letters",
        "Alphabet Boy",
        "Alphabet Girl",
        "Starts With A",
        "Ends With X",
        "Secret Letter",
        "No Secret",

        // =========================================================
        // PSYCHOLOGICAL NAMES
        // =========================================================

        "Your First Thought",
        "Your Second Thought",
        "Your Doubt",
        "Your Instinct",
        "Your Logic",
        "Your Fear",
        "Your Confidence",
        "Your Confusion",
        "Your Suspicion",
        "Your Regret",
        "Your Bad Idea",
        "Your Good Idea",
        "The One You Feared",
        "The One You Expected",
        "The One You Ignored",
        "The One You Noticed",
        "The One You Almost Picked",
        "The One You Were Going To Pick",
        "The One You Changed From",
        "The One You Changed To",

        // =========================================================
        // FAKE CONFIDENCE
        // =========================================================

        "Definitely Me",
        "Probably Me",
        "Maybe Me",
        "Obviously Me",
        "Clearly Me",
        "Surely Me",
        "Could Be Me",
        "Not Me",
        "Absolutely Not",
        "Trust The Name",
        "Ignore The Name",
        "Read Me",
        "Don't Read Me",
        "You Know Me",
        "You Don't Know Me",
        "I Know",
        "I Don't Know",
        "Ask The Wall",
        "Ask Yourself",

        // =========================================================
        // ABSURD NAMES
        // =========================================================

        "Wet Accountant",
        "Bald Spoon",
        "Pigeon Lawyer",
        "Illegal Banana",
        "Angry Calculator",
        "Suspicious Sock",
        "Criminal Yogurt",
        "Emotional Chair",
        "Unemployed Fork",
        "Tax-Evading Potato",
        "Licensed Potato",
        "Divorced Spoon",
        "Nervous Banana",
        "Professional Toilet",
        "CEO Of Bread",
        "Retired Pencil",
        "Military Biscuit",
        "Quantum Sock",
        "Expired Lawyer",
        "Wet Mathematics",
        "Paper Pee",
        "Pee Paper",
        "Ceiling Juice",
        "Floor Milk",
        "Sock Water",
        "Toilet Bread",
        "Chair Sweat",
        "Window Meat",
        "Door Yogurt",
        "Wall Gravy",
        "Shoe Pudding",
        "Pillow Grease",
        "Blanket Pee",
        "Table Slime",
        "Ceiling Butter",
        "Wet Cheese",
        "Carpet Soup",
        "Paper Sausage",
        "Wet Biscuit",
        "Carpet Pickle",

        // =========================================================
        // ABSURD BUT SUSPICIOUSLY SPECIFIC
        // =========================================================

        "Pee Calculator",
        "Banana Lawyer",
        "Sock Dentist",
        "Toilet Professor",
        "Cheese Detective",
        "Pigeon Accountant",
        "Elbow Manager",
        "Bread Criminal",
        "Yogurt Engineer",
        "Spoon Gangster",
        "Carpet President",
        "Pickle Lawyer",
        "Meat Professor",
        "Butter Detective",
        "Toe Manager",
        "Angry Paper",
        "Wet Pencil",
        "Naked Chair",
        "Tired Spoon",
        "Evil Tissue",
        "Sad Bucket",
        "Suspicious Fork",
        "Hungry Wall",
        "Wet Calculator",
        "Confused Sock",
        "Illegal Pillow",
        "Broken Banana",
        "Criminal Tissue",
        "Nervous Spoon",
        "Dangerous Napkin",

        // =========================================================
        // RAGEBAIT NAMES
        // =========================================================

        "Pick Me.",
        "You Won't.",
        "Wrong One.",
        "Be Smart.",
        "Sure About That?",
        "Really?",
        "Think Harder.",
        "Coward.",
        "Do It.",
        "No Balls.",
        "Don't Overthink.",
        "Use Your Brain.",
        "That Was Stupid.",
        "Try Again, Genius.",
        "You Look Nervous.",
        "Don't Embarrass Yourself.",
        "You Already Know.",
        "Stop Staring.",
        "Probably.",
        "Definitely Not.",
        "Chat Is Lying.",
        "Chat Knows.",
        "Don't Trust Chat.",
        "Your Chat Chose Me.",
        "Your Gut Is Wrong.",
        "You Look Confused.",
        "Take Your Time, Genius.",
        "You Always Choose Wrong.",
        "You're Definitely Wrong.",
        "Don't Disappoint Me.",
        "My Lawyer Says Click Me.",
        "I'm Legally Correct.",
        "Probably Legal.",
        "This Is Probably Fine.",

        // =========================================================
        // PERSONAL / GAME EGO
        // =========================================================

        "Skill Issue",
        "Noob Door",
        "Gamer Door",
        "Pro Gamer",
        "Fake Gamer",
        "Your IQ",
        "Your Last Brain Cell",
        "Your Better Judgment",
        "Your Bad Judgment",
        "Your Skill",
        "Your Skill Issue",
        "Your Ego",
        "Your Shame",
        "Your Future Regret",
        "Your Career",
        "Your Final Exam",
        "Your Degree",
        "Your GPA",
        "Your Job Interview",
        "Your Boss",
        "Your Professor",

        // =========================================================
        // FAMILY / SOCIAL BAIT
        // =========================================================

        "Your Mom's Choice",
        "Your Dad's Choice",
        "Your Friend's Choice",
        "Your Bro's Choice",
        "Your Rival's Choice",
        "Your Crush's Choice",
        "Your Group Project",
        "Your Family Lawyer",
        "Your Therapist",
        "Your Accountant",

        // =========================================================
        // META / GAME-LIKE NAMES
        // =========================================================

        "The Developer's Favorite",
        "The Random One",
        "The Secret Door",
        "The Fake Secret",
        "The Real Secret",
        "The Tutorial Door",
        "The Wrong Tutorial",
        "The Final Door",
        "Definitely Not Final",
        "The Easy Door",
        "The Hard Door",
        "The Trap",
        "Not A Trap",
        "Definitely A Trap",
        "Probably A Trap",
        "The Boring Door",
        "The Funny Door",
        "The Door That Wins",
        "The Door That Loses",
        "The Door That Lies",

        // =========================================================
        // PURE CONFUSION
        // =========================================================

        "Maybe",
        "No",
        "Yes",
        "Probably",
        "Maybe Not",
        "Who Knows?",
        "Why Me?",
        "Why Not Me?",
        "It Depends",
        "Depends On What?",
        "Ask Again",
        "Wrong Question",
        "Correct Question",
        "Not The Question",
        "The Answer",
        "Not The Answer",
        "Almost The Answer",
        "The Other Answer",
        "Answer B",
        "Definitely B",
        "Not B",
        "Maybe B",
        "The First One",
        "The Second One",
        "The Other Other One",
        "That One",
        "No, That One",
        "Wait.",
        "Never Mind.",
        "Actually Me",
        "Actually Not Me",

        // =========================================================
        // EXTREME ABSURDITY
        // =========================================================

        "The Door Owes Me Money.",
        "Someone Ate The Wallpaper.",
        "Why Is The Chair Breathing?",
        "The Banana Has Lawyers.",
        "Someone Licked The Ceiling.",
        "The Toilet Has A Degree.",
        "The Carpet Knows.",
        "My Sock Has Custody.",
        "The Spoon Is Innocent.",
        "The Spoon Is Guilty.",
        "The Wall Is My Lawyer.",
        "The Floor Is My Witness.",
        "The Ceiling Saw Everything.",
        "The Pigeon Knows.",
        "The Banana Knows.",
        "The Sock Knows.",
        "The Door Knows.",
        "Nobody Knows.",
        "Everyone Knows.",
        "I Ate The Answer.",
        "My Therapist Chose Me.",
        "My Lawyer Chose Me.",
        "The Government Door.",
        "Tax Door.",
        "Emergency Banana.",
        "Wet Evidence.",
        "Illegal Mathematics.",
        "Forbidden Spoon.",
        "Suspicious Bread.",
        "Criminal Carpet."
    };

    private void Start()
    {
        SetupRandomDoors();
        ActivateEncounter();
    }

    public void SetupRandomDoors()
    {
        int currentScore = 0;

        if (ScoreManager.Instance != null)
            currentScore =
                ScoreManager.Instance.GetScore();

        int doorCount;

        if (currentScore < 2000)
        {
            doorCount = 2;
        }
        else if (currentScore < 3500)
        {
            doorCount =
                Random.Range(2, 4);
        }
        else
        {
            doorCount =
                Random.Range(2, 5);
        }

        correctDoorIndex =
            Random.Range(0, doorCount);

        // Reset every door and blocker.
        for (int i = 0; i < doors.Length; i++)
        {
            doors[i].enabled = true;

            doors[i].gameObject.SetActive(false);

            if (i < blockers.Length)
                blockers[i].SetActive(true);

            doors[i].ResetForNewEncounter();

            // IMPORTANT:
            // Explicitly tell every door which
            // DoorEncounter owns this encounter.
            doors[i].SetDoorEncounter(this);
        }

        // Shuffle door positions.
        int[] pointOrder =
        {
            0,
            1,
            2,
            3
        };

        for (int i = 0;
             i < pointOrder.Length;
             i++)
        {
            int randomIndex =
                Random.Range(
                    i,
                    pointOrder.Length
                );

            int temp =
                pointOrder[i];

            pointOrder[i] =
                pointOrder[randomIndex];

            pointOrder[randomIndex] =
                temp;
        }

        // Prevent duplicate door lines within
        // one encounter.
        List<int> availableLineIndexes =
            new List<int>();

        for (int i = 0;
             i < doorLines.Length;
             i++)
        {
            availableLineIndexes.Add(i);
        }

        // Create the active doors.
        for (int i = 0;
             i < doorCount;
             i++)
        {
            int pointIndex =
                pointOrder[i];

            doors[i].transform.position =
                doorPoints[pointIndex].position;

            bool correct =
                i == correctDoorIndex;

            doors[i].SetCorrectDoor(
                correct
            );

            int randomDoorNumber =
                Random.Range(10, 100);

            int randomLineListIndex =
                Random.Range(
                    0,
                    availableLineIndexes.Count
                );

            int lineIndex =
                availableLineIndexes[
                    randomLineListIndex
                ];

            availableLineIndexes.RemoveAt(
                randomLineListIndex
            );

            doors[i].SetDoorDisplay(
                doorLines[lineIndex],
                randomDoorNumber
            );

            doors[i].gameObject.SetActive(true);

            blockers[pointIndex].SetActive(false);

            Debug.Log(
                doors[i].name +
                " -> Point " +
                pointIndex +
                " | Correct: " +
                correct +
                " | Display: " +
                randomDoorNumber +
                " - " +
                doorLines[lineIndex] +
                " | OWNER: " +
                gameObject.name
            );
        }

        Debug.Log(
            "Doors this encounter: " +
            doorCount +
            " | Correct Door Index: " +
            correctDoorIndex +
            " | Current Score: " +
            currentScore +
            " | OWNER ENCOUNTER: " +
            gameObject.name
        );

        // Show a random deceptive wall message.
        if (deceptionText != null)
        {
            deceptionText.ShowRandomLine();
        }
    }

    public bool CanChooseDoor()
    {
        return isActive &&
               !encounterCompleted;
    }

    public void ActivateEncounter()
{
    isActive = true;
    encounterCompleted = false;


    Debug.Log(
        "ENCOUNTER ACTIVATED: " +
        gameObject.name
    );
}

    public void CompleteEncounter()
    {
        if (!isActive ||
            encounterCompleted)
            return;

        encounterCompleted = true;

        if (monsterController != null)
{
    monsterController.StopHunt();
}

        // Lock every door immediately.
        for (int i = 0;
             i < doors.Length;
             i++)
        {
            if (doors[i] != null)
            {
                doors[i].enabled = false;
            }
        }

        Debug.Log(
            "ENCOUNTER COMPLETED: " +
            gameObject.name +
            " | ALL DOORS LOCKED"
        );
    }

    public float GetRandomEncounterDistance()
    {
        return Random.Range(
            minEncounterDistance,
            maxEncounterDistance
        );
    }

    public void RemoveFloorForEnding()
    {
        if (encounterFloor == null)
        {
            Debug.LogError(
                "DoorEncounter: Encounter Floor is NOT assigned on " +
                gameObject.name
            );

            return;
        }

        encounterFloor.SetActive(false);

        Debug.Log(
            "FINAL ENCOUNTER FLOOR REMOVED FROM: " +
            gameObject.name
        );
    }
}