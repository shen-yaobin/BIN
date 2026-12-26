using System;
using System.Numerics;

namespace BeanGuard
{
    public enum Motion { Idle, Run, Attack, Hit, Death }

    public sealed class Fighter
    {
        public readonly int Team, MaxHealth, Damage;
        public readonly float Speed;
        public Vector2 Position { get; internal set; }
        public Vector2 Facing { get; internal set; }
        public int Health { get; internal set; }
        public Motion Motion { get; internal set; }
        public int Frame { get; internal set; }
        internal Fighter Target;
        internal int Incoming;
        internal Vector2 Movement;
        internal bool Recoil;

        public Fighter(int team, Vector2 position, int health, int damage, float speed)
        {
            Team = team;
            Position = position;
            Facing = team == 0 ? Vector2.UnitX : -Vector2.UnitX;
            Health = MaxHealth = health;
            Damage = damage;
            Speed = speed;
        }

        internal void Enter(Motion state)
        {
            Motion = state;
            Frame = 0;
        }
    }

    // One simulation tick per source animation frame. Positions are in metres on XZ.
    public sealed class Battle
    {
        public const int Fps = 24;
        public const int Impact = 12;
        public const float Reach = 1.4f;
        public readonly Fighter[] Fighters;

        public Battle(params Fighter[] fighters) => Fighters = fighters;

        public static Battle Demo() => new Battle(
            new Fighter(0, new Vector2(-2.7f, 0), 100, 25, 1.65f),
            new Fighter(1, new Vector2(2.25f, 1.15f), 50, 12, 0),
            new Fighter(1, new Vector2(0, -1.15f), 50, 12, 0)
        );

        public void Tick()
        {
            foreach (var unit in Fighters)
            {
                unit.Frame++;
                if (unit.Health == 0) continue;
                if (unit.Recoil && unit.Frame >= Impact + 3)
                {
                    unit.Recoil = false;
                    unit.Enter(Motion.Hit);
                }
                if (unit.Motion == Motion.Hit && unit.Frame < 14) continue;
                if (unit.Motion == Motion.Attack && unit.Frame < 24)
                {
                    // Lock the original victim for this swing, even if a closer one appears.
                    if (unit.Frame == Impact && unit.Target.Health > 0 &&
                        Vector2.Distance(unit.Position, unit.Target.Position) <= Reach + 0.001f)
                        unit.Target.Incoming += unit.Damage;
                    continue;
                }

                var target = NearestEnemy(unit);
                unit.Target = target;
                if (target == null)
                {
                    if (unit.Motion != Motion.Idle) unit.Enter(Motion.Idle);
                    continue;
                }

                Vector2 delta = target.Position - unit.Position;
                float distance = delta.Length();
                if (distance > 0) unit.Facing = delta / distance;
                if (distance <= Reach + 0.001f)
                {
                    unit.Enter(Motion.Attack);
                }
                else if (unit.Speed > 0)
                {
                    if (unit.Motion != Motion.Run) unit.Enter(Motion.Run);
                    unit.Movement = unit.Facing * Math.Min(unit.Speed / Fps, distance - Reach);
                }
                else if (unit.Motion != Motion.Idle) unit.Enter(Motion.Idle);
            }

            // Evaluate all decisions against the same positions and health.
            foreach (var unit in Fighters)
            {
                unit.Position += unit.Movement;
                unit.Movement = Vector2.Zero;
                if (unit.Incoming == 0) continue;
                unit.Health = Math.Max(0, unit.Health - unit.Incoming);
                unit.Incoming = 0;
                if (unit.Health == 0) unit.Enter(Motion.Death);
                else if (unit.Motion == Motion.Attack && unit.Frame >= Impact && unit.Frame < Impact + 3)
                    unit.Recoil = true; // Show contact before reacting to a simultaneous hit.
                else unit.Enter(Motion.Hit);
            }
        }

        private Fighter NearestEnemy(Fighter unit)
        {
            Fighter best = null;
            float closest = float.PositiveInfinity;
            foreach (var other in Fighters)
            {
                if (other.Team == unit.Team || other.Health == 0) continue;
                float d = Vector2.DistanceSquared(unit.Position, other.Position);
                if (d >= closest) continue;
                best = other;
                closest = d;
            }
            return best;
        }
    }
}
