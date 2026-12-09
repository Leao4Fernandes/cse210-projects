using System;

// EXCEEDING REQUIREMENTS:
// 1. Negative goals: I added a fourth kind of goal (NegativeGoal) for bad habits.
//    The user loses points each time it is recorded, but the score never goes below 0.
// 2. Levels and titles: every 1000 points is a new level with a new title, from
//    "Seeker" to "Eternal Hero". The program announces when the user levels up.
// 3. Input checking: invalid menu choices, numbers, and files do not crash the
//    program, and a bad file does not erase the goals that are already there.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
