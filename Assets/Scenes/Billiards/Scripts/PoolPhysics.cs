using System.Collections.Generic;
using UnityEngine;


namespace Assets.Scenes.Billiards.Scripts
{
    public sealed class Ball
    {
        public int     Number;
        public bool    Potted;
        public Vector2 Position;
        public Vector2 Velocity;

    }   // class Ball



    // Table-plane simulation. Units are decimetres (10 units = 1 m).
    public sealed class PoolPhysics
    {
        public const    float     CornerCapture  = 0.75f;
        public const    float     HalfLength     = 12.7f;
        public const    float     HalfWidth      = 6.35f;
        public const    float     Radius         = 0.2857f;
        public const    float     SideCapture    = 0.6f;

        public readonly Ball[]    Balls          = new Ball[16];
        public readonly List<int> PottedThisShot = new(16);

        public static readonly Vector2[] Pockets =
        {
            new(-HalfLength, -HalfWidth),
            new( 0f,         -HalfWidth),
            new( HalfLength, -HalfWidth),
            new(-HalfLength,  HalfWidth),
            new( 0f,          HalfWidth),
            new( HalfLength,  HalfWidth)
        };

        public int FirstHit { get; private set; }

        // Tuned by the physics settings.
        public float BallBounce    = 0.95f;
        public float CushionBounce = 0.8f;
        public float RollDecel     = 2.2f;

        // Hardest impact speeds during the last Step, for sound effects.
        public float BallImpact    { get; private set; }
        public float CushionImpact { get; private set; }



        private const float Drag      = 0.25f;
        private const float StopSpeed = 0.05f;
        private const int   Substeps  = 16;



        public PoolPhysics()
        {
            for (int i = 0; i < Balls.Length; i++)
            {
                Balls[i] = new Ball { Number = i };
            }

            Rack();

        }   // PoolPhysics()



        public void BeginShot()
        {
            PottedThisShot.Clear();
            FirstHit = -1;

        }   // BeginShot()


        public bool IsFree(Vector2 pos, int ignore)
        {
            if (Mathf.Abs(pos.x) > HalfLength - Radius || Mathf.Abs(pos.y) > HalfWidth - Radius)
            {
                return false;
            }

            foreach (Vector2 p in Pockets)
            {
                if ((pos - p).magnitude < CornerCapture)
                {
                    return false;
                }
            }

            foreach (Ball b in Balls)
            {
                if (!b.Potted && b.Number != ignore && (b.Position - pos).magnitude < Radius * 2f)
                {
                    return false;
                }
            }

            return true;

        }   // IsFree()


        public bool Moving
        {
            get
            {
                foreach (Ball b in Balls)
                {
                    if (!b.Potted && b.Velocity != Vector2.zero)
                    {
                        return true;
                    }
                }

                return false;
            }
        }


        public void Place(int number, Vector2 pos)
        {
            Ball b     = Balls[number];
            b.Position = pos;
            b.Potted   = false;
            b.Velocity = Vector2.zero;

        }   // Place()


        public void Rack()
        {
            int[] order = { 1, 9, 2, 10, 8, 3, 11, 4, 12, 5, 13, 6, 14, 15, 7 };

            const float gap = Radius * 2.01f;
            int n = 0;

            for (int row = 0; row < 5; row++)
            {
                for (int i = 0; i <= row; i++)
                {
                    Place(order[n++], new Vector2(HalfLength * 0.5f + row * gap * 0.866f, (i - row * 0.5f) * gap));
                }
            }
                 
            Place(0, new Vector2(-HalfLength * 0.5f, 0f));
            BeginShot();

        }   // Rack()


        public void Step(float dt)
        {
            float h = dt / Substeps;

            BallImpact    = 0f;
            CushionImpact = 0f;

            for (int s = 0; s < Substeps; s++)
            {
                foreach (Ball b in Balls)
                {
                    if (b.Potted)
                    {
                        continue;
                    }

                    b.Position += b.Velocity * h;

                    float speed = b.Velocity.magnitude;
                    float next  = speed - (RollDecel + Drag * speed) * h;

                    b.Velocity = (next <= StopSpeed)
                               ? Vector2.zero
                               : b.Velocity * (next / speed);
                }

                for (int i = 0; i < Balls.Length; i++)
                {
                    for (int j = i + 1; j < Balls.Length; j++)
                    {
                        Collide(Balls[i], Balls[j]);
                    }
                }

                foreach (Ball b in Balls)
                {
                    if (!b.Potted && !TryPot(b))
                    {
                        Cushion(b);
                    }
                }
            }

        }   // Step() 



        private void Collide(Ball a, Ball b)
        {
            if (a.Potted || b.Potted)
            {
                return;
            }

            Vector2 d  = b.Position - a.Position;
            float   sq = d.sqrMagnitude;

            if (sq >= 4f * Radius * Radius || sq < 1e-8f)
            {
                return;
            }

            float dist = Mathf.Sqrt(sq);

            Vector2 n    = d / dist;
            Vector2 push = n * ((2f * Radius - dist) * 0.5f);

            a.Position -= push;
            b.Position += push;

            if (FirstHit < 0 && a.Number == 0)
            {
                FirstHit = b.Number;
            }

            float closing = Vector2.Dot(a.Velocity - b.Velocity, n);

            if (closing <= 0f)
            {
                return;
            }

            BallImpact = Mathf.Max(BallImpact, closing);

            Vector2 impulse = n * (closing * (1f + BallBounce) * 0.5f);

            a.Velocity -= impulse;
            b.Velocity += impulse;

        }   // Collide()


        private void Cushion(Ball ball)
        {
            const float x = HalfLength - Radius;
            const float y = HalfWidth  - Radius;

            if (Mathf.Abs(ball.Position.x) > x)
            {
                if (ball.Velocity.x * ball.Position.x > 0f)
                {
                    CushionImpact    = Mathf.Max(CushionImpact, Mathf.Abs(ball.Velocity.x));
                    ball.Velocity.x *= -CushionBounce;
                }

                ball.Position.x = Mathf.Clamp(ball.Position.x, -x, x);
            }

            if (Mathf.Abs(ball.Position.y) > y)
            {
                if (ball.Velocity.y * ball.Position.y > 0f)
                {
                    CushionImpact    = Mathf.Max(CushionImpact, Mathf.Abs(ball.Velocity.y));
                    ball.Velocity.y *= -CushionBounce;
                }

                ball.Position.y = Mathf.Clamp(ball.Position.y, -y, y);
            }

        }   // Cushion()


        private bool TryPot(Ball b)
        {
            for (int i = 0; i < Pockets.Length; i++)
            {
                float capture = (i == 1 || i == 4)
                              ? SideCapture
                              : CornerCapture;

                if ((b.Position - Pockets[i]).sqrMagnitude >= capture * capture)
                {
                    continue;
                }

                b.Potted   = true;
                b.Velocity = Vector2.zero;

                PottedThisShot.Add(b.Number);

                return true;
            }

            return false;

        }   // TryPot()


    }   // class PoolPhysics

}   // namespace Assets.Scenes.Billiards.Scripts
