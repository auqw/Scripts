/*
name: Frostvale All Stories
description: This will finish the entire frostvale storylines.
tags: frostvale-story, seasonal, frostvale
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/Glacera.cs
using Skua.Core.Interfaces;

public class CoreFrostvale
{
    public CoreBots Core => CoreBots.Instance;
    public IScriptInterface Bot => IScriptInterface.Instance;
    private static CoreStory Story
    {
        get => _Story ??= new CoreStory();
        set => _Story = value;
    }
    private static CoreStory _Story;
    private static GlaceraStory GlaceraStory
    {
        get => _GlaceraStory ??= new GlaceraStory();
        set => _GlaceraStory = value;
    }
    private static GlaceraStory _GlaceraStory;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.RunCore();
    }

    public void DoAll(bool SwordofHope = false, bool IcyHolly = false)
    {
        if (!Core.isSeasonalMapActive("frostvale"))
        {
            Core.Logger(
                $"it is Currently {DateTime.Now:MMMM}, The Maps Will Be out In December, as per the Design Notes."
            );
            return;
        }

        IceCave();
        SnowGlobe();
        Alpine();
        SnowyVale();
        IceRise();
        ColdWindValley();
        Battlefield();
        //Frsotval Barb ends here
        Darkwinter();
        Frozensoul();
        Howardshill();
        Icerisepast();
        Winterhorror();
        //Gifthulu();
        Cryostorm();
        Icewindpass();
        Icepike();
        FrostvalPastPresentandFuture();
        Snowview();
        SnowviewRace();
        DeerHunt();
        BowJangles();
        GlaceTomb();
        Fimbultomb();
        MountOtzi();
        Otziwar();
        HolidayHotel();
        HolidayHorror();
        FrostvalGala();
        UnsungNecropolis();
		DragonFrostval();
		CapellaPeak();
		
    }

    public void IceCave()
    {
        if (Core.isCompletedBefore(906) || !Core.isSeasonalMapActive("icecave"))
            return;

        Story.PreLoad(this);

        // Rescue Blizzy
        Story.KillQuest(155, "icecave", "Frosty");

        // Scary Snow Men
        Story.KillQuest(156, "icecave", "Snow Golem");

        // Moglin Popsicles
        Story.KillQuest(157, "icecave", "Frozen Moglin");

        // Crystal Spider
        Story.KillQuest(158, "icecave", "Ice Spider");

        // Fluffy Bears
        Story.KillQuest(159, "icecave", "Polar Bear");

        // Blue Eyed Beast
        Story.KillQuest(160, "icecave", "Frost Dragon");

        // Trouble Makers
        Story.KillQuest(161, "factory", "Sneevil Toy Maker");

        // Bad Ice Cream
        Story.KillQuest(162, "factory", "Snow Golem");

        // Greedy Sneevil
        Story.KillQuest(163, "factory", "Ebilsneezer");

        // Shadow Figure
        Story.KillQuest(164, "frost", "FrostScythe");

        // 'Twas the night before Frostval
        Story.KillQuest(456, "icecave", "Frosty");

        // Find Page 2
        Story.MapItemQuest(457, "yulgar", 85);
        Story.KillQuest(457, "icecave", "Frozen Moglin");

        // Find Page 3
        Story.MapItemQuest(458, "battleontown", 86);
        Story.KillQuest(458, "icecave", "Frozen Moglin");

        // Find Page 4
        Story.KillQuest(459, "factory", "Sneevil Toy Maker");

        // Find Page 5
        Story.KillQuest(460, "northlandlight", "Santy Claws");

        // Find Page 6
        Story.MapItemQuest(461, "battleontown", 87);
        Story.KillQuest(461, "icecave", "Frozen Moglin");

        // Spirit Abducted
        Story.ChainQuest(905);
    }

    public void SnowGlobe()
    {
        if (Core.isCompletedBefore(1508) || !Core.isSeasonalMapActive("snowglobe"))
            return;
        if (!Core.isCompletedBefore(905))
            IceCave();

        Story.PreLoad(this);

        // Shaking the Globes
        Story.MapItemQuest(906, "snowglobe", 243, 10);
        Story.KillQuest(906, "snowglobe", "Snow Golem");

        //A Demonstration
        Story.KillQuest(907, "snowglobe", "Snow Golem");

        // Hearts of Ice
        Story.KillQuest(908, "snowglobe", "snowman Soldier");

        // Defeat Garaja
        Story.KillQuest(909, "snowglobe", "Garaja");

        // Springing Traps
        Story.MapItemQuest(910, "goldenruins", 244, 10);
        Story.KillQuest(910, "goldenruins", "Golden Warrior");

        // Frost Lions
        Story.KillQuest(911, "goldenruins", "Frost Lion");

        // Onslaught Keyrings
        Story.KillQuest(912, "goldenruins", "Golden Warrior");

        // Defeat Lionfang
        Story.KillQuest(913, "goldenruins", "Maximillian Lionfang");
    }

    public void Alpine()
    {
        if (Core.isCompletedBefore(1521) || !Core.isSeasonalMapActive("alpine"))
            return;

        if (!Core.isCompletedBefore(913))
            SnowGlobe();

        Story.PreLoad(this);

        // Snow Way to Know Where to Go
        Story.MapItemQuest(1508, "alpine", 758);

        // Arming the Undead Army
        Story.KillQuest(1509, "alpine", "Glacier Mole");

        // Cold As A Corpse
        Story.MapItemQuest(1510, "alpine", 759, 10);

        // Pretty Pretty Undead Princess Decor
        Story.MapItemQuest(1511, "alpine", 760, 13);

        // Deadfying Frost Lions
        Story.KillQuest(1512, "alpine", "Frost Lion");

        // Defiant Undead Deserters
        Story.KillQuest(1516, "alpine", "Frozen Deserter");

        // Forest Guadian Gauntlet
        Story.KillQuest(1513, "alpine", "Wendigo");

        // Snow Turning Back!
        if (!Story.QuestProgression(1519))
        {
            Core.EnsureAccept(1519);
            Core.GetMapItem(761, 10, "icevolcano");
            Core.HuntMonster("icevolcano", "Snow Golem", "Snow Golem Melted", 10);
            Core.HuntMonster("icevolcano", "Dead-ly Ice Elemental", "Ice Elemental Melted", 10);
            Core.EnsureComplete(1519);
        }

        // Venom in Your Veins
        Story.KillQuest(1520, "icevolcano", "Ice Symbiote");

        // Song of the Frozen Heart
        Story.KillQuest(1521, "icevolcano", "Dead Morice");
    }

    public void SnowyVale(bool SwordofHope = false)
    {
        if (Core.isCompletedBefore(2576) || !Core.isSeasonalMapActive("snowyvale"))
            return;
        if (!Core.isCompletedBefore(1521))
            Alpine();

        Story.PreLoad(this);

        Core.AddDrop("Ray of Hope", "Sands of Time");

        // Locate Kezeroth
        Story.MapItemQuest(2522, "snowyvale", 1584);

        // Chronoton Detection
        Story.KillQuest(2523, "snowyvale", "Polar Golem");

        // Core Knowledge
        Story.MapItemQuest(2524, "snowyvale", 1585, 6);

        // Temporal Revelation
        Story.MapItemQuest(2525, "snowyvale", 1586);

        // Before the Darkest Hour - Will continue after the QuestComplete tries end (idk how many it is but y[e])
        // if (!Story.QuestProgression(2526))
        // {
        //     Core.EnsureAccept(2526);
        //     Core.Join("frostdeep");
        //     Bot.Wait.ForMapLoad("frostdeep");
        //     Core.GetMapItem(1587, 1, "frostdeep");
        //     Core.EnsureComplete(2526);
        // }
        Story.MapItemQuest(2526, "frostdeep", 1587, AutoCompleteQuest: false);

        // Heart of Ice
        if (!Story.QuestProgression(2527))
        {
            Core.EnsureAccept(2527);
            Core.HuntMonster("frostdeep", "Polar Elemental", "Glacier Core", 4);
            Core.HuntMonster("frostdeep", "Polar Golem", "Frozen Snowball", 5);
            Core.EnsureComplete(2527);
        }

        // Absolute Zero Success
        if (!Story.QuestProgression(2528))
        {
            Core.EnsureAccept(2528);
            Core.HuntMonster("frostdeep", "Polar Golem", "Diamond Snowflake", 6);
            Core.HuntMonster("frostdeep", "Temple Prowler", "IceHeart Amulet", 3);
            Core.HuntMonster("frostdeep", "Polar Elemental", "Frozen Heart", 3);
            Core.EnsureComplete(2528);
        }

        // Dirty Secret
        if (!Story.QuestProgression(2529))
        {
            Core.EnsureAccept(2529);
            Core.HuntMonster("frostdeep", "Temple Prowler", "Frozen Fang", 10);
            Core.HuntMonster("frostdeep", "Polar Mole", "Dirty Claw", 5);
            Core.EnsureComplete(2529);
        }

        // Frozen Venom
        if (!Story.QuestProgression(2530))
        {
            Core.EnsureAccept(2530);
            Core.HuntMonster("frostdeep", "Polar Spider", "Poison Ice Spine", 7);
            Core.HuntMonster("frostdeep", "Polarwyrm Rider", "Tainted Wyrm Scale", 6);
            Core.EnsureComplete(2530);
        }

        // Rune-ing His Plan
        Story.KillQuest(2531, "frostdeep", "Ancient Golem");

        // Deadly Beauty
        if (!Story.QuestProgression(2532))
        {
            Core.EnsureAccept(2532);
            Core.HuntMonster("frostdeep", "Polar Golem", "Frozen Breath", 6);
            Core.HuntMonster("frostdeep", "Polar Golem", "Crystal Snowflake", 10);
            Core.HuntMonster("frostdeep", "Polar Elemental", "Crystalline Spine", 10);
            Core.EnsureComplete(2532);
        }

        // Cold-Hearted Trophies
        if (!Story.QuestProgression(2533))
        {
            Core.EnsureAccept(2533);
            Core.HuntMonster("frostdeep", "Polar Mole", "Frosty Snout", 8);
            Core.HuntMonster("frostdeep", "Temple Prowler", "Frozen Fang", 4);
            Core.HuntMonster("frostdeep", "Temple Prowler", "Frosted Tail", 4);
            Core.EnsureComplete(2533);
        }

        // Warmth in the Cold
        if (!Story.QuestProgression(2534))
        {
            Core.EnsureAccept(2534);
            Core.HuntMonster("frostdeep", "Temple Spider", "Spider Meat", 7);
            Core.HuntMonster("frostdeep", "Temple Maggot", "Maggot Spit", 3);
            Core.EnsureComplete(2534);
        }

        // Icy Prizes
        if (!Story.QuestProgression(2535))
        {
            Core.EnsureAccept(2535);
            Core.HuntMonster("frostdeep", "Temple Prowler", "Icy Whip", 5);
            Core.HuntMonster("frostdeep", "Temple Maggot", "Poisoned Fang", 5);
            Core.EnsureComplete(2535);
        }

        // Fading Magic - may bug out as its 2 items from 1 mob if the delay doesnt work idfk, doesnt work as a string[] as it gets the sand drop
        if (!Story.QuestProgression(2536))
        {
            Core.EnsureAccept(2536);
            Core.HuntMonster("frostdeep", "Ancient Golem", "Sands of Time", 6);
            Core.HuntMonster("frostdeep", "Ancient Golem", "Obsidian Key", 2);
            Core.EnsureComplete(2536);
        }

        // FrostDeep Dwellers
        if (!Story.QuestProgression(2537))
        {
            Core.EnsureAccept(2537);
            Core.HuntMonster("frostdeep", "Polarwyrm Rider", "Vestigial Wyrm Toe", 10);
            Core.HuntMonster("frostdeep", "Polar Mole", "Frigid Fur Pelt", 10);
            Core.HuntMonster("frostdeep", "Polar Mole", "Frost Lion Tail", 6);
            Core.EnsureComplete(2537);
        }

        // A Breather
        if (!Story.QuestProgression(2538))
        {
            Core.EnsureAccept(2538);
            Core.HuntMonster("frostdeep", "Polar Mole", "Frozen Tear", 7);
            Core.HuntMonster("frostdeep", "Temple Spider", "Lion Haunch", 5);
            Core.HuntMonster("frostdeep", "Polar Spider", "Frozen Venom", 5);
            Core.EnsureComplete(2538);
        }

        // Raiders From FrostDeep
        if (!Story.QuestProgression(2539))
        {
            Core.EnsureAccept(2539);
            Core.HuntMonster("frostdeep", "Polar Draconian", "Deadly Defroster", 3);
            Core.HuntMonster("frostdeep", "Temple Maggot", "Larvae Silk", 3);
            Core.EnsureComplete(2539);
        }

        // 8 Legged Frost Freaks
        if (!Story.QuestProgression(2540))
        {
            Core.EnsureAccept(2540);
            Core.HuntMonster("frostdeep", "Temple Spider", "Bucket of Snow Golem", 4);
            Core.HuntMonster("frostdeep", "Polar Spider", "Polar Spider Egg", 6);
            Core.EnsureComplete(2540);
        }

        // Freezing the Stone
        if (!Story.QuestProgression(2541))
        {
            Core.EnsureAccept(2541);
            Core.HuntMonster("frostdeep", "Ancient Golem", "Ancient Rune", 2);
            Core.HuntMonster("frostdeep", "Ancient Golem", "Ruby Eye", 3);
            Core.EnsureComplete(2541);
        }

        // Can You Feel the Chill Tonight?
        if (!Story.QuestProgression(2542))
        {
            Core.EnsureAccept(2542);
            Core.HuntMonster("frostdeep", "Temple Prowler", "Prowler Claw", 7);
            Core.HuntMonster("frostdeep", "Polar Elemental", "Frost Breath", 4);
            Core.HuntMonster("frostdeep", "Polar Elemental", "Frigid Femur", 7);
            Core.EnsureComplete(2542);
        }

        // Shrouded in Ice
        if (!Story.QuestProgression(2543))
        {
            Core.EnsureAccept(2543);
            Core.HuntMonster("frostdeep", "Ancient Maggot", "Decayed Silk Shroud", 10);
            Core.HuntMonster("frostdeep", "Ancient Maggot", "Rotten Larva Shell", 9);
            Core.EnsureComplete(2543);
        }

        // Hard Fight for a Cold Truth
        if (!Story.QuestProgression(2544))
        {
            Core.EnsureAccept(2544);
            Core.HuntMonster("frostdeep", "Ancient Prowler", "Scrap of Prowler Fur", 9);
            Core.HuntMonster("frostdeep", "Ancient Prowler", "Prowler Tongue", 5);
            Core.EnsureComplete(2544);
        }

        // Sand and Shardin' Bones
        if (!Story.QuestProgression(2545))
        {
            Core.EnsureAccept(2545);
            Core.HuntMonster("frostdeep", "Ancient Mole", "Bone Shard", 7);
            Core.HuntMonster("frostdeep", "Ancient Mole", "Hourglass Sand", 6);
            Core.EnsureComplete(2545);
        }

        // Older and Colder
        if (!Story.QuestProgression(2546))
        {
            Core.EnsureAccept(2546);
            Core.HuntMonster("frostdeep", "Ancient Prowler", "Wyrm Dirt", 4);
            Core.HuntMonster("frostdeep", "Ancient Maggot", "Temple Dust Mite", 4);
            Core.HuntMonster("frostdeep", "Ancient Mole", "Dried Blood", 5);
            Core.EnsureComplete(2546);
        }

        // The Sword Of Hope
        if (!Story.QuestProgression(2547))
        {
            Core.EnsureAccept(2547);
            Core.HuntMonster("frostdeep", "Ancient Terror", "Heart of Darkness", 10);
            Core.HuntMonster("frostdeep", "Ancient Terror", "Heart of Gold", 12);
            Core.EnsureComplete(2547);
        }
    }

    public void IceRise()
    {
        if (Core.isCompletedBefore(2582) || !Core.isSeasonalMapActive("icerise"))
            return;
        if (!Core.isCompletedBefore(2547))
            SnowyVale();

        Story.PreLoad(this);

        // A Little Warmth and Light
        Story.MapItemQuest(2576, "icerise", 1592, 5);

        // Behind Locked Doors
        Story.MapItemQuest(2577, "icerise", 1593);

        // The Lost Key
        Story.KillQuest(2578, "icerise", "Polar Golem");

        // Uncovering Pages Of The Past
        if (!Story.QuestProgression(2579))
        {
            Core.EnsureAccept(2579);
            Core.HuntMonster("icerise", "Polar Golem", "Page 3", 1);
            Core.HuntMonster("icerise", "Arctic DireWolf", "Page 4", 1);
            Core.HuntMonster("icerise", "Polar Elemental", "Page 2", 1);
            Core.EnsureComplete(2579);
        }

        // We Know Where To Look
        if (!Story.QuestProgression(2580))
        {
            Core.EnsureAccept(2580);
            Core.HuntMonster("icerise", "Arctic DireWolf", "Page 6", 1);
            Core.HuntMonster("icerise", "Polar Elemental", "Page 1", 1);
            Core.HuntMonster("icerise", "Polar Golem", "Page 7", 1);
            Core.EnsureComplete(2580);
        }

        // A Terrible Hiding Place
        Story.KillQuest(2581, "icerise", "Arctic DireWolf");

        // Face Kezeroth!
        Story.KillQuest(2582, "icerise", "Kezeroth");
    }

    public void ColdWindValley()
    {
        if (Core.isCompletedBefore(6132) || !Core.isSeasonalMapActive("coldwindvalley"))
            return;
        if (!Core.isCompletedBefore(2582))
            IceRise();

        Story.PreLoad(this);

        // Help Blizzy
        Story.MapItemQuest(6122, "coldwindvalley", 5547);
        Story.MapItemQuest(6122, "coldwindvalley", 5548);
        Story.MapItemQuest(6122, "coldwindvalley", 5549);
        Story.MapItemQuest(6122, "coldwindvalley", 5550);

        // Gather Ammunition
        Story.KillQuest(6123, "coldwindvalley", "Hail Elemental");

        // Arm the Mob
        if (!Story.QuestProgression(6124))
        {
            Core.EnsureAccept(6124);
            Core.GetMapItem(5551, 5, "coldwindvalley");
            Core.HuntMonster("farm", "Scarecrow", "Pitchforks", 5);
            Core.EnsureComplete(6124);
        }

        // Gather Bait
        Story.KillQuest(6125, "coldwindvalley", "Arctic Wolf");

        // Bait the Trap
        Story.MapItemQuest(6126, "coldwindvalley", 5552);
        Story.KillQuest(6126, "coldwindvalley", "Ice Master Yeti");

        // Gather Snowman Pieces
        Story.MapItemQuest(6127, "coldwindvalley", 5553, 2);
        Story.KillQuest(6127, "coldwindvalley", "Snow Golem");

        // Gather Snowman Decorations
        Story.MapItemQuest(6128, "coldwindvalley", 5554);
        Story.KillQuest(6128, "coldwindvalley", "Coal Imp");

        // Grab some Garb
        Story.KillQuest(6129, "coldwindvalley", "Frost Goblin");

        // Bait and Gifts
        Story.MapItemQuest(6130, "coldwindvalley", 5555);

        // Check out the Cave
        Story.MapItemQuest(6131, "coldwindvalley", 5556);
        Story.KillQuest(6131, "coldwindvalley", "Arctusk");

        // Holly and Ice
        if (!Story.QuestProgression(6132))
        {
            Core.EnsureAccept(6132);
            Core.GetMapItem(5557, 8, "coldwindvalley");
            Core.HuntMonster("coldwindvalley", "Snow Golem", "Elemental Ice", 5);
            Core.EnsureComplete(6132);
        }
    }

    public void Battlefield(bool ReturnEarly = false)
    {
        if (Core.isCompletedBefore(2575) || !Core.isSeasonalMapActive("battlefield"))
            return;
        if (!Core.isCompletedBefore(6132))
            ColdWindValley();

        Story.PreLoad(this);

        // Mana for the Magi 2570
        Story.KillQuest(2570, "newbie", "Slime", GetReward: false);
        if (ReturnEarly)
            return;

        // Gathering Spell Components 2571
        Story.KillQuest(2571, "hydra", "Fire Imp", GetReward: false);

        // Looking for Loggers 2572
        Story.KillQuest(2572, "farm", "Treeant", GetReward: false);

        // Ballista Cables 2573
        Story.KillQuest(2573, "orctown", "Horc Warrior", GetReward: false);

        // Arrowheads for Archers 2574
        Story.KillQuest(2574, "yokairiver", "Kappa Ninja", GetReward: false);

        // Fetching Fletching Feathers 2575
        Story.KillQuest(2575, "creatures", "Red Bird", GetReward: false);
    }

    public void Darkwinter()
    {
        if (Core.isCompletedBefore(3260) || !Core.isSeasonalMapActive("darkwinter"))
            return;
        if (!Core.isCompletedBefore(2575))
            Battlefield();

        //Good way | Yorumi & Einyuki Questline
        Core.ChangeAlignment(Alignment.Good);

        Story.PreLoad(this);

        // Feed the Greed 3217
        if (!Story.QuestProgression(3217))
        {
            Core.EnsureAccept(3217);
            Core.HuntMonster("darkwinter", "Blighted Moglin", "Frostval Gift", 5);
            Core.HuntMonster("darkwinter", "Blighted Moglin", "Frostval Dessert", 5);
            Core.HuntMonster("darkwinter", "White Stalker", "Frostval Decoration", 5);
            Core.EnsureComplete(3217);
        }
        // Sleet Samples 3218
        Story.KillQuest(3218, "darkwinter", "White Stalker");

        // Blighted Deer 3219
        Story.KillQuest(3219, "darkwinter", "Blighted Deer");

        // Frosty Hearts 3220
        Story.KillQuest(3220, "darkwinter", "Ice Golem");

        // On the Offensive 3221
        Story.KillQuest(3221, "darkwinter", "Legion Minion");

        // Inoculation 3222
        Story.MapItemQuest(3222, "darkwinter", new[] { 2280, 2281 }, 6);

        // A Different Way 3223
        Story.KillQuest(3223, "darkwinter", "Blighted Deer");

        // Breaking In 3257
        Story.MapItemQuest(3257, "darkwinter", 2315);

        // Break the Barrier 3258
        Story.KillQuest(3258, "darkwinter", "Ice Golem");

        // The Final Ward 3259
        Story.KillQuest(3259, "darkwinter", "Frost Golem");

        // Defeat Frostfang (Good) 3260 /Evil is the same
        Story.KillQuest(3260, "darkwinter", "Frost Fang");
    }

    public void Frozensoul()
    {
        if (Core.isCompletedBefore(7264) || !Core.isSeasonalMapActive("frozensoul"))
            return;
        if (!Core.isCompletedBefore(3260))
            Darkwinter();

        Story.PreLoad(this);

        // Looks like quest is not unlocked behind anything
        // Ice Cold Killer 7262
        Story.KillQuest(7262, "frozensoul", "Frozen Minion", GetReward: false);

        // Get Jacked 7263
        Story.KillQuest(7263, "frozensoul", "Jack Frost", GetReward: false);

        // Shatter the FrozenSoul Queen 7264
        Story.KillQuest(7264, "frozensoul", "FrozenSoul Queen", GetReward: false);
    }

    public void Howardshill()
    {
        if (Core.isCompletedBefore(7854) || !Core.isSeasonalMapActive("howardshill"))
            return;
        if (!Core.isCompletedBefore(7264))
            Frozensoul();

        Story.PreLoad(this);

        // Blizzy's
        // Find the Source 7843
        Story.MapItemQuest(7843, "howardshill", 7921);
        Story.KillQuest(7843, "howardshill", "Frozen Wisp");

        // Try the Door 7844
        Story.MapItemQuest(7844, "howardshill", 7922);

        // Find the Key 7845
        Story.KillQuest(7845, "howardshill", "Frozen Treeant");

        //Howard's
        // Till the Ground 7846
        Story.KillQuest(7846, "howardshill", "FrostBite");

        // Beautiful Blossoms 7847
        Story.KillQuest(7847, "howardshill", "Chillybones");

        // Moldy Trees 7848
        Story.KillQuest(7848, "howardshill", "Frozen Treeant");

        // Ichor for Elixir 7849
        Story.KillQuest(7849, "howardshill", "Chillybones");

        // Frozen Tears 7850
        Story.KillQuest(7850, "howardshill", "Chillybones");

        // Keep them Away 7851
        Story.KillQuest(7851, "howardshill", "FrostBite");

        // Light up the Darkness 7852
        Story.KillQuest(7852, "howardshill", "Frozen Wisp");

        // Return to Blizzy 7853
        Story.MapItemQuest(7853, "howardshill", 7924);
        Story.KillQuest(7853, "howardshill", "Chillybones");

        // Howard's Grief 7854
        Story.KillQuest(7854, "howardshill", "Howard's Grief");
    }

    public void Icerisepast()
    {
        if (
            !Core.IsMember
            || Core.isCompletedBefore(3904)
            || !Core.isSeasonalMapActive("Icerisepast")
        )
            return;
        if (!Core.isCompletedBefore(7854))
            Howardshill();

        Story.PreLoad(this);

        // Through the pass 3899
        Story.KillQuest(3899, "icerisepast", "Ice Wolf");

        // Higher Passes 3900
        Story.KillQuest(3900, "icerisepast", new[] { "Ice Bear", "Ice Bear", "Ice Bear" });

        // Bears? 3901
        Story.MapItemQuest(3901, "icerisepast", 2987);

        // In the Den 3902
        Story.KillQuest(3902, "icerisepast", "Guard Drumlin");

        // The Camp 3903
        if (!Story.QuestProgression(3903))
        {
            Core.EnsureAccept(3903);
            Core.KillMonster("icerisepast", "r7", "Left", "Drumlin", "Inhabitant found", 7);
            Core.EnsureComplete(3903);
        }

        // Fire from the Hole 3904
        if (!Story.QuestProgression(3904))
        {
            Core.EnsureAccept(3904);
            Core.HuntMonster("icerisepast", "Ice Drumlinster", "Ice Drumlinster Defeated");
            Core.EnsureComplete(3904);
        }
    }

    public void Winterhorror()
    {
        if (Core.isCompletedBefore(7859) || !Core.isSeasonalMapActive("winterhorror"))
            return;
        if (!Core.isCompletedBefore(3904))
            Icerisepast();

        Story.PreLoad(this);

        // Monster Gems  7856 && Mega Monster Gems 7857
        if (!Bot.Quests.IsUnlocked(7858))
        {
            Core.EnsureAcceptmultiple(new[] { 7856, 7857 });
            Core.KillMonster("winterhorror", "Enter", "Spawn", "*", "Monster Gem", 5);
            Core.EnsureComplete(7856);
            Core.KillMonster("winterhorror", "Enter", "Spawn", "*", "Mega Monster Gem", 3);
            Core.EnsureComplete(7857);
        }

        // Oh Heck! 7858
        Story.KillQuest(7858, "winterhorror", "Arthur and Elise");

        // He's Ragin' 7859
        Story.KillQuest(7859, "winterhorror", "Howard's Rage");
    }

    public void Gifthulu()
    {
        if (!Core.isSeasonalMapActive("gifthulu"))
            return;
        //Not avaiable
        //There is no quests over here
    }

    public void Cryostorm()
    {
        if (!Bot.Quests.IsUnlocked(4705))
        {
            Core.Logger("Quests are locked. Running Glacera Script.");
            GlaceraStory.DoAll();
        }

        if (Core.isCompletedBefore(4716) || !Core.isSeasonalMapActive("cryostorm"))
            return;

        Story.PreLoad(this);

        // Plans for Frostval
        if (!Story.QuestProgression(4705))
        {
            Core.EnsureAccept(4705);
            Core.GetMapItem(4069, 1, "cryostorm");
            Core.GetMapItem(4070, 1, "cryostorm");
            Core.HuntMonster("cryostorm", "Glacial Elemental", "Snowglobe Shard", 10);
            Core.EnsureComplete(4705);
        }

        // Find the Missing Presents
        Story.MapItemQuest(4706, "cryostorm", 4067, 8);

        // More Gifts
        if (!Story.QuestProgression(4707))
        {
            Core.EnsureAccept(4707);
            Core.HuntMonster("cryostorm", "Glacial Wolf", "Cloth Found", 7);
            Core.HuntMonster("cryostorm", "Cryo Mammoth", "Fur Found", 3);
            Core.HuntMonster("cryostorm", "Glacial Elemental", "Glacial Frostvale Bells", 5);
            Core.EnsureComplete(4707);
        }

        // Warmth for the Small
        Story.KillQuest(4708, "cryostorm", "Glacial Wolf");

        // Cut Down the Tree
        if (!Story.QuestProgression(4709))
        {
            Core.EnsureAccept(4709);
            Core.GetMapItem(4068, 1, "cryostorm");
            Core.HuntMonster("cryostorm", "Glacial Wolf", "Glacial Wolf Defeated", 6);
            Core.EnsureComplete(4709);
        }

        // Decorate the Tree
        if (!Story.QuestProgression(4710))
        {
            Core.EnsureAccept(4710);
            Core.HuntMonster("cryostorm", "Cryo Mammoth", "Gilded Moglin Ornament", 2);
            Core.HuntMonster("cryostorm", "Glacial Elemental", "Frosty Wreath", 3);
            Core.HuntMonster("cryostorm", "Glacial Wolf", "Frostval Cane", 5);
            Core.HuntMonster("cryostorm", "Cryo Mammoth", "Frostval Bells", 7);
            Core.HuntMonster("cryostorm", "Glacial Elemental", "Frostval Lights", 10);
            Core.EnsureComplete(4710);
        }

        // Find the Ice StarStone
        Story.KillQuest(4711, "cryostorm", "Behemoth");

        // War Medal Quest
        if (!Core.isCompletedBefore(4716))
        {
            Core.EnsureAccept(4712);
            Core.HuntMonster("cryowar", "Frost Reaper", "Cryo War Medal", 10);
            Core.EnsureComplete(4712);
        }

        // Defeat Ultra Karok
        Story.KillQuest(4716, "cryowar", "Super-Charged Karok");
    }

    public void Icewindpass()
    {
        if (Core.isCompletedBefore(5596) || !Core.isSeasonalMapActive("icewindpass"))
            return;
        if (!Core.isCompletedBefore(4716))
            Cryostorm();

        Story.PreLoad(this);

        // Where is Karok?
        Story.MapItemQuest(5587, "icewindpass", 5074, 5);

        // Cloaking Spell
        Story.KillQuest(5588, "icewindpass", "Glacial Elemental");

        // Splattered Mana
        if (!Story.QuestProgression(5589))
        {
            Core.EnsureAccept(5589);
            Core.GetMapItem(5075, 5, "icewindpass");
            Core.HuntMonster("icewindpass", "Glacial Elemental", "Iced Mana", 9);
            Core.EnsureComplete(5589);
        }

        // Dispell the Spell
        Story.KillQuest(5590, "icewindpass", "Living Snow");

        // Catch Up to Karok
        Story.KillQuest(5591, "icewindpass", "Frost Invader");

        // Blast the Frostspawn Symbiote
        Story.KillQuest(5592, "icewindpass", "Frostspawn Symbiote");

        // Keep Going!
        Story.KillQuest(5593, "icewindpass", "Frost Invader");

        // Take it Down!
        Story.KillQuest(5594, "icewindpass", "Frostspawn Horror");

        // Keep the Frostspawn Away!
        if (!Story.QuestProgression(5595))
        {
            Core.EnsureAccept(5595);
            Core.HuntMonster("icewindpass", "Frost Invader", "Frost Invader Slain", 5);
            Core.HuntMonster("icewindpass", "Frostspawn Troll", "Frostspawn Troll Slain", 5);
            Core.EnsureComplete(5595);
        }

        // Take a Break from Fighting
        if (!Story.QuestProgression(5596))
        {
            Core.EnsureAccept(5596);
            Core.HuntMonster("icewindpass", "Polar Golem", "Living Snow", 3);
            Core.HuntMonster("icewindpass", "Glacial Elemental", "Elemental Icicles", 3);
            Core.EnsureComplete(5596);
        }
    }

    public void Icepike()
    {
        if (Core.isCompletedBefore(5617) || !Core.isSeasonalMapActive("icepike"))
            return;
        if (!Core.isCompletedBefore(5596))
            Icewindpass();

        Story.PreLoad(this);

        // Fight For Kezeroth!
        if (!Bot.Quests.IsUnlocked(5606))
        {
            Core.EnsureAccept(5597);
            Core.HuntMonster("icewindwar", "Kezeroth's Blade", "Frostspawn Medal", 10);
            Core.EnsureComplete(5597);
        }

        // WHAT is THAT?
        Story.KillQuest(5601, "icewindwar", "Soricomorpha");

        // Take a Look Around
        if (!Story.QuestProgression(5606))
        {
            Core.EnsureAccept(5606);
            Core.GetMapItem(5085, 2, "icepike");
            Core.HuntMonster("icepike", "Living Ice", "Ice Monsters Slain", 8);
            Core.EnsureComplete(5606);
        }

        // The Stars Have Foretold
        Story.MapItemQuest(5607, "icepike", new[] { 5086, 5087 });

        // Continue this Path
        if (!Story.QuestProgression(5608))
        {
            Core.EnsureAccept(5608);
            Core.GetMapItem(5088, 5, "icepike");
            Core.HuntMonster("icepike", "Ice Lord", "Frozen Crystals", 5);
            Core.EnsureComplete(5608);
        }

        // Cross the Ice Bridge
        Story.MapItemQuest(5609, "icepike", 5089);

        // Free The Moglins
        Story.KillQuest(5610, "icepike", "Frozen Moglin");

        // Get the Moglinsters
        Story.KillQuest(5612, "icepike", "Frozen Moglinster");

        // Take the Crystal
        Story.MapItemQuest(5613, "icepike", 5090);

        // You have to Fight
        Story.KillQuest(5614, "icepike", "Crystal of Glacera");

        // Fight your way Clear
        Story.MapItemQuest(5615, "icepike", 5091);

        // Take down Kezeroth!
        Story.KillQuest(5616, "icepike", "Chained Kezeroth");

        // Karok still Stands
        Story.KillQuest(5617, "icepike", "Karok The Fallen");
    }

    public void FrostvalPastPresentandFuture()
    {
        if (Core.isCompletedBefore(6648) || !Core.isSeasonalMapActive("frostvalperil"))
            return;
        if (!Core.isCompletedBefore(5617))
            Icepike();

        Story.PreLoad(this);

        // Memory #1 - Yeti or Not - 6636
        Story.KillQuest(6636, "frostvalpast", "Ice Master Yeti");

        // Activate the Spacetimebobulator - 6637
        Story.MapItemQuest(6637, "frostvalpast", 6165);

        // Memory #2 - Who Started the Fire - 6638
        Story.KillQuest(6638, "frostvalnext", "Arcane Fire");

        // Memory #2 - Moglins on Ice - 6639
        Story.KillQuest(6639, "frostvalnext", "Frozen Moglin");

        // Memory #2 - Ice Ice Golems - 6640
        Story.KillQuest(6640, "frostvalnext", "Ice Golem");

        // Memory #2 - Xanta Claus Can't Come - 6641
        Story.KillQuest(6641, "frostvalnext", "Xanta Claus");

        // Activate the Spacetimebobulator - 6642
        Story.MapItemQuest(6642, "frostvalnext", 6165);

        // Memory #3 - Wraithing Away - 6643
        Story.KillQuest(6643, "frostvalpresent", "Time Wraith");

        // Memory #3 - Echoes - 6644
        if (!Story.QuestProgression(6644))
        {
            Core.EnsureAccept(6644);
            Core.HuntMonster("frostvalpresent", "Echo of Cysero", "Echo of Cysero Defeated", 1);
            Core.HuntMonster("frostvalpresent", "Echo of Lim", "Echo of Lim Defeated", 1);
            Core.HuntMonster("frostvalpresent", "Echo of Sora", "Echo of Sora Defeated", 1);
            Core.HuntMonster("frostvalpresent", "Echo of Warlic", "Echo of Warlic Defeated", 1);
            Core.EnsureComplete(6644);
        }

        // Activate the Spacetimebobulator - 6645
        Story.MapItemQuest(6645, "frostvalpresent", 6165);

        // Memory #4 - Clear the Snow - 6646
        Story.MapItemQuest(6646, "frostvalfuture", 6166, 6);

        // Memory #4 - Fend off the Fiends - 6647
        Story.KillQuest(6647, "frostvalfuture", "Frost Fiend");

        // Memory #4 - The Frozen Warlock - 6648
        Story.KillQuest(6648, "frostvalfuture", "Wargoth the Frozen");
    }

    public void Snowview()
    {
        if (Core.isCompletedBefore(9015) || !Core.isSeasonalMapActive("snowview"))
            return;
        if (!Core.isCompletedBefore(6648))
            FrostvalPastPresentandFuture();

        Story.PreLoad(this);

        //Glorified Pest Control (9006)
        if (!Story.QuestProgression(9006))
        {
            Core.EnsureAccept(9006);
            Core.HuntMonster("snowview", "Mountain Owl", "Owl Feather Bundle", 7);
            Core.HuntMonster("snowview", "Arctic Fox", "Fox Fur Tuft", 7);
            Core.EnsureComplete(9006);
        }

        //Mingling Sights (9007)
        Story.MapItemQuest(9007, "snowview", new[] { 10989, 10990 });

        //Sore Long Faces (9008)
        Story.KillQuest(9008, "snowview", "Tundra Steed");

        //Eggcellent Trade (9009)
        Story.MapItemQuest(9009, "snowview", 10991);
        Story.KillQuest(9009, "snowview", "Arctic Fox");

        //Homemade Stars (9010)
        Story.MapItemQuest(9010, "snowview", 10992, 4);
        Story.KillQuest(9010, "snowview", "Mountain Owl");

        //Rooted Remedy (9011)
        Story.MapItemQuest(9011, "snowview", 10993, 5);
        Story.MapItemQuest(9011, "snowview", 10994);

        //No Lasso Rodeo (9012)
        Story.KillQuest(9012, "snowview", "Tundra Steed");

        //A Gift of Faith (9013)
        if (!Story.QuestProgression(9013))
        {
            Core.EnsureAccept(9013);
            Core.HuntMonster("snowview", "Mountain Owl", "Owl Feathers", 7);
            Core.HuntMonster("snowview", "Arctic Fox", "Fox Fur", 7);
            Core.EnsureComplete(9013);
        }

        //Together from Afar (9014)
        Story.MapItemQuest(9014, "snowview", 10995);
        Story.KillQuest(9014, "snowview", "Tundra Steed");

        //Intruder From the Stars (9015)
        Story.KillQuest(9015, "snowview", "Vaderix");
    }

    public void SnowviewRace()
    {
        if (Core.isCompletedBefore(9026) || !Core.isSeasonalMapActive("snowviewrace"))
            return;
        if (!Core.isCompletedBefore(9015))
            Snowview();

        Story.PreLoad(this);

        //Encroaching Frost (9017)
        Story.MapItemQuest(9017, "snowviewrace", 11010);
        Story.KillQuest(9017, "snowviewrace", "Mountain Owl");

        //Horse Vision (9018)
        Story.KillQuest(9018, "snowviewrace", "Tundra Steed");

        //Frigid Mirage (9019)
        Story.MapItemQuest(9019, "snowviewrace", new[] { 11011, 11012, 11013 });

        //Hiding Cavities (9020)
        if (!Story.QuestProgression(9020))
        {
            Core.EnsureAccept(9020);
            Core.GetMapItem(11014, 1, "snowviewrace");
            Core.HuntMonster("snowviewrace", "Mountain Owl", "Owl Corralled", 7);
            Core.HuntMonster("snowviewrace", "Tundra Steed", "Horses Corralled", 7);
            Core.EnsureComplete(9020);
        }

        //Cosmic Interference (9021)
        Story.MapItemQuest(9021, "snowviewrace", 11015);
        Story.KillQuest(9021, "snowviewrace", "Juvenile Vaderix");

        //Cold Resistance (9022)
        Story.KillQuest(9022, "snowviewrace", "Juvenile Vaderix");

        //Bandits of Summer (9023)
        Story.MapItemQuest(9023, "snowviewrace", 11016);
        Story.KillQuest(9023, "snowviewrace", "Bandit");

        //Avalanche of Wings and Feelers (9024)
        if (!Story.QuestProgression(9024))
        {
            Core.EnsureAccept(9024);
            Core.HuntMonster("snowviewrace", "Bandit", "Bandits' Sash", 7);
            Core.HuntMonster("snowviewrace", "Juvenile Vaderix", "Vaderix Legs", 7);
            Core.EnsureComplete(9024);
        }

        //Bargain Bin Bounty (9025)
        Story.KillQuest(9025, "snowviewrace", "Bandit Fletcher");

        //Vaderix Requiem (9026)
        Story.KillQuest(9026, "snowviewrace", "Aurora Vaderix");
    }

    public void DeerHunt()
    {
        if (Bot.Quests.IsUnlocked(8433) || !Core.isSeasonalMapActive("deerhunt"))
            return;
        if (!Core.isCompletedBefore(9026))
            SnowviewRace();

        Story.PreLoad(this);

        // 8423 Scout the Area,
        if (!Story.QuestProgression(8423))
        {
            Core.EnsureAccept(8423);
            Core.GetMapItem(9372, 1, "deerhunt");
            Core.HuntMonster("deerhunt", "Deer?", "Animals Defeated", 8);
            Core.EnsureComplete(8423);
        }

        // 8424 Deer?
        Story.KillQuest(8424, "deerhunt", "Deer?");

        // 8425 Comparing Claws
        if (!Story.QuestProgression(8425))
        {
            Core.EnsureAccept(8425);
            Core.GetMapItem(9373, 4, "deerhunt");
            Core.HuntMonster("deerhunt", "Frightened Owl", "Owl Talon Sample", 8);
            Core.HuntMonster("deerhunt", "Scared Wolf", "Wolf Claw Sample", 8);
            Core.EnsureComplete(8425);
        }

        // 8426 Lair Investigated
        Story.MapItemQuest(8426, "deerhunt", new[] { 9374, 9375 });

        // 8427 Fight or Flight or Freeze
        Story.KillQuest(8427, "deerhunt", "Frightened Owl");

        // 8428 Not Deer Hunting
        Story.KillQuest(8428, "deerhunt", "Deer?");

        // 8429 Monstrous Tracks
        Story.MapItemQuest(8429, "deerhunt", 9376, 6);

        // 8430  Final Blessing
        if (!Story.QuestProgression(8430))
        {
            Core.EnsureAccept(8430);
            Core.HuntMonster("deerhunt", "Scared Wolf", "Wolf Pelt Offering", 5);
            Core.HuntMonster("deerhunt", "Frightened Owl", "Owl Feather Offering", 5);
            Core.HuntMonster("deerhunt", "Deer?", "Deer Hide Offering", 5);
            Core.EnsureComplete(8430);
        }

        // 8431 The Zweinichthirsch
        Story.KillQuest(8431, "deerhunt", "Zweinichthirsch");

        // 8432 Cries Investigated
        Story.MapItemQuest(8432, "deerhunt", 9377);
    }

    public void BowJangles()
    {
        if (Core.isCompletedBefore(7828) || !Core.isSeasonalMapActive("frostvale"))
            return;
        if (!Core.isCompletedBefore(8432))
            DeerHunt();

        Story.PreLoad(this);
        Core.EquipClass(ClassType.Solo);

        //Beauty Comes At a Price (7819)
        Story.KillQuest(7819, "towerofmirrors", "Scarletta");

        //Bloody Skulls (7820)
        Story.KillQuest(7820, "epicvordred", "Ultra Vordred");

        //Making The World a Cleaner Place (7821)
        Story.KillQuest(7821, "palace", "Misery Eel");

        //Big and Deadly (7822)
        Bot.Quests.UpdateQuest(4361);
        Story.KillQuest(7822, "treetitanbattle", "Dakka the Dire Dragon");

        //A Hunting We Will Go (7823)
        Story.KillQuest(7823, "darkoviaforest", "Lich Of The Stone");

        //Returning to Oblivion (7824)
        if (!Story.QuestProgression(7824))
        {
            Core.EnsureAccept(7824);
            Core.HuntMonster("underworld", "Dreadfiend of Nulgath", "Dreadfiend Gone", 5);
            Core.HuntMonster("underworld", "Infernalfiend", "Infernalfiend Mauled", 5);
            Core.HuntMonster("underworld", "Bloodfiend", "Bloodfiend Destroyed", 5);
            Core.EnsureComplete(7824);
        }

        //Both Sides are Guilty (7825)
        if (!Story.QuestProgression(7825))
        {
            Core.EnsureAccept(7825);
            Core.HuntMonster("judgement", "Minos", "Minos Defeated", 1);
            Core.HuntMonster("judgement", "Rhadamanthys", "Rhadamanthys Beaten", 1);
            Core.HuntMonster("judgement", "Aeacus", "Aeacus Slain", 1);
            Core.EnsureComplete(7825);
        }

        //Bait and Switch (7826)
        Story.KillQuest(7826, "doomvault", "Princess Angler");

        //What Chaos Touches, We Destroy (7827)
        Story.KillQuest(7827, "orecavern", "Naga Baas");

        //A Finale to Remember (7828)
        Bot.Quests.UpdateQuest(2814);
        Story.KillQuest(7828, "stormtemple", "Chaos Lord Lionfang");
    }

    public void GlaceTomb()
    {
        if (Core.isCompletedBefore(9506) || !Core.isSeasonalMapActive("frostvale"))
            return;
        if (!Core.isCompletedBefore(7828))
            BowJangles();

        Story.PreLoad(this);
        Core.EquipClass(ClassType.Farm);

        // PTA Meeting 9497
        Story.MapItemQuest(9497, "glacetomb", new[] { 12421, 12422 });

        // Bear Essentials 9498
        Story.KillQuest(9498, "glacetomb", "Auberon");

        // Powder Sugar Faeries 9499
        Story.KillQuest(9499, "glacetomb", "Snow Fairy");

        // Water Intoxication 9500
        Story.KillQuest(9500, "glacetomb", "Auberon");

        // Wet Pages 9501
        Story.MapItemQuest(9501, "glacetomb", 12423, 7);
        Story.MapItemQuest(9501, "glacetomb", new[] { 12424, 12425 });

        // IceBox Break In 9502
        Story.MapItemQuest(9502, "glacetomb", 12426);
        Story.KillQuest(9502, "glacetomb", "Snow Fairy");

        // Necrocollege Rejects 9503
        Story.MapItemQuest(9503, "glacetomb", new[] { 12427, 12428 });
        Story.KillQuest(9503, "glacetomb", "Draugr");

        // Finger Paintings 9504
        Story.MapItemQuest(9504, "glacetomb", 12429, 5);

        // Exhibit on Ice 9505
        Story.MapItemQuest(9505, "glacetomb", 12430, 3);
        Story.KillQuest(9505, "glacetomb", "Draugr");

        Core.EquipClass(ClassType.Solo);
        // Academic Probation 9506
        Story.KillQuest(9506, "glacetomb", "Kriomein");
    }

    public void Fimbultomb()
    {
        if (Core.isCompletedBefore(9518) || !Core.isSeasonalMapActive("fimbultomb"))
            return;
        if (!Core.isCompletedBefore(9506))
            GlaceTomb();

        // Hold the Door 9509
        Story.MapItemQuest(9509, "fimbultomb", new[] { 12490, 12491 });
        Story.KillQuest(9509, "fimbultomb", "Draugr");

        // Floral Remedy 9510
        Story.MapItemQuest(9510, "fimbultomb", 12492, 7);
        Story.KillQuest(9510, "fimbultomb", "Sullied Auberon");

        // Caving Hazards 9511
        if (!Story.QuestProgression(9511))
        {
            Core.EnsureAccept(9511);
            Core.HuntMonster("fimbultomb", "Draugr", "Frosted Armor", 6);
            Core.HuntMonster("fimbultomb", "Sullied Auberon", "Bear Claws", 6);
            Core.EnsureComplete(9511);
        }

        // Poetic Ettin 9512
        Story.MapItemQuest(9512, "fimbultomb", 12493);
        Story.KillQuest(9512, "fimbultomb", "Ettin Golem");

        // In the Field 9513
        Story.MapItemQuest(9513, "fimbultomb", new[] { 12494, 12495, 12496 });

        // Nectar Tea 9514
        Story.MapItemQuest(9514, "fimbultomb", 12497, 7);
        Story.KillQuest(9514, "fimbultomb", "Ettin Golem");

        // Copied Homework 9515
        Story.KillQuest(9515, "fimbultomb", "Daselm");

        // Nepomancer 9516
        Story.KillQuest(9516, "fimbultomb", "Peter");

        // Invert the Cycle 9517
        Story.MapItemQuest(9517, "fimbultomb", 12498, 2);
        Story.KillQuest(9517, "fimbultomb", "Ettin Golem");

        // Death Squall 9518
        Story.KillQuest(9518, "fimbultomb", "Fimbulventr Witch");
    }

    public void MountOtzi()
    {
        if (Core.isCompletedBefore(8444) || !Core.isSeasonalMapActive("MountOtzi"))
            return;
        if (!Core.isCompletedBefore(9518))
            Fimbultomb();

        Story.PreLoad(this);

        // Light Midnight
        Story.MapItemQuest(8434, "MountOtzi", 9437, 7);

        // Actaeon Stew
        Story.KillQuest(8435, "MountOtzi", "Stitched Stag");

        // Vain Howl
        Story.KillQuest(8436, "MountOtzi", "Gauden Hound");

        // Holle's Meal
        if (!Story.QuestProgression(8437))
        {
            Story.MapItemQuest(8437, "MountOtzi", 9388);
            Story.MapItemQuest(8437, "MountOtzi", 9387, 6);
            Story.KillQuest(8437, "MountOtzi", "Stitched Stag");
        }

        // The Hidden One
        if (!Story.QuestProgression(8438))
        {
            Story.MapItemQuest(8438, "MountOtzi", 9389);
            Story.KillQuest(8438, "MountOtzi", "Gauden Hound");
        }

        //MountOtzi's Stones
        if (!Story.QuestProgression(8439))
        {
            Core.EnsureAccept(8439);
            Core.GetMapItem(9390, 7, "MountOtzi");
            Core.HuntMonster("MountOtzi", "Gauden Hound", "Hounds Repelled", 6);
            Core.HuntMonster("MountOtzi", "Mangled Stag", "Mangled Stags Repelled", 6);
            Core.EnsureComplete(8439);
        }

        //Faceless Hunters
        if (!Story.QuestProgression(8440))
        {
            Story.MapItemQuest(8440, "MountOtzi", 9391);
            Story.KillQuest(8440, "MountOtzi", "Sluagh Warrior");
        }

        //Stitch Work
        if (!Story.QuestProgression(8441))
        {
            Story.MapItemQuest(8441, "MountOtzi", 9392);
            Story.KillQuest(8441, "MountOtzi", "Mangled Stag");
        }

        //Killer Promotion
        if (!Story.QuestProgression(8442))
        {
            Story.MapItemQuest(8442, "MountOtzi", 9393, 7);
            Story.KillQuest(8442, "MountOtzi", "Sluagh Warrior");
        }

        //Cold Pleasures
        if (!Story.QuestProgression(8443))
        {
            Story.MapItemQuest(8443, "MountOtzi", 9394);
            Story.KillQuest(8443, "MountOtzi", "Sluagh Warrior");
        }

        //Corvus Mellori
        Story.KillQuest(8444, "MountOtzi", "Sluagh Mellori", AutoCompleteQuest: false);
    }

    public void Otziwar()
    {
        if (Core.isCompletedBefore(8451))
            return;

        if (!Core.isCompletedBefore(8444))
            MountOtzi();

        Story.PreLoad(this);

        // 8446 and 8447 => Sluagh Medals && Mega Sluagh Medals
        if (!Core.isCompletedBefore(8448))
        {
            Core.EnsureAcceptmultiple(new[] { 8446, 8447 });
            Core.HuntMonster("otziwar", "Sluagh Warrior", "Sluagh Medals", 5);
            Core.EnsureComplete(8446);
            Core.HuntMonster("otziwar", "Sluagh Warrior", "Mega Sluagh Medals", 3);
            Core.EnsureComplete(8447);
        }

        // Glacial Archaeology 8448
        Story.KillQuest(8448, "otziwar", "Sluagh Warrior");

        // Calcium Dating 8449
        Story.KillQuest(8449, "otziwar", "Gauden Hound");

        // Circling Crows 8450
        Story.KillQuest(8450, "otziwar", "Sluagh Mellori");

        // Powder Snow 8451
        Story.KillQuest(8451, "otziwar", "Huntress Valais");
    }

    public void HolidayHotel()
    {
        if (Core.isCompletedBefore(10003) || !Core.isSeasonalMapActive("holidayhotel"))
            return;
        if (!Core.isCompletedBefore(8451))
            Otziwar();

        Story.PreLoad(this);

        #region Useable Monsters
        string[] UseableMonsters = new[]
        {
            "Hydrochloric Acid", // UseableMonsters[0],
            "Lost Giftbox", // UseableMonsters[1],
            "Cold Apparition", // UseableMonsters[2],
            "Hotel Guest", // UseableMonsters[3],
            "Memory Leech", // UseableMonsters[4]
        };
        #endregion Useable Monsters

        // 9993 | Mouth of a Home
        if (!Story.QuestProgression(9993))
        {
            Core.HuntMonsterQuest(9993, ("holidayhotel", UseableMonsters[0], ClassType.Farm));
        }

        // 9994 | Windpipe Hallway
        Story.MapItemQuest(
            9994,
            new[]
            {
                (13977, 5, "holidayhotel"),
                (13967, 1, "holidayhotel"),
                (13968, 1, "holidayhotel"),
            }
        );

        // 9995 | Foreign Body Aspiration
        if (!Story.QuestProgression(9995))
        {
            Core.HuntMonsterQuest(9995, ("holidayhotel", UseableMonsters[1], ClassType.Farm));
        }

        // 9996 | Left Arm Vein
        Story.MapItemQuest(9996, "holidayhotel", new[] { 13969, 13970 });
        Story.KillQuest(9996, "holidayhotel", UseableMonsters[2]);

        // 9997 | Left Arm Artery
        Story.MapItemQuest(9997, "holidayhotel", new[] { 13971, 13972 });
        Story.KillQuest(9997, "holidayhotel", UseableMonsters[2]);

        // 9998 | Right Arm Vein
        Story.MapItemQuest(9998, "holidayhotel", new[] { 13973, 13974, 13975 });

        // 10001 | Right Arm Artery
        if (!Story.QuestProgression(10001))
        {
            Core.HuntMonsterQuest(10001, ("holidayhotel", UseableMonsters[3], ClassType.Farm));
        }

        // 10002 | Cryophobia
        Story.MapItemQuest(10002, "holidayhotel", 13976);

        // 10003 | Maceration
        if (!Story.QuestProgression(10003))
        {
            Core.HuntMonsterQuest(10003, ("holidayhotel", UseableMonsters[4], ClassType.Solo));
        }
    }

    public void HolidayHorror()
    {
        if (Core.isCompletedBefore(10014) || !Core.isSeasonalMapActive("holidayhorror"))
            return;
        if (!Core.isCompletedBefore(10003))
            HolidayHotel();

        Story.PreLoad(this);

        #region Useable Monsters
        string[] UseableMonsters = new[]
        {
            "Trey Simulacrum", // UseableMonsters[0],
            "Hydrochloric Acid", // UseableMonsters[1],
            "Alteon Simulacrum", // UseableMonsters[2],
            "Lynaria Simulacrum", // UseableMonsters[3],
            "Brittany Simulacrum", // UseableMonsters[4],
            "Brentan Simulacrum", // UseableMonsters[5],
            "La Simulacrum", // UseableMonsters[6],
            "Re Simulacrum", // UseableMonsters[7],
            "Cold Apparition", // UseableMonsters[8],
            "Hotel Guest", // UseableMonsters[9],
            "Yaga", // UseableMonsters[10],
            "Mockingbird", // UseableMonsters[11],
            "Cold Grudge", // UseableMonsters[12]
        };
        #endregion Useable Monsters

        // 10005 | Chilblain
        if (!Story.QuestProgression(10005))
        {
            Core.HuntMonsterQuest(10005, ("holidayhorror", UseableMonsters[8], ClassType.Farm));
        }

        // 10006 | Fool's Gold
        Story.MapItemQuest(10006, "holidayhorror", 13994);
        Story.KillQuest(10006, "holidayhorror", UseableMonsters[0]);

        // 10007 | Acid Reflux
        Story.MapItemQuest(10007, "holidayhorror", 13995, 4);
        Story.KillQuest(10007, "holidayhorror", UseableMonsters[1]);

        // 10008 | Sour Notes
        if (!Story.QuestProgression(10008))
        {
            Core.EquipClass(ClassType.Solo);
            Core.EnsureAccept(10008);
            Core.HuntMonster("holidayhorror", UseableMonsters[2], "Alteon's Shard");
            Core.HuntMonster("holidayhorror", UseableMonsters[3], "Lynaria's Shard");
            Core.EnsureComplete(10008);
        }

        // 10009 | Phantom Pain
        if (!Story.QuestProgression(10009))
        {
            Core.EquipClass(ClassType.Solo);
            Core.EnsureAccept(10009);
            Core.HuntMonster("holidayhorror", UseableMonsters[4], "Brittany's Shard");
            Core.HuntMonster("holidayhorror", UseableMonsters[5], "Brentan's Shard");
            Core.EnsureComplete(10009);
        }

        // 10010 | Kleptothermy
        if (!Story.QuestProgression(10010))
        {
            Core.EnsureAccept(10010);
            Core.KillMonster("holidayhorror", "r7", "Left", UseableMonsters[6], "La's Shard");
            Core.KillMonster("holidayhorror", "r7", "Left", UseableMonsters[7], "Re's Shard");
            Story.MapItemQuest(10010, "holidayhorror", 13996);
        }

        // 10011 | Fie Fie
        Story.MapItemQuest(
            10011,
            new[] { (13997, 1, "holidayhorror"), (13998, 5, "holidayhorror") }
        );

        // 10012 | Here of Free Will?
        Story.MapItemQuest(10012, "holidayhorror", 14000);
        Story.KillQuest(10012, "holidayhorror", UseableMonsters[9]);

        // 10013 | Arrived by Compulsion?
        Story.MapItemQuest(10013, "holidayhorror", 13999);
        Story.KillQuest(10013, "holidayhorror", UseableMonsters[10]);

        // 10014 | Empty Nest
        if (!Story.QuestProgression(10014))
        {
            Core.CutSceneFixer("holidayhorror", "r12", "Cut3");
            Core.HuntMonsterQuest(10014, ("holidayhorror", UseableMonsters[11], ClassType.Solo));
        }
    }

    public void FrostvalGala()
    {
        if (Core.isCompletedBefore(10523) || !Core.isSeasonalMapActive("frostvalgala"))
            return;

        Story.PreLoad(this);

        #region Useable Monsters
        string[] UseableMonsters = new[]
        {
            "Vaughn Knight", // UseableMonsters[0],
            "Granville Knight", // UseableMonsters[1],
            "Noelle Knight", // UseableMonsters[2],
            "Unsung Knight", // UseableMonsters[3],
            "Unsung Beast", // UseableMonsters[4],
            "Unsung Queen", // UseableMonsters[5]
        };
        #endregion Useable Monsters

        // 10514 | Miraculous Reunion
        if (!Story.QuestProgression(10514))
        {
            Story.MapItemQuest(10514, "frostvalgala", new[] { 15286, 15287 });
            Core.HuntMonsterQuest(10514, ("frostvalgala", UseableMonsters[0], ClassType.Farm));
        }

        // 10515 | Emergency Management
        if (!Story.QuestProgression(10515))
        {
            Core.EnsureAccept(10515);
            Story.MapItemQuest(10515, "frostvalgala", 15288, AutoCompleteQuest: false);
            Core.HuntMonster("frostvalgala", UseableMonsters[1], "Granville Crest", 6);
            Core.EnsureComplete(10515);
        }

        // 10516 | Noble Character
        if (!Story.QuestProgression(10516))
        {
            Story.MapItemQuest(10516, "frostvalgala", 15289);
            Core.HuntMonsterQuest(10516, ("frostvalgala", UseableMonsters[2], ClassType.Farm));
        }

        // 10517 | Breaking Bread
        if (!Story.QuestProgression(10517))
        {
            Story.MapItemQuest(
                10517,
                new[]
                {
                    (15290, 5, "frostvalgala"),
                    (15291, 1, "frostvalgala"),
                    (15292, 1, "frostvalgala"),
                }
            );
        }

        // 10518 | The Poacher and the Stag
        if (!Story.QuestProgression(10518))
        {
            Core.HuntMonsterQuest(
                10518,
                ("frostvalgala", UseableMonsters[0], ClassType.Farm),
                ("frostvalgala", UseableMonsters[1], ClassType.Farm)
            );
        }

        // 10519 | Knights Unsung
        if (!Story.QuestProgression(10519))
        {
            Core.HuntMonsterQuest(10519, ("frostvalgala", UseableMonsters[3], ClassType.Farm));
        }

        // 10520 | Silver Spoon Fed
        if (!Story.QuestProgression(10520))
        {
            Story.MapItemQuest(10520, "frostvalgala", 15293, 5);
        }

        // 10521 | Like-Minded Enemies
        if (!Story.QuestProgression(10521))
        {
            Story.MapItemQuest(10521, "frostvalgala", 15294);
            Core.HuntMonsterQuest(10521, ("frostvalgala", UseableMonsters[4], ClassType.Farm));
        }

        // 10522 | Heroic Entrance
        if (!Story.QuestProgression(10522))
        {
            Core.HuntMonsterQuest(
                10522,
                ("frostvalgala", UseableMonsters[4], ClassType.Farm),
                ("frostvalgala", UseableMonsters[3], ClassType.Farm)
            );
        }

        // 10523 | I'm With You in the Dark
        if (!Story.QuestProgression(10523))
        {
            Core.HuntMonsterQuest(10523, ("frostvalgala", UseableMonsters[5], ClassType.Solo));
        }
    }

    public void UnsungNecropolis()
    {
        if (Core.isCompletedBefore(10535) || !Core.isSeasonalMapActive("unsungnecropolis"))
            return;

        FrostvalGala();

        Story.PreLoad(this);

        #region Useable Monsters
        string[] UseableMonsters = new[]
        {
            "Unsung Beast", // UseableMonsters[0],
            "Unsung Knight", // UseableMonsters[1],
            "Bone Dragonling", // UseableMonsters[2],
            "Doom Figment", // UseableMonsters[3],
            "Dracolich Blain", // UseableMonsters[4],
            "Unsung Mage", // UseableMonsters[5],
            "Dracolich Sole", // UseableMonsters[6],
            "Unsung Warrior", // UseableMonsters[7],
            "The Unsung", // UseableMonsters[8]
        };
        #endregion Useable Monsters

        // 10526 | Fade in from Black
        if (!Story.QuestProgression(10526))
        {
            Core.HuntMonsterQuest(10526, ("unsungnecropolis", UseableMonsters[0], ClassType.Farm));
        }

        // 10527 | Hyping Up
        if (!Story.QuestProgression(10527))
        {
            Core.HuntMonsterQuest(10527, ("unsungnecropolis", UseableMonsters[1], ClassType.Farm));
        }

        // 10528 | Little Buddies
        if (!Story.QuestProgression(10528))
        {
            Core.EnsureAccept(10528);
            Core.HuntMonster("unsungnecropolis", UseableMonsters[2], "Dragonling ID Tag", 3);
            Core.GetMapItem(15311, 1, "unsungnecropolis");
            Core.EnsureComplete(10528);
        }

        // 10529 | Selective Memory
        if (!Story.QuestProgression(10529))
        {
            Story.MapItemQuest(10529, "unsungnecropolis", 15312);
            Core.HuntMonsterQuest(10529, ("unsungnecropolis", UseableMonsters[3], ClassType.Farm));
        }

        // 10530 | Old Painless
        if (!Story.QuestProgression(10530))
        {
            Core.HuntMonsterQuest(10530, ("unsungnecropolis", UseableMonsters[4], ClassType.Solo));
        }

        // 10531 | Peeved and Peckish
        if (!Story.QuestProgression(10531))
        {
            Story.MapItemQuest(10531, "unsungnecropolis", 15313);
            Core.HuntMonsterQuest(10531, ("unsungnecropolis", UseableMonsters[5], ClassType.Farm));
        }

        // 10532 | Machetes at Dawn
        if (!Story.QuestProgression(10532))
        {
            Core.HuntMonsterQuest(10532, ("unsungnecropolis", UseableMonsters[6], ClassType.Solo));
        }

        // 10533 | Lowlife Poachers
        if (!Story.QuestProgression(10533))
        {
            Story.MapItemQuest(
                10533,
                new[] { (15314, 6, "unsungnecropolis"), (15315, 1, "unsungnecropolis") }
            );
        }

        // 10534 | Serene Meditation
        if (!Story.QuestProgression(10534))
        {
            Story.MapItemQuest(10534, "unsungnecropolis", 15316);
            Core.HuntMonsterQuest(10534, ("unsungnecropolis", UseableMonsters[7], ClassType.Farm));
        }

        // 10535 | The Right to Choose
        if (!Story.QuestProgression(10535))
        {
            Core.HuntMonsterQuest(10535, ("unsungnecropolis", UseableMonsters[8], ClassType.Solo));
        }
    }
	
	public void DragonFrostval()
    {
        if (Core.isCompletedBefore(10983)|| !Core.isSeasonalMapActive("dragonfrostval"))
            return;

        Story.PreLoad(this);

        string[] UseableMonsters =
        [
            "Black Ice Dragon", // UseableMonsters[0]
            "Brightfrost Wyvern", // UseableMonsters[1]
            "Dark DragonMaster", // UseableMonsters[2]
            "DragonMaster Auriga", // UseableMonsters[3]
            "Dragonseeker", // UseableMonsters[4]
            "Hateful Dracolich", // UseableMonsters[5]
            "Ice Dracolich", // UseableMonsters[6]
            "Rowdy Baby Dragon", // UseableMonsters[7]
        ];

        // 10974 | Wiley Wyverns
        if (!Story.QuestProgression(10974))
        {
            Story.KillQuest(10974, "dragonfrostval", UseableMonsters[1]); // Caged Wyvern x12
        }

        // 10975 | Unc Galanoth
        if (!Story.QuestProgression(10975))
        {
            Story.MapItemQuest(10975, "dragonfrostval", 16485);
            Story.KillQuest(10975, "dragonfrostval", UseableMonsters[7]); // Baby Dragon Tooth x6
        }

        // 10976 | Merry Celestimas!
        if (!Story.QuestProgression(10976))
        {
            Story.MapItemQuest(10976, "dragonfrostval", 16486, 6);
        }

        // 10977 | Baby Brawl
        if (!Story.QuestProgression(10977))
        {
            Core.EnsureAccept(10977);
            Core.HuntMonster("dragonfrostval", UseableMonsters[7], "Drool-soaked Present", 4);
            Core.HuntMonster("dragonfrostval", UseableMonsters[1], "Frostbitten Present", 8);
            Core.EnsureComplete(10977);
        }

        // 10978 | Dragonless Masters
        if (!Story.QuestProgression(10978))
        {
            Story.KillQuest(10978, "dragonfrostval", UseableMonsters[2]); // Black Amulet x15
        }

        // 10979 | A Lonely Frostval
        if (!Story.QuestProgression(10979))
        {
            Story.KillQuest(10979, "dragonfrostval", UseableMonsters[4]); // Dragon's Keepsake x5
        }

        // 10980 | Dragonsitting
        if (!Story.QuestProgression(10980))
        {
            Story.MapItemQuest(10980, "dragonfrostval", 16487, 4);
        }

        // 10981 | Blood Runs Cold
        if (!Story.QuestProgression(10981))
        {
            Story.KillQuest(10981, "dragonfrostval", UseableMonsters[6]); // Poisoned Ice x1
        }

        // 10982 | Bone and Dragonsbane
        if (!Story.QuestProgression(10982))
        {
            Story.KillQuest(10982, "dragonfrostval", UseableMonsters[5]); // Poisoned Marrow x1
        }

        // 10983 | Auriga of the Night Sky
        if (!Story.QuestProgression(10983))
        {
            Core.EnsureAccept(10983);
            Core.HuntMonster("dragonfrostval", UseableMonsters[0], "Black Ice Dragon Defeated", 2);
            Core.HuntMonster("dragonfrostval", UseableMonsters[3], "Auriga Defeated", 1);
            Core.EnsureComplete(10983);
        }
	}
	
    public void CapellaPeak()
    {
        if (Core.isCompletedBefore(10995)|| !Core.isSeasonalMapActive("capellapeak"))
            return;

		DragonFrostval();
        Story.PreLoad(this);

        string[] UseableMonsters =
        [
            "Black Dracolich Head", // UseableMonsters[0]
            "Dark DragonMaster", // UseableMonsters[1]
            "Dracolich Gasha", // UseableMonsters[2]
            "Dracolich Haedus", // UseableMonsters[3]
            "Dracolich Kalinan", // UseableMonsters[4]
            "Dracolich Saclateni", // UseableMonsters[5]
            "Dragonlord", // UseableMonsters[6]
            "DragonMaster Auriga", // UseableMonsters[7]
            "Dragonseeker", // UseableMonsters[8]
            "Frigid Dracolich", // UseableMonsters[9]
        ];

        // 10986 | Drastic Safety Measures
        if (!Story.QuestProgression(10986))
        {
            Story.KillQuest(10986, "capellapeak", UseableMonsters[8]); // Dragonsbane Vial x6
        }

        // 10987 | DragonMaster Pitfalls
        if (!Story.QuestProgression(10987))
        {
            Story.KillQuest(10987, "capellapeak", UseableMonsters[1]); // Decorative Amulet x4
        }

        // 10988 | Strange Bedfellows
        if (!Story.QuestProgression(10988))
        {
            Core.EnsureAccept(10988);
            Core.HuntMonster("capellapeak", UseableMonsters[8], "Dragonsbane Cure", 6);
            Core.HuntMonster("capellapeak", UseableMonsters[1], "Safety Shackle", 6);
            Core.EnsureComplete(10988);
        }

        // 10989 | Dragonlord's Unease
        if (!Story.QuestProgression(10989))
        {
            Story.KillQuest(10989, "capellapeak", UseableMonsters[6]); // Confiscated Amulet x1
        }

        // 10990 | Frozen Childhood
        if (!Story.QuestProgression(10990))
        {
            Story.KillQuest(10990, "capellapeak", UseableMonsters[9]); // Frostburned Bone x60
        }

        // 10991 | Ceylon and Cold Iron
        if (!Story.QuestProgression(10991))
        {
            Story.MapItemQuest(10991, "capellapeak", [16501, 16502, 16503, 16504]);
        }

        // 10992 | The Coming Flood
        if (!Story.QuestProgression(10992))
        {
            Story.KillQuest(10992, "capellapeak", UseableMonsters[6]); // Dragonlord's Saddle x2
        }

        // 10993 | The Charioteer's Steeds
        if (!Story.QuestProgression(10993))
        {
            Core.EnsureAccept(10993);
            Core.HuntMonster("capellapeak", UseableMonsters[2], "Gasha's Skull", 1);
            Core.HuntMonster("capellapeak", UseableMonsters[3], "Haedus' Skull", 1);
            Core.EnsureComplete(10993);
        }

        // 10994 | Deathly Eager
        if (!Story.QuestProgression(10994))
        {
            Core.EnsureAccept(10994);
            Core.HuntMonster("capellapeak", UseableMonsters[5], "Saclateni's Skull", 1);
            Core.HuntMonster("capellapeak", UseableMonsters[4], "Kalinan's Skull", 1);
            Core.EnsureComplete(10994);
        }

        // 10995 | Auriga's Brightest Star
        if (!Story.QuestProgression(10995))
        {
            Core.EnsureAccept(10995);
			Core.EquipClass(ClassType.Farm);
			Core.KillMonster("capellapeak", "r10", "Bottom", "*", "Black Ice Dracolich Defeated", 5);
            Core.KillMonster("capellapeak", "r10", "Bottom", "*", "DragonMaster Auriga Defeated", 1);
            Core.EnsureComplete(10995);
        }
    }
}
