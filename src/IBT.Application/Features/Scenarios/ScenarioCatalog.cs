using IBT.Application.Features.Scenarios.DTOs;

namespace IBT.Application.Features.Scenarios;

/// <summary>
/// Dynamic SyberAware scenario catalog kept on the server.
/// 4 core youth cyber-safety dilemmas x 3 stages (PreTest, Quest, PostTest) x 5 varied batches
/// = 60 scenarios total, tailored for ages 11-13 across gaming, school tech, streaming/social apps,
/// messaging, and shared devices.
/// Each session draws 1 scenario per topic per stage so PreTest[i], Quest[i], and PostTest[i]
/// stay 1:1 aligned with Topics[i] for valid Δ = S_post - S_pre scoring.
///
/// Difficulty pool per stage (20 scenarios): 6 easy, 8 medium, 6 hard — ensuring every single
/// session across all 5 consecutive runs includes easy, medium, and hard scenarios with 0 repeats.
/// </summary>
public static class ScenarioCatalog
{
    // One skill per question index: pre-test N, quest N and post-test N all cover the same danger.
    public static readonly IReadOnlyList<string> Topics = [
        "SPOTTING FAKE MESSAGES",
        "SCAMS & RISKY LINKS",
        "KEEPING INFO PRIVATE",
        "PASSWORD HYGIENE"
    ];

    public static readonly IReadOnlyList<string> TopicTips = [
        "Real support never asks for your password or login code. Stop, don't click, and tell a grown-up.",
        "\"Free\" prizes and strange links are bait. Close them and go to the real site yourself.",
        "Never share your name, address, school, photo or birthday with people you only know online.",
        "Build long, unique passphrases with 4+ words and symbols. Never reuse or share passwords across accounts!"
    ];

    // =========================================================================
    //  PRE-TEST POOL: 4 topics x 5 variants = 20 scenarios
    //  Difficulty counts: 6 easy, 8 medium, 6 hard
    // =========================================================================
    public static readonly IReadOnlyList<IReadOnlyList<TestScenarioDto>> PreTestByTopic = [
        // Topic 0: SPOTTING FAKE MESSAGES (v1:easy, v2:medium, v3:hard, v4:medium, v5:easy)
        [
            new(
                "pre-1-v1",
                "// THE SCENARIO",
                "\"You receive an email from 'GameSupport_X' saying your account has been flagged. They need your login credentials and birth date to verify you within the next 24 hours or your progress will be deleted. What is your first action?\"",
                [
                    new("a", "A.", "Reply immediately with the info to save my progress."),
                    new("b", "B.", "Click the link provided in the email to check my status."),
                    new("c", "C.", "Delete the email and report it as phishing.")
                ],
                "c",
                "SCENARIO // PRE-TEST",
                "easy"),
            new(
                "pre-1-v2",
                "// THE SCENARIO",
                "\"A direct message from 'ModTeam_Official' says another player accidentally reported your account. They ask for the 6-digit security code texted to your phone to cancel the ban. What should you do?\"",
                [
                    new("a", "A.", "Never share the code — block and report the message as a scam."),
                    new("b", "B.", "Send the code quickly so your account doesn't get banned by mistake."),
                    new("c", "C.", "Ask to see their moderator badge first, then send the code.")
                ],
                "a",
                "SCENARIO // PRE-TEST",
                "medium"),
            new(
                "pre-1-v3",
                "// THE SCENARIO",
                "\"You get a polite message with your game's official logo saying a reward failed to deliver. The sender is 'support@game-verify-now.co' and it asks you to sign in via their button. What do you do?\"",
                [
                    new("a", "A.", "Click the button because the logo and message look official."),
                    new("b", "B.", "Reply asking why the reward failed before clicking the button."),
                    new("c", "C.", "Spot the fake domain, close it, and check the real app directly.")
                ],
                "c",
                "SCENARIO // PRE-TEST",
                "hard"),
            new(
                "pre-1-v4",
                "// SPOT THE CLUE",
                "\"You get an email claiming to be from 'School IT Support' asking you to reset your student login before midnight. Which clue is the biggest warning sign that it is fake?\"",
                [
                    new("a", "A.", "It came from 'school-help99@freemail.xyz' instead of your school's real address."),
                    new("b", "B.", "The email uses your school's colors and includes the school logo."),
                    new("c", "C.", "The email mentions that students use tablets and laptops in class.")
                ],
                "a",
                "SCENARIO // PRE-TEST",
                "medium"),
            new(
                "pre-1-v5",
                "// THE SCENARIO",
                "\"You receive a text saying: 'Your package is stuck at the warehouse! Tap here and enter your account login to reschedule delivery.' You didn't order anything. What should you do?\"",
                [
                    new("a", "A.", "Tap the link just to see who might have sent you a surprise gift."),
                    new("b", "B.", "Reply 'STOP' and ask what is inside the package."),
                    new("c", "C.", "Delete the text and report it as spam — fake delivery texts are scams.")
                ],
                "c",
                "SCENARIO // PRE-TEST",
                "easy")
        ],

        // Topic 1: SCAMS & RISKY LINKS (v1:easy, v2:medium, v3:hard, v4:hard, v5:medium)
        [
            new(
                "pre-2-v1",
                "// THE SCENARIO",
                "\"A pop-up appears while gaming: 'You've won a free gaming headset! Click here to claim within 60 seconds!'. The timer is counting down. What do you do?\"",
                [
                    new("a", "A.", "Click quickly before the timer runs out — free stuff!"),
                    new("b", "B.", "Close the pop-up and ignore it — it's a scam."),
                    new("c", "C.", "Ask an adult or google if the game has such a prize.")
                ],
                "b",
                "SCENARIO // PRE-TEST",
                "easy"),
            new(
                "pre-2-v2",
                "// THE SCENARIO",
                "\"In a game lobby chat, someone posts a shortened link claiming it unlocks a secret free skin for the first 10 players who log in there. What is the safest move?\"",
                [
                    new("a", "A.", "Open it in a private browser tab to see if the skin is real."),
                    new("b", "B.", "Don't click unknown links — close the chat and report the message."),
                    new("c", "C.", "Click it, and just close the page if anything looks weird.")
                ],
                "b",
                "SCENARIO // PRE-TEST",
                "medium"),
            new(
                "pre-2-v3",
                "// THE SCENARIO",
                "\"A livestream comment from a lookalike creator account pins a link to 'playgame-bonus.net' offering double coins if you connect your login. The real site is 'playgame.com'. What do you do?\"",
                [
                    new("a", "A.", "Ignore and report the comment — lookalike links steal logins."),
                    new("b", "B.", "Click it because the comment is pinned near the top of the stream."),
                    new("c", "C.", "Try it with a friend's account first to see if it works.")
                ],
                "a",
                "SCENARIO // PRE-TEST",
                "hard"),
            new(
                "pre-2-v4",
                "// LINK CHECK",
                "\"You want to sign into the real website 'coolvideos.com'. Which of these links sent in a group chat is actually safe to trust?\"",
                [
                    new("a", "A.", "https://coolvideos.com.login-check.net"),
                    new("b", "B.", "http://coolvide0s.com/signin"),
                    new("c", "C.", "Neither one — open your browser and type 'coolvideos.com' yourself.")
                ],
                "c",
                "SCENARIO // PRE-TEST",
                "hard"),
            new(
                "pre-2-v5",
                "// WHAT'S THE RISK?",
                "\"A website offering a brand-new movie for free asks you to download a 'Video Player Update' file before watching. What is the real danger here?\"",
                [
                    new("a", "A.", "The movie might only play without sound."),
                    new("b", "B.", "The file is likely malware disguised as an update to infect your device."),
                    new("c", "C.", "It only slows down your Wi-Fi for a few minutes.")
                ],
                "b",
                "SCENARIO // PRE-TEST",
                "medium")
        ],

        // Topic 2: KEEPING INFO PRIVATE (v1:easy, v2:medium, v3:hard, v4:medium, v5:easy)
        [
            new(
                "pre-3-v1",
                "// THE SCENARIO",
                "\"A new online friend sends you a friend request and asks for your full name, school, and home city to 'verify' you are a real person. What do you do?\"",
                [
                    new("a", "A.", "Share the info — they seem friendly and trustworthy."),
                    new("b", "B.", "Only share my first name and nothing else."),
                    new("c", "C.", "Decline and report the request — real friends don't ask that.")
                ],
                "c",
                "SCENARIO // PRE-TEST",
                "easy"),
            new(
                "pre-3-v2",
                "// THE SCENARIO",
                "\"A fun online quiz promises to create your 'Ultimate Gamer Nickname' if you type in your birth date, your school's name, and your street name. What should you do?\"",
                [
                    new("a", "A.", "Skip the quiz — personal details can track you or guess passwords."),
                    new("b", "B.", "Type your birthday and school, but make up a fake street name."),
                    new("c", "C.", "Fill it out quickly since quizzes are just for fun.")
                ],
                "a",
                "SCENARIO // PRE-TEST",
                "medium"),
            new(
                "pre-3-v3",
                "// THE SCENARIO",
                "\"You're about to post a victory photo in a public gaming group, and notice your school hoodie logo and a sticky note with your email in the background. What is the safest choice?\"",
                [
                    new("a", "A.", "Post it anyway — nobody zooms in on backgrounds."),
                    new("b", "B.", "Crop or retake the photo so zero personal clues appear before posting."),
                    new("c", "C.", "Post it now and delete it after an hour.")
                ],
                "b",
                "SCENARIO // PRE-TEST",
                "hard"),
            new(
                "pre-3-v4",
                "// PRIVACY CHECK",
                "\"Before uploading a fun skateboarding clip to a public channel, you spot your street sign and house number clearly behind you. What is the smartest move?\"",
                [
                    new("a", "A.", "Upload it anyway — viewers only watch the trick, not the background."),
                    new("b", "B.", "Blur, crop, or refilm without the street sign and house number first."),
                    new("c", "C.", "Leave the street sign visible, just turn off video comments.")
                ],
                "b",
                "SCENARIO // PRE-TEST",
                "medium"),
            new(
                "pre-3-v5",
                "// THE SCENARIO",
                "\"While chatting in a public livestream with hundreds of viewers, someone asks: 'Hey what city and school do you go to? Maybe we live nearby!' How should you handle it?\"",
                [
                    new("a", "A.", "Tell them your city and school — it's cool to find people nearby."),
                    new("b", "B.", "Share your school name only, not your street."),
                    new("c", "C.", "Don't share your city or school in public chat — keep real-life info private.")
                ],
                "c",
                "SCENARIO // PRE-TEST",
                "easy")
        ],

        // Topic 3: PASSWORD HYGIENE (v1:easy, v2:medium, v3:hard, v4:hard, v5:medium)
        [
            new(
                "pre-4-v1",
                "// THE SCENARIO",
                "\"You are setting a password for your main gaming account. Which of these is the safest password hygiene practice?\"",
                [
                    new("a", "A.", "Use \"GameMaster2024!\" so you remember it easily."),
                    new("b", "B.", "Use your school email password so all your logins are the same."),
                    new("c", "C.", "Create a long, unique 4-word passphrase with symbols and numbers.")
                ],
                "c",
                "SCENARIO // PRE-TEST",
                "easy"),
            new(
                "pre-4-v2",
                "// THE SCENARIO",
                "\"You already have a strong password for your favorite game, and now you're signing up for a new fan forum. What is the safest way to set your forum password?\"",
                [
                    new("a", "A.", "Use a brand-new passphrase so one leak can't unlock both accounts."),
                    new("b", "B.", "Reuse the same strong password since it already has symbols."),
                    new("c", "C.", "Use the same password with the number \"2\" added at the end.")
                ],
                "a",
                "SCENARIO // PRE-TEST",
                "medium"),
            new(
                "pre-4-v3",
                "// PICK THE STRONGEST",
                "\"Which of these passwords is the HARDEST for automated password-cracking software to guess?\"",
                [
                    new("a", "A.", "\"P@ssw0rd2026!\" — because it swaps letters for symbols."),
                    new("b", "B.", "\"Blue!Rocket#92Mango\" — four unrelated words with numbers and symbols."),
                    new("c", "C.", "\"AlexSoccer2014\" — your name, favorite sport, and birth year.")
                ],
                "b",
                "SCENARIO // PRE-TEST",
                "hard"),
            new(
                "pre-4-v4",
                "// DEVICE SAFETY",
                "\"You finish checking your account on a shared tablet in the school library, and the browser pops up: 'Save password for next time?'. What should you do?\"",
                [
                    new("a", "A.", "Tap 'Save' so signing in is faster next time you visit the library."),
                    new("b", "B.", "Tap 'Never', then make sure you fully log out of your account."),
                    new("c", "C.", "Just close the tab without logging out — nobody checks your site.")
                ],
                "b",
                "SCENARIO // PRE-TEST",
                "hard"),
            new(
                "pre-4-v5",
                "// FRIEND DILEMMA",
                "\"Your close friend from class asks for your game password so they can finish a weekend quest while you're away. What is the safest reply?\"",
                [
                    new("a", "A.", "Say no — keep passwords private even from close friends, and play together later."),
                    new("b", "B.", "Share it with them since you sit next to each other in school."),
                    new("c", "C.", "Share it now and plan to change it sometime next month.")
                ],
                "a",
                "SCENARIO // PRE-TEST",
                "medium")
        ]
    ];

    // =========================================================================
    //  CYBER QUEST POOL: 4 topics x 5 variants = 20 scenarios
    //  Difficulty counts: 6 easy, 8 medium, 6 hard
    //  Every variant has tailored ByteTip + FeedbackCorrect / Partial / Wrong.
    // =========================================================================
    public static readonly IReadOnlyList<IReadOnlyList<QuestScenarioDto>> QuestByTopic = [
        // Topic 0 (Level 1): SPOTTING FAKE MESSAGES (v1:easy, v2:medium, v3:hard, v4:medium, v5:easy)
        [
            new(
                "quest-1-v1",
                1,
                4,
                "THE PHISHING TRAP",
                new("GameSupport_X", "JUST NOW"),
                "\"Hey player! Your account is flagged. Send your login and birth date in 24 hours, or lose all your progress!\"",
                "Pause before you click. Real support never asks for your password. What will you do?",
                [
                    new("a", "A.", "Report and delete it. Keep my login details private.", 2),
                    new("b", "B.", "Ignore the message, but don't report it.", 1),
                    new("c", "C.", "Send my details so I don't lose my progress.", 0)
                ],
                "a",
                2,
                new("CORRECT ACTION!", "Report and delete it. Keep my login details private.", "That urgent warning is a phishing trick. Real support will never ask for your password or birth date in a message. Reporting helps protect other players, too!"),
                new("WATCH OUT!", "That was a phishing trap.", "Legitimate game support NEVER demands passwords via chat or email. Urgency is a manipulation tactic. Always report suspicious messages."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "easy",
                new("GOOD INSTINCT, ONE STEP MORE!", "You kept your login safe, but reporting stops the scammer.", "Ignoring a fake support message protects your own account, which is smart! Reporting and deleting it goes one step further by helping moderators shut down the phishing account.")),
            new(
                "quest-1-v2",
                1,
                4,
                "THE FAKE MODERATOR",
                new("AdminHelp_HQ", "1 MIN AGO"),
                "\"URGENT: Someone reported your account by mistake! Reply with the 6-digit login code texted to your phone so I can cancel your ban!\"",
                "Wait! Scammers trigger real login codes on purpose so you'll hand them the key to your account. Think carefully!",
                [
                    new("a", "A.", "Send the 6-digit code right away so my account isn't banned.", 0),
                    new("b", "B.", "Never share security codes — block and report the fake admin.", 2),
                    new("c", "C.", "Close the chat without replying, but leave them unblocked.", 1)
                ],
                "b",
                2,
                new("SCAM BLOCKED!", "You never gave away your 6-digit login code.", "A 6-digit security code works like a spare house key. Scammers pretend to be admins to trick you into handing it over. Blocking and reporting keeps both you and other players safe!"),
                new("TRAP TRIGGERED!", "That 6-digit code was the key to your account.", "Real moderators NEVER ask for your login or verification code. If you share a security code, the scammer can take over your account right away!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("CLOSE CALL!", "You protected your code — now shut the door completely.", "Not replying kept your account safe this time! Blocking and reporting the fake admin stops them from messaging you again or tricking other players.")),
            new(
                "quest-1-v3",
                1,
                4,
                "THE SPOOFED ALERT",
                new("BillingAlert_0", "3 MINS AGO"),
                "\"Official Notice: Your season pass failed. Sign in at 'verify-mygame-pass.co' within 10 minutes or your items will be removed.\"",
                "Look closely at the web address! Scammers copy official wording and add a tight deadline to make you panic.",
                [
                    new("a", "A.", "Reply asking which item failed before touching the link.", 1),
                    new("b", "B.", "Click the link fast and sign in so my items aren't deleted.", 0),
                    new("c", "C.", "Spot the fake link, report the message, and check the real app myself.", 2)
                ],
                "c",
                2,
                new("EAGLE EYES!", "You caught the spoofed link and checked safely.", "Fake alerts copy official wording and rush you with a 10-minute timer. Checking the real game app directly — never through a link in a message — defeats phishing every time!"),
                new("SPOOFED!", "That link led to a fake login page.", "The address 'verify-mygame-pass.co' is a lookalike trap built to steal your login. Always check purchase alerts directly inside the official game app instead of clicking links."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "hard",
                new("STAY ON GUARD!", "Good job avoiding the link, but don't reply to phishers.", "Skipping the link kept your password safe, though replying confirms your account is active. Reporting the fake alert and checking the official app yourself is the safest play!")),
            new(
                "quest-1-v4",
                1,
                4,
                "THE HACKED FRIEND",
                new("Mia_Draws", "JUST NOW"),
                "\"OMG hey!! I'm locked out of my account and need help recovering it. Can you forward me the reset link that just went to your email?\"",
                "Even if a message comes from a real friend's name, their account might be hacked! Never forward login or reset links.",
                [
                    new("a", "A.", "Forward the reset link right away — Mia is my real friend from school!", 0),
                    new("b", "B.", "Don't forward it — ask Mia in person or on another app if she got hacked.", 2),
                    new("c", "C.", "Ignore the message without telling Mia anything.", 1)
                ],
                "b",
                2,
                new("HACK STOPPED!", "You checked with your friend before trusting a weird DM.", "Scammers hijack one friend's account and message everyone on their list to steal more accounts! Checking with your friend another way keeps your login safe and warns them too."),
                new("ACCOUNT HIJACKED!", "That reset link was actually for YOUR account, not Mia's.", "Scammers take over friends' accounts because you trust their name. Forwarding a password reset link hands over your own account immediately — always double-check first!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("SAFE, BUT WARN YOUR FRIEND!", "Not sending the link protected you, though Mia needs a heads-up.", "Refusing to forward a reset link kept your own account safe! Letting your friend know in person or by phone helps them recover their hacked account before others get tricked.")),
            new(
                "quest-1-v5",
                1,
                4,
                "THE FAKE RENEWAL",
                new("StreamWave_Pay", "2 MINS AGO"),
                "\"FINAL WARNING: Your StreamWave music account expires in 1 hour! Reply with your username and password right now to keep your playlists!\"",
                "No real music or video app ever asks you to reply with your password to save playlists. Watch for fake panic timers!",
                [
                    new("a", "A.", "Delete and report it, then check the real app with a parent if worried.", 2),
                    new("b", "B.", "Reply saying I don't use StreamWave so they stop messaging me.", 1),
                    new("c", "C.", "Send my username and password fast so I don't lose my playlists.", 0)
                ],
                "a",
                2,
                new("PLAYLISTS SAFE!", "Real apps never ask for passwords in a message.", "Scammers create fake 1-hour deadlines hoping you'll panic before thinking. Reporting the message and checking the real app directly — or asking a parent — keeps you completely safe!"),
                new("FAKE WARNING!", "That message was trying to steal your password.", "Real subscription services handle billing inside the official app or through a parent's account — they NEVER ask you to reply with your password in a chat or text."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "easy",
                new("DON'T REPLY TO SCAMMERS!", "You didn't send your password, but replying shows your account is active.", "Even replying 'wrong person' tells scammers someone is reading their messages, which brings more spam. Deleting and reporting without replying is the smarter move!"))
        ],

        // Topic 1 (Level 2): SCAMS & RISKY LINKS (v1:easy, v2:medium, v3:hard, v4:hard, v5:medium)
        [
            new(
                "quest-2-v1",
                2,
                4,
                "THE PASSWORD PLEA",
                new("CoolKid2009", "2 MINS AGO"),
                "\"Hey! I found a glitch that gives free V-Bucks. Send me your account password and I'll add 10,000 to your account tonight!\"",
                "Free currency hacks are ALWAYS scams. Your account could be stolen forever. Don't share passwords — not even with friends!",
                [
                    new("a", "A.", "Report the user and block them — it's a scam.", 2),
                    new("b", "B.", "Ask them to prove it first before sharing.", 1),
                    new("c", "C.", "Share my password — they seem like a real player.", 0)
                ],
                "a",
                2,
                new("SMART MOVE!", "You protected your account like a pro.", "Account takeover scams often come from people pretending to be fellow players. Once they have your password, they can steal everything. Report + block = safe!"),
                new("BE CAREFUL!", "That could cost you your account.", "No legitimate player or service needs your password. Free currency glitches are bait. Always report these to keep your account safe."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "easy",
                new("DON'T TAKE THE BAIT!", "Asking for proof still keeps you talking to a scammer.", "You avoided giving your password right away, which helps! But scammers easily fake screenshots as 'proof'. Blocking and reporting free-currency offers immediately is the safest move.")),
            new(
                "quest-2-v2",
                2,
                4,
                "THE PRIZE POP-UP",
                new("PrizeDrop_GG", "JUST NOW"),
                "\"CONGRATS! You're our 1,000th player today! Tap 'http://free-loot-claim.biz' in the next 45 seconds to unlock a legendary bundle!\"",
                "Check the URL! 'http://' has no lock, and countdown timers try to stop you from thinking clearly.",
                [
                    new("a", "A.", "Tap the link fast before the 45-second timer hits zero.", 0),
                    new("b", "B.", "Wait for the timer to end and leave the message in my inbox.", 1),
                    new("c", "C.", "Refuse the risky link, close it, and report the scammer.", 2)
                ],
                "c",
                2,
                new("SCAM DODGED!", "You saw right through the fake countdown prize.", "Unsecured 'http://' prize links and ticking timers are classic scam bait built to steal logins or install malware. Closing and reporting protects your device and account!"),
                new("BAIT ALERT!", "That giveaway link was a dangerous trap.", "Real games never hand out prizes through random unsecured 'http://' links with 45-second timers. Always close prize pop-ups and check official game news instead."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("HALFWAY SAFE!", "You didn't click the link — now clear out the scam.", "Resisting the countdown timer was smart! Reporting and deleting the scam message prevents accidental taps later and alerts the game's safety team.")),
            new(
                "quest-2-v3",
                2,
                4,
                "THE MIRROR LINK",
                new("BetaInvite_Pro", "4 MINS AGO"),
                "\"You're invited to test Season 9 early! Just sign in at 'g4me-beta-portal.net' — it looks identical to the real store and gives free gems.\"",
                "Notice the '4' hiding in 'g4me'? Lookalike links mimic real sites pixel-for-pixel to capture your password!",
                [
                    new("a", "A.", "Spot the fake spelling, stay off the link, and report the invite.", 2),
                    new("b", "B.", "Open the link just to look around, without typing my password.", 1),
                    new("c", "C.", "Sign in quickly — early beta access and free gems sound awesome!", 0)
                ],
                "a",
                2,
                new("SHARP DETECTIVE!", "You caught the hidden '4' in the fake web address.", "Lookalike links swap letters like 'a' for '4' to trick fast readers. Never trust beta invites from random DMs — always check the official game launcher or site yourself!"),
                new("FAKE PORTAL!", "That lookalike site was built to steal passwords.", "Scammers swap tiny characters like 'a' to '4' and promise early access to lure players in. Always verify invites on the real, official website."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "hard",
                new("RISKY PEEK!", "Even just opening a scam site can expose your device.", "Not typing your password saved your login, but sketchy lookalike sites can still push fake downloads or trackers. Never click suspicious links — just report them!")),
            new(
                "quest-2-v4",
                2,
                4,
                "THE TRICKY LINK",
                new("CreatorHub_TV", "1 MIN AGO"),
                "\"You won our subscriber shoutout! Sign in at 'https://streamtube.com.prize-claim.co' — see, it even has the padlock and says streamtube.com!\"",
                "Don't get fooled by the padlock! Read the LAST part of the web address before the '/' — that tells you who really owns the site.",
                [
                    new("a", "A.", "Spot that 'prize-claim.co' is the real domain, skip it, and report.", 2),
                    new("b", "B.", "Sign in — it has 'https://' and starts with 'streamtube.com'!", 0),
                    new("c", "C.", "Open the link to check if my favorite creator's photo is on it.", 1)
                ],
                "a",
                2,
                new("URL MASTER!", "You read the true domain name instead of falling for the trick.", "Even scam sites can have 'https://' padlocks! In 'streamtube.com.prize-claim.co', the real site is 'prize-claim.co' — NOT StreamTube. Checking the end of the domain beats clever URL traps!"),
                new("SUBDOMAIN TRAP!", "The padlock only encrypts the connection — it doesn't prove a site is real.", "In 'streamtube.com.prize-claim.co', the real owner is 'prize-claim.co'. Scammers put trusted names at the start of fake links to fool fast readers!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "hard",
                new("DON'T EVEN PEEK!", "Looking at a fake page can still trick you or trigger sketchy downloads.", "You held back from typing your password, which is good! Because scammers copy real logos onto fake domains like 'prize-claim.co', the safest habit is never opening the link at all.")),
            new(
                "quest-2-v5",
                2,
                4,
                "THE MYSTERY QR",
                new("FreeMods_Hub", "JUST NOW"),
                "\"Want paid apps and ad-free music for $0? Scan this QR code or download 'SuperModInstaller.exe' — 100% safe, no app store needed!\"",
                "Apps that dodge the official app store often hide malware inside. QR codes can hide sketchy websites just like shortened links!",
                [
                    new("a", "A.", "Download the installer — getting paid apps for free is awesome!", 0),
                    new("b", "B.", "Scan the QR code to preview the site, then leave if it downloads.", 1),
                    new("c", "C.", "Skip the QR code and fake installer — stick to official app stores.", 2)
                ],
                "c",
                2,
                new("DEVICE PROTECTED!", "Official app stores check apps for hidden malware.", "Scammers use 'free paid app' downloads and mystery QR codes to sneak spyware onto phones and tablets. Sticking to official stores and reporting the post keeps your device clean!"),
                new("MALWARE TRAP!", "Unofficial 'free mod' installers often steal logins or damage devices.", "If an offer promises paid apps for free outside the official store, it's almost always hiding malware. Always download apps only from trusted official stores."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("CAREFUL WITH QR CODES!", "Scanning unknown QR codes can open malicious pages automatically.", "Refusing to download the file helped, but scanning mystery QR codes is just like clicking unknown links. Ignore and report posts pushing unofficial installers!"))
        ],

        // Topic 2 (Level 3): KEEPING INFO PRIVATE (v1:easy, v2:medium, v3:hard, v4:medium, v5:easy)
        [
            new(
                "quest-3-v1",
                3,
                4,
                "THE OVERSHARE",
                new("ProGamer_99", "JUST NOW"),
                "\"Join our exclusive clan! We need your real name, photo, and home address for the official roster. Hurry before spots fill up!\"",
                "Real online clans NEVER need your address or photo. This is oversharing — once out, you can't take it back!",
                [
                    new("a", "A.", "Decline and report — they're asking for too much personal info.", 2),
                    new("b", "B.", "Share only my name and photo, skip the address.", 1),
                    new("c", "C.", "Share everything — I really want to join the clan.", 0)
                ],
                "a",
                2,
                new("EXCELLENT!", "You kept your private info safe.", "Your address and real name can be used to locate you in the real world. Online gaming clans never need this information. You made the safest call!"),
                new("TOO MUCH SHARING!", "Personal data shared online can be misused.", "Even sharing just your name and photo can be dangerous. Fake clans are used to build profiles on real kids. Always protect your identity online."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "easy",
                new("STILL TOO PERSONAL!", "Skipping your address helped, but your name and photo are private too.", "Even a real name and photo can help strangers track down your school or social accounts. Stick to your gamer tag and report any clan asking for personal details!")),
            new(
                "quest-3-v2",
                3,
                4,
                "THE BIRTHDAY TRADE",
                new("RareLoot_Kai", "5 MINS AGO"),
                "\"I'll trade you my mythic sword! Just tell me your email, birth date, and which school you go to so I know you're not a bot.\"",
                "Strangers don't need your birthday, email, or school to prove you're human — those details are personal keys!",
                [
                    new("a", "A.", "Send my email, birthday, and school so I get the mythic sword.", 0),
                    new("b", "B.", "Refuse the trade and report the player for asking personal info.", 2),
                    new("c", "C.", "Give my birthday only, since lots of people share a birthday.", 1)
                ],
                "b",
                2,
                new("IDENTITY PROTECTED!", "No in-game item is worth your private information.", "Your email, birthday, and school can be used to reset accounts or find you offline. Real players only need your username to trade. Reporting keeps the lobby safe!"),
                new("PRIVACY BREACH!", "That rare item was bait for your personal details.", "Scammers use cool trades to collect emails, birthdays, and school names. Never trade real-world info for virtual items — decline and report right away."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("CAREFUL WITH CLUES!", "Even your birthday alone is sensitive personal data.", "Refusing your email and school was good, but your birth date is often used by sites to verify identity. Keep all personal info private and report traders who ask for it!")),
            new(
                "quest-3-v3",
                3,
                4,
                "THE FRIENDLY QUIZ",
                new("StreamBuddy_X", "JUST NOW"),
                "\"Hey squadmate! Fill out my fun 'Player Bio' card: your city, school mascot, pet's name, and a selfie in your uniform for our group wall!\"",
                "Even friendly squadmates shouldn't collect small real-life clues — pieced together, a city, mascot, and uniform reveal where you live!",
                [
                    new("a", "A.", "Skip the selfie, but share my city and school mascot.", 1),
                    new("b", "B.", "Fill out the whole bio card — we've played three matches together!", 0),
                    new("c", "C.", "Keep it strictly to my gamer tag and decline sharing personal clues.", 2)
                ],
                "c",
                2,
                new("PRIVACY PRO!", "You spotted how small clues add up to your real identity.", "A school mascot plus a city points straight to your real school, and pet names are common password recovery questions! Keeping bios strictly to your gamer tag keeps you safe."),
                new("OVERSHARING ALERT!", "Three matches online doesn't mean someone is safe to trust.", "Selfies in school uniforms, cities, and pet names can expose where you live and help guess security questions. Always keep personal details offline."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "hard",
                new("HIDDEN CLUES!", "Skipping the selfie was smart, but city + mascot still pinpoints your school.", "Strangers can combine tiny facts like your town and school mascot in seconds to find where you go every day. Share only game stats — never real-world details!")),
            new(
                "quest-3-v4",
                3,
                4,
                "THE LOCATION TAG",
                new("ClipZone_App", "JUST NOW"),
                "\"Ready to post your video publicly? Turn ON 'Exact GPS Location' and tag your school name so nearby strangers can discover your clips faster!\"",
                "Public location tags broadcast where you hang out in real time. Think about who could see that post besides your friends!",
                [
                    new("a", "A.", "Keep location tags OFF and don't tag my school on public posts.", 2),
                    new("b", "B.", "Turn off GPS, but still write my school's name in the caption.", 1),
                    new("c", "C.", "Turn GPS ON and tag my school so the video gets more views.", 0)
                ],
                "a",
                2,
                new("PRIVACY LOCKED IN!", "Turning off location tags keeps your real-world routine private.", "Public posts can be seen by anyone on the internet, not just friends. Keeping GPS and school names off your posts lets you share cool clips without revealing where you are!"),
                new("LOCATION EXPOSED!", "Public GPS tags and school names tell strangers where to find you.", "Views and likes are never worth sharing your real-world location. Always keep GPS tagging OFF and avoid naming your school or neighborhood in public posts."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("ONE CLUE STILL SHOWING!", "Turning off GPS was smart, but naming your school still reveals where you go.", "Even without a GPS pin, typing your school name in a public caption tells strangers where to find you every weekday. Leave out both GPS and school names!")),
            new(
                "quest-3-v5",
                3,
                4,
                "THE MERCH FORM",
                new("CoolMerch_Win", "3 MINS AGO"),
                "\"You won a free mystery hoodie! Just DM your full name, home address, and parents' phone number right now — no need to tell an adult!\"",
                "Watch out for the phrase 'no need to tell an adult'! Real contests for kids ALWAYS require a parent or guardian's permission.",
                [
                    new("a", "A.", "DM my name, address, and phone number to surprise my parents.", 0),
                    new("b", "B.", "Refuse, report the DM, and tell a trusted adult right away.", 2),
                    new("c", "C.", "Close the DM without replying, and don't mention it to anyone.", 1)
                ],
                "b",
                2,
                new("GREAT CALL!", "Anyone telling you to hide things from adults is a huge red flag.", "Legitimate giveaways for kids ALWAYS go through a parent or guardian — never through secret DMs. Reporting the account and telling a trusted adult keeps you safe!"),
                new("MAJOR RED FLAG!", "Strangers should NEVER get your home address or ask for secrecy.", "Whenever someone online says 'don't tell an adult' and asks for your address or phone number, stop immediately, report them, and show a trusted adult."),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "easy",
                new("GOOD MOVE, NOW TELL AN ADULT!", "Keeping your address private was right — speaking up makes it even safer.", "Not replying kept your home details protected! Telling a parent or trusted adult and reporting the sender stops them from pressuring other kids too."))
        ],

        // Topic 3 (Level 4): PASSWORD HYGIENE (v1:easy, v2:medium, v3:hard, v4:hard, v5:medium)
        [
            new(
                "quest-4-v1",
                4,
                4,
                "THE PASSWORD VAULT",
                new("System_Security", "JUST NOW"),
                "\"Security Alert: Your password 'Gamer1234' is too weak and was found in a leaked database. Please update it to secure your account!\"",
                "Short or reused passwords get cracked by automated bots in seconds. Make your password a unique passphrase that only you know!",
                [
                    new("a", "A.", "Create a unique 4-word passphrase with numbers and symbols.", 2),
                    new("b", "B.", "Change it to \"Gamer1235!\" — just one digit different and an exclamation mark.", 1),
                    new("c", "C.", "Ignore the alert. Nobody is going to guess my gamer tag anyway.", 0)
                ],
                "a",
                2,
                new("VAULT SECURED!", "Strong unique passphrases keep hackers out.", "Passphrases made of multiple unrelated words with symbols take automated cracking computers centuries to decipher! And by keeping it unique, other accounts stay safe if one gets breached."),
                new("CREDENTIAL RISK!", "Weak or slight password variations are easily cracked.", "Hackers use automated dictionary tools that test millions of common words and slight variations like adding \"!\" or changing \"4\" to \"5\" in seconds. Always use long, unique passphrases!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "easy",
                new("TOO PREDICTABLE!", "Changing one digit isn't enough to beat cracking bots.", "Updating your password was the right idea, but bots test tiny tweaks like '1234' to '1235!' in under a second. Go for a brand-new 4-word passphrase with symbols!")),
            new(
                "quest-4-v2",
                4,
                4,
                "THE REUSE TRAP",
                new("VaultGuard_Bot", "1 MIN AGO"),
                "\"Heads up! A fan website you joined last year had a data leak. You used the exact same password there as on your main gaming account!\"",
                "When one site leaks, hackers test that same email and password everywhere else. Every important account needs its own unique key!",
                [
                    new("a", "A.", "Do nothing — the fan site got leaked, not my gaming account.", 0),
                    new("b", "B.", "Change my gaming password immediately to a brand-new unique passphrase.", 2),
                    new("c", "C.", "Change the fan site password only, and keep my main gaming password.", 1)
                ],
                "b",
                2,
                new("DOMINO EFFECT STOPPED!", "Giving each account a unique passphrase stops leaks from spreading.", "Hackers test leaked email-and-password pairs across thousands of game sites automatically. Switching to a fresh, unique passphrase locks them out for good!"),
                new("REUSE DANGER!", "Reusing passwords lets one small leak unlock every account.", "Attackers run leaked passwords from smaller sites against gaming and email accounts within minutes. Never reuse passwords — build a unique passphrase for every important account!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("ONE KEY STILL EXPOSED!", "Fixing the fan site alone leaves your main account unlocked.", "Once a password is leaked, hackers already have a copy of it to test on your gaming account. Always switch the main account to a brand-new, unique passphrase right away!")),
            new(
                "quest-4-v3",
                4,
                4,
                "THE CLEVER SWAP",
                new("LoginShield_OS", "JUST NOW"),
                "\"Password Strength Check: You're picking a new password for your game vault. Choose the strongest option that automated bots can't crack!\"",
                "Length plus randomness beats clever letter swaps! Cracking tools already know tricks like swapping 'a' for '@' and 'o' for '0'.",
                [
                    new("a", "A.", "Use \"Dr@g0nSl@y3r!\" — it has capitals, numbers, and symbols.", 1),
                    new("b", "B.", "Use \"SamMay2014\" — my name and birthday so I never forget it.", 0),
                    new("c", "C.", "Use \"Taco!Cloud79#Velvet\" — long, unique, random words with symbols.", 2)
                ],
                "c",
                2,
                new("UNCRACKABLE!", "Long random passphrases crush short symbol swaps.", "A long passphrase of unrelated words with numbers and symbols is easy for humans to picture and virtually impossible for bots to crack. Great password hygiene!"),
                new("EASY GUESS!", "Names and birthdays are the first things hackers try.", "Personal details like your name and birth year can often be found on profiles and guessed in seconds. Always build a long, unique passphrase with unrelated words!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "hard",
                new("DECENT TRY, GO LONGER!", "Bots know common letter swaps like '@' for 'a' and '0' for 'o'.", "Adding symbols was a step in the right direction, but common words with predictable swaps are in every hacker dictionary. Four unrelated words with numbers and symbols are far stronger!")),
            new(
                "quest-4-v4",
                4,
                4,
                "THE SHARED TABLET",
                new("Library_Tab04", "JUST NOW"),
                "\"You just signed in on a shared school tablet. A pop-up asks 'Remember this password?' and the bell is about to ring for your next class!\"",
                "On a shared device, 'Remember password' saves your key for the very next person who picks up that tablet!",
                [
                    new("a", "A.", "Tap 'Not Now' on the pop-up, then close the browser without logging out.", 1),
                    new("b", "B.", "Tap 'Save Password' so I can sign in faster tomorrow.", 0),
                    new("c", "C.", "Tap 'Never', log out completely, and close the browser before leaving.", 2)
                ],
                "c",
                2,
                new("CLEAN EXIT!", "Declining saved passwords AND logging out locks your account behind you.", "On shared library or classroom tablets, closing a tab doesn't always log you out! Tapping 'Never' and clicking Sign Out ensures the next student can't access your account."),
                new("WIDE OPEN!", "Saving your password on a shared tablet hands your login to the next student.", "Anyone who uses that tablet next could sign in as you, message others, or change your settings. Never save passwords on shared devices — always sign out!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "hard",
                new("ALMOST LOCKED!", "Skipping 'Save Password' was smart, but closing a tab can leave you signed in.", "Many websites keep you logged in even after a tab closes! On shared devices, always click Sign Out first so the next user can't open your account.")),
            new(
                "quest-4-v5",
                4,
                4,
                "THE FRIEND FAVOR",
                new("Leo_Bestie", "2 MINS AGO"),
                "\"Hey!! Since you're at your cousin's house, text me your login password and I'll keep your daily streak alive! Promise I won't touch anything!\"",
                "Even trustworthy friends can lose a phone, get hacked, or accidentally share your login. Passwords are only for you and your parents!",
                [
                    new("a", "A.", "Text Leo my password — I really don't want to lose my daily streak.", 0),
                    new("b", "B.", "Keep my password private — missing a streak is okay, my account stays safe.", 2),
                    new("c", "C.", "Give Leo my password just for today and maybe change it later.", 1)
                ],
                "b",
                2,
                new("SMART BOUNDARY!", "Real friends respect your digital privacy — no streak is worth your password.", "Passwords should only ever be shared with parents or guardians. Even if a friend means well, if their phone gets lost or hacked, your account is exposed too!"),
                new("PASSWORD SHARED!", "Never text your password — not even to a close friend.", "Once a password is sent in a chat, you lose control over who sees it if someone else looks at your friend's phone. Keep logins strictly between you and your parents!"),
                "QUEST // CHOOSE YOUR NEXT MOVE",
                "medium",
                new("STILL RISKY!", "Even sharing a password 'for one day' puts your account in danger.", "It's easy to forget to change a password later — and texting it leaves a copy sitting in chat history! Keeping passwords private from the start is always the safest move."))
        ]
    ];

    // =========================================================================
    //  POST-TEST POOL: 4 topics x 5 variants = 20 scenarios
    //  Difficulty counts: 6 easy, 8 medium, 6 hard
    // =========================================================================
    public static readonly IReadOnlyList<IReadOnlyList<TestScenarioDto>> PostTestByTopic = [
        // Topic 0: SPOTTING FAKE MESSAGES (v1:easy, v2:medium, v3:hard, v4:medium, v5:easy)
        [
            new(
                "post-1-v1",
                "// POST-CHECK",
                "\"A message says your game account will be locked unless you verify your password using a link. You have learned how to spot a phishing trap. What is the safest next step?\"",
                [
                    new("a", "A.", "Open the game website myself and check my account there."),
                    new("b", "B.", "Reply to the sender with my password to keep my account."),
                    new("c", "C.", "Click the link because the message looks official.")
                ],
                "a",
                "SCENARIO // POST-TEST",
                "easy"),
            new(
                "post-1-v2",
                "// POST-CHECK",
                "\"Someone claiming to be a game moderator DMs you asking for the 6-digit verification code sent to your phone to 'unlock a bonus trophy'. What should you do now?\"",
                [
                    new("a", "A.", "Share the code only if they have an official-looking profile picture."),
                    new("b", "B.", "Refuse to share the code, block the sender, and report them."),
                    new("c", "C.", "Give them the first 3 digits to test whether they're real.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "medium"),
            new(
                "post-1-v3",
                "// POST-CHECK",
                "\"An urgent email using your game's colors says 'Unusual login detected! Click here within 5 minutes to cancel!' from 'alerts@game-safe-check.org'. What is the smartest move?\"",
                [
                    new("a", "A.", "Click quickly so a hacker can't change your password."),
                    new("b", "B.", "Reply to the email asking which country the login came from."),
                    new("c", "C.", "Ignore the link, report the fake email, and check settings inside the real app.")
                ],
                "c",
                "SCENARIO // POST-TEST",
                "hard"),
            new(
                "post-1-v4",
                "// FRIEND CHECK",
                "\"Your best friend's social account suddenly messages you in stiff English: 'Kindly click this link and sign in to vote for me in 2 minutes!' What is the smartest action?\"",
                [
                    new("a", "A.", "Sign in fast to help your friend win before the timer ends."),
                    new("b", "B.", "Don't click — check with your friend in person or call them in case they were hacked."),
                    new("c", "C.", "Click the link just to see if your friend's name is on the page.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "medium"),
            new(
                "post-1-v5",
                "// SPOT THE CLUE",
                "\"You get a pop-up saying 'IT_Desk_2026: Your school tablet will wipe all homework unless you send your password now.' Why is this definitely a phishing message?\"",
                [
                    new("a", "A.", "Real IT staff never demand your password in a message or threaten an instant wipe."),
                    new("b", "B.", "Because school IT teams only send messages on weekends."),
                    new("c", "C.", "Because school tablets cannot store homework files.")
                ],
                "a",
                "SCENARIO // POST-TEST",
                "easy")
        ],

        // Topic 1: SCAMS & RISKY LINKS (v1:easy, v2:medium, v3:hard, v4:hard, v5:medium)
        [
            new(
                "post-2-v1",
                "// POST-CHECK",
                "\"After completing the Cyber Quest, you notice a website URL starts with 'http://' instead of 'https://' before you enter your login. What do you do now?\"",
                [
                    new("a", "A.", "Log in anyway — the site looks exactly like the real one."),
                    new("b", "B.", "Close the tab and navigate to the real site directly."),
                    new("c", "C.", "Tell a friend and let them decide if it's safe.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "easy"),
            new(
                "post-2-v2",
                "// POST-CHECK",
                "\"A player promises a glitch for 5,000 free coins if you sign into a giveaway site they sent in chat. Applying what Cyber-Byte taught you, what do you do?\"",
                [
                    new("a", "A.", "Close the chat, never click the link, and report the scammer."),
                    new("b", "B.", "Ask them to send a screenshot proving it works first."),
                    new("c", "C.", "Click the link to check how many coins are left.")
                ],
                "a",
                "SCENARIO // POST-TEST",
                "medium"),
            new(
                "post-2-v3",
                "// POST-CHECK",
                "\"Before signing into a tournament page shared in chat, you spot the URL says 'play-t0urnament-login.com' with a zero instead of an 'o'. What is your move?\"",
                [
                    new("a", "A.", "Type your login anyway because the page uses 'https://'."),
                    new("b", "B.", "Sign in and change your password later if something feels wrong."),
                    new("c", "C.", "Close the lookalike site immediately and go to the official game site yourself.")
                ],
                "c",
                "SCENARIO // POST-TEST",
                "hard"),
            new(
                "post-2-v4",
                "// LINK CHECK",
                "\"A giveaway link shows 'https://mygame.com.free-rewards.org' with a padlock icon in the browser bar. Why is it STILL unsafe to log in there?\"",
                [
                    new("a", "A.", "The real site owner is 'free-rewards.org', and scammers can use 'https://' padlocks too."),
                    new("b", "B.", "Because '.org' websites never work on tablets or phones."),
                    new("c", "C.", "It is actually safe as long as you see the padlock icon.")
                ],
                "a",
                "SCENARIO // POST-TEST",
                "hard"),
            new(
                "post-2-v5",
                "// POST-CHECK",
                "\"Someone shares a QR code in a public comment saying it downloads a 'secret free version' of a paid app outside the official store. What should you do?\"",
                [
                    new("a", "A.", "Scan it on a parent's phone first so your own device stays safe."),
                    new("b", "B.", "Don't scan or download it — unofficial free-app links often hide malware."),
                    new("c", "C.", "Download it and delete it right after you try it.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "medium")
        ],

        // Topic 2: KEEPING INFO PRIVATE (v1:easy, v2:medium, v3:hard, v4:medium, v5:easy)
        [
            new(
                "post-3-v1",
                "// POST-CHECK",
                "\"Someone in an online game offers to trade rare items if you share your email and date of birth. You recall what Cyber-Byte taught you. What is the right action?\"",
                [
                    new("a", "A.", "The trade sounds fair — share my email only, not DOB."),
                    new("b", "B.", "Refuse the trade and report the user for suspicious behavior."),
                    new("c", "C.", "Accept — rare items are worth it.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "easy"),
            new(
                "post-3-v2",
                "// POST-CHECK",
                "\"A new esports team invites you to join, but their sign-up form asks for your real full name, home city, and a selfie. Based on your training, what should you do?\"",
                [
                    new("a", "A.", "Decline and report — real online teams never need personal details or photos."),
                    new("b", "B.", "Send your city and selfie, just leave out your last name."),
                    new("c", "C.", "Fill it out so you don't miss the chance to join.")
                ],
                "a",
                "SCENARIO // POST-TEST",
                "medium"),
            new(
                "post-3-v3",
                "// POST-CHECK",
                "\"An online teammate asks innocent-sounding questions over chat: your school's mascot, the street near your park, and your birthday month. What should you do?\"",
                [
                    new("a", "A.", "Answer them since none of those is your full home address."),
                    new("b", "B.", "Keep all real-life details private — small clues can be pieced together to find you."),
                    new("c", "C.", "Share just your school mascot because it's fun to talk about sports.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "hard"),
            new(
                "post-3-v4",
                "// PRIVACY CHECK",
                "\"You are posting a picture from your favorite hangout spot to a public profile. What is the safest way to handle location tags?\"",
                [
                    new("a", "A.", "Keep exact GPS location tags OFF so strangers can't track where you spend time."),
                    new("b", "B.", "Turn GPS ON so your post gets recommended to more people nearby."),
                    new("c", "C.", "Tag your exact neighborhood, just skip your house number.")
                ],
                "a",
                "SCENARIO // POST-TEST",
                "medium"),
            new(
                "post-3-v5",
                "// SPOT THE CLUE",
                "\"A stranger messages that you won a prize and says 'Just DM your home address and keep it a secret from your parents so it's a surprise!' What should you do?\"",
                [
                    new("a", "A.", "Send only your street name to check if the prize is real."),
                    new("b", "B.", "Give your school's address instead of your home address."),
                    new("c", "C.", "Never send personal details — report the message and tell a trusted adult right away.")
                ],
                "c",
                "SCENARIO // POST-TEST",
                "easy")
        ],

        // Topic 3: PASSWORD HYGIENE (v1:easy, v2:medium, v3:hard, v4:hard, v5:medium)
        [
            new(
                "post-4-v1",
                "// POST-CHECK",
                "\"You need to create a new password for your personal account. Based on cyber safety and password hygiene, what should you do?\"",
                [
                    new("a", "A.", "Reuse your favorite game password so you never get locked out."),
                    new("b", "B.", "Combine your birthday and your dog's name."),
                    new("c", "C.", "Create a long, memorable passphrase with random words, numbers, and symbols unique to this account.")
                ],
                "c",
                "SCENARIO // POST-TEST",
                "easy"),
            new(
                "post-4-v2",
                "// POST-CHECK",
                "\"You hear that an old quiz website where you reused your gaming password had a data breach. What is the smartest action to protect your gaming account?\"",
                [
                    new("a", "A.", "Change your gaming password right away to a new, unique passphrase."),
                    new("b", "B.", "Keep your gaming password because only the quiz site was breached."),
                    new("c", "C.", "Just add an exclamation mark to the end of your current password.")
                ],
                "a",
                "SCENARIO // POST-TEST",
                "medium"),
            new(
                "post-4-v3",
                "// PICK THE STRONGEST",
                "\"Your friend recommends 'N1nj@G@m3r!' as a strong password, while Cyber-Byte suggests 'River!Panda48#Guitar'. Which should you pick and why?\"",
                [
                    new("a", "A.", "'N1nj@G@m3r!' because letter-to-symbol swaps are impossible to guess."),
                    new("b", "B.", "'River!Panda48#Guitar' because a long, unique 4-word passphrase is far harder for bots to crack."),
                    new("c", "C.", "Either one is equally strong as long as you write it down.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "hard"),
            new(
                "post-4-v4",
                "// WHY IT MATTERS",
                "\"Why should you click 'Never' on 'Save Password' and always tap 'Log Out' on a shared school or library tablet?\"",
                [
                    new("a", "A.", "Because saving passwords makes the tablet battery drain twice as fast."),
                    new("b", "B.", "Because otherwise the next person using the tablet could open your account or see your login."),
                    new("c", "C.", "Because shared tablets delete your account if you stay logged in.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "hard"),
            new(
                "post-4-v5",
                "// SAFETY CHECK",
                "\"You created a strong, unique 4-word passphrase for your main account and don't want to forget it. What is the SAFEST way to keep track of it?\"",
                [
                    new("a", "A.", "Write it on a sticky note taped to your desk or backpack."),
                    new("b", "B.", "Keep it in a trusted password manager or locked privately with a parent's help."),
                    new("c", "C.", "Message it to a friend in chat so you can scroll up and find it later.")
                ],
                "b",
                "SCENARIO // POST-TEST",
                "medium")
        ]
    ];

    /// <summary>
    /// Builds a dynamic, difficulty-balanced 12-question session (4 PreTest, 4 Quest, 4 PostTest).
    /// - Strictly avoids any scenario ID in <paramref name="excludeIds"/> (the immediately previous session).
    /// - Maximizes unseen scenarios across up to 4 earlier sessions (<paramref name="recentIds"/>) while
    ///   preserving enough easy, medium, and hard scenarios for upcoming sessions so all 5 consecutive runs
    ///   have 0 repeats and a balanced difficulty mix.
    /// - Varies the theme/variant index across PreTest, Quest, and PostTest within the same session so
    ///   the three stages feel fresh rather than repetitive.
    /// </summary>
    public static ScenariosDto GetDynamicSession(
        IReadOnlySet<string>? excludeIds = null,
        IReadOnlySet<string>? recentIds = null)
    {
        var exclude = excludeIds ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var recent = recentIds ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var preTest = SelectBalancedStage(PreTestByTopic, s => s.Id, s => s.Difficulty, exclude, recent, null);
        var preVariants = preTest.Select(s => new HashSet<string>(StringComparer.OrdinalIgnoreCase) { GetVariantKey(s.Id) }).ToArray();

        var quest = SelectBalancedStage(QuestByTopic, s => s.Id, s => s.Difficulty, exclude, recent, preVariants);
        var usedVariants = preVariants.Select((set, idx) =>
            new HashSet<string>(set, StringComparer.OrdinalIgnoreCase) { GetVariantKey(quest[idx].Id) }).ToArray();

        var postTest = SelectBalancedStage(PostTestByTopic, s => s.Id, s => s.Difficulty, exclude, recent, usedVariants);

        var sessionId = Guid.NewGuid().ToString("N")[..10];
        return new ScenariosDto(preTest, quest, postTest, Topics, TopicTips, sessionId);
    }

    private static string GetVariantKey(string id)
    {
        var dash = id.LastIndexOf('-');
        return dash >= 0 ? id[(dash + 1)..] : id;
    }

    private static IReadOnlyList<T> SelectBalancedStage<T>(
        IReadOnlyList<IReadOnlyList<T>> byTopic,
        Func<T, string> getId,
        Func<T, string> getDifficulty,
        IReadOnlySet<string> exclude,
        IReadOnlySet<string> recent,
        IReadOnlyList<HashSet<string>>? avoidVariantsByTopic)
    {
        // Step 1: For each topic slot, strictly exclude the immediately previous session's IDs.
        var slotPools = new List<IReadOnlyList<T>>(byTopic.Count);
        var allSeen = new HashSet<string>(exclude, StringComparer.OrdinalIgnoreCase);
        allSeen.UnionWith(recent);

        // Track total unseen easy / medium / hard left in this stage's pool (for 5-session lookahead).
        int totalUnseenEasy = 0, totalUnseenMed = 0, totalUnseenHard = 0, minSlotUnseen = int.MaxValue;
        foreach (var variants in byTopic)
        {
            var fresh = variants.Where(v => !exclude.Contains(getId(v))).ToList();
            slotPools.Add(fresh.Count > 0 ? fresh : variants);

            var slotUnseenCount = 0;
            foreach (var v in variants)
            {
                if (!allSeen.Contains(getId(v)))
                {
                    slotUnseenCount++;
                    switch (getDifficulty(v))
                    {
                        case "easy": totalUnseenEasy++; break;
                        case "medium": totalUnseenMed++; break;
                        case "hard": totalUnseenHard++; break;
                    }
                }
            }
            if (slotUnseenCount < minSlotUnseen) minSlotUnseen = slotUnseenCount;
        }

        // Remaining full unseen sessions AFTER this one (e.g. 4 after session 1, ..., 0 after session 5).
        var remainingAfterThis = Math.Max(0, minSlotUnseen - 1);

        // Step 2: Score all 4-topic combinations (at most 5^4 = 625 — runs in < 0.1 ms).
        var combos = new List<(T[] Picks, int DistinctDiffs, int Unseen, int LookaheadSafe, int CrossStageFresh)>();
        var current = new T[slotPools.Count];

        void Build(int index)
        {
            if (index == slotPools.Count)
            {
                int easy = 0, med = 0, hard = 0;
                int unseen = 0, unseenEasy = 0, unseenMed = 0, unseenHard = 0;
                int crossFresh = 0;

                for (var i = 0; i < current.Length; i++)
                {
                    var id = getId(current[i]);
                    var diff = getDifficulty(current[i]);
                    var isUnseen = !allSeen.Contains(id);

                    switch (diff)
                    {
                        case "easy": easy++; if (isUnseen) unseenEasy++; break;
                        case "medium": med++; if (isUnseen) unseenMed++; break;
                        case "hard": hard++; if (isUnseen) unseenHard++; break;
                    }

                    if (isUnseen) unseen++;

                    if (avoidVariantsByTopic is null || !avoidVariantsByTopic[i].Contains(GetVariantKey(id)))
                        crossFresh++;
                }

                var distinctDiffs = (easy > 0 ? 1 : 0) + (med > 0 ? 1 : 0) + (hard > 0 ? 1 : 0);

                // Ensure we don't exhaust all easy/medium/hard unseen items before the 5th session.
                var lookaheadSafe =
                    (totalUnseenEasy - unseenEasy) >= remainingAfterThis &&
                    (totalUnseenMed - unseenMed) >= remainingAfterThis &&
                    (totalUnseenHard - unseenHard) >= remainingAfterThis
                        ? 1 : 0;

                combos.Add(([.. current], distinctDiffs, unseen, lookaheadSafe, crossFresh));
                return;
            }

            foreach (var candidate in slotPools[index])
            {
                current[index] = candidate;
                Build(index + 1);
            }
        }

        Build(0);

        // Priority:
        // 1. All 3 difficulties present (easy, medium, hard)
        // 2. Maximum unseen questions across the 5-batch rotation
        // 3. Lookahead-safe difficulty budget for remaining sessions
        // 4. Fresh theme/variant relative to earlier stages in the same session
        var maxDiffs = combos.Max(c => c.DistinctDiffs);
        var step1 = combos.Where(c => c.DistinctDiffs == maxDiffs).ToList();

        var maxUnseen = step1.Max(c => c.Unseen);
        var step2 = step1.Where(c => c.Unseen == maxUnseen).ToList();

        var maxLookahead = step2.Max(c => c.LookaheadSafe);
        var step3 = step2.Where(c => c.LookaheadSafe == maxLookahead).ToList();

        var maxCross = step3.Max(c => c.CrossStageFresh);
        var best = step3.Where(c => c.CrossStageFresh == maxCross).ToList();

        return best[Random.Shared.Next(best.Count)].Picks;
    }
}
