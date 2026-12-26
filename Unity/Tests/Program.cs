using System;
using System.Numerics;
using BeanGuard;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

var left = new Fighter(0, Vector2.Zero, 10, 10, 0);
var right = new Fighter(1, Vector2.UnitX, 10, 10, 0);
var duel = new Battle(left, right);
for (int i = 0; i < Battle.Impact; i++) duel.Tick();
Check(left.Health == 10 && right.Health == 10, "No damage during windup");
duel.Tick();
Check(left.Health == 0 && right.Health == 0, "Simultaneous lethal hits");
for (int i = 0; i < 60; i++) duel.Tick();
Check(left.Motion == Motion.Death && right.Motion == Motion.Death, "Death is terminal");

var attacker = new Fighter(0, Vector2.Zero, 100, 10, 0);
var victim = new Fighter(1, Vector2.UnitX, 100, 0, 0);
var miss = new Battle(attacker, victim);
miss.Tick();
victim.Position *= 3;
for (int i = 0; i < Battle.Impact; i++) miss.Tick();
Check(victim.Health == 100, "Recheck reach on contact");

var demo = Battle.Demo();
var hero = demo.Fighters[0];
var far = demo.Fighters[1];
var near = demo.Fighters[2];
demo.Tick();
Check(hero.Target == near && hero.Motion == Motion.Run, "Run to nearest, not first in array");
bool retargeted = false;
for (int i = 0; i < 10 * Battle.Fps; i++)
{
    if (near.Health == 0 && hero.Target == far) retargeted = true;
    demo.Tick();
}
Check(retargeted && near.Health == 0 && far.Health == 0, "Retarget after kill");
Check(hero.Motion == Motion.Idle && hero.Health == 52, "Exactly four counterattacks, then idle");
Console.WriteLine("Battle checks passed.");
