using Assets.Scenes.Billiards.Editor;
using Assets.Scenes.Billiards.Scripts;
using UnityEngine;
using UnityEngine.Rendering;


namespace Assets.Scenes.Billiards.Editor
{
    // Builds the table at runtime, reads input and mirrors the simulation.
    public sealed class PoolGame : MonoBehaviour
    {
        public PoolAudio   Audio { get; private set; }
        public PoolRules   Rules { get; private set; }
        public PoolPhysics Table { get; private set; }
        public UiTheme     Theme => theme;



        [SerializeField] private UiTheme theme;



        private const float PowerSensitivity =  0.04f;
        private const float FieldOfView      = 50.00f;
        private const float FitMargin        =  0.76f;      // Fraction of the screen the table may fill.
        private const float PlaceSensitivity =  0.25f;
        private const float GlowSize         =  1.40f;      // Width of the halo quad.
        private const float GlowAtFullPull   =  0.07f;      // Glow left with the cue fully drawn back.
        private const float GlowFadeOut      =  0.30f;      // Seconds to disappear after release.
        private const float TablePitch       = 45.00f;
        private const int   ChainLength      =  3;          // Further balls the target line carries on to.


        private readonly Renderer[]     glows       = new Renderer[16];
        private readonly Vector2[]      lastPos     = new Vector2[16];
        private readonly Transform[]    views       = new Transform[16];
        private readonly LineRenderer[] chainGuides = new LineRenderer[ChainLength];

        private int          aimBall  = -1;
        private float        aimAngle;
        private Material     baseMaterial;
        private Camera       cam;
        private bool         charging;
        private int          currentBreaker;
        private Transform    cue;
        private float        glowFade = 1.0f;
        private Material     glowMaterial;
        private LineRenderer guide;
        private PoolHud      hud;
        private Vector2      placeTarget;
        private bool         playing;
        private float        power;
        private float        settle;
        private bool         shotRunning;
        private LineRenderer targetGuide;
        private bool         topView;
        private bool         wasPlacing;



        public void AddHudButton(string text, System.Action clicked) => hud.AddButton(text, clicked);


        public void ApplySettings()
        {
            Table.BallBounce    = GameSettings.Get(Setting.BallBounce);
            Table.CushionBounce = GameSettings.Get(Setting.RailBounce);
            Table.RollDecel     = GameSettings.Get(Setting.Friction);

        }   // ApplySettings()


        public void SetHudVisible(bool visible) => hud.SetVisible(visible);


        // Menus turn input and the simulation off.
        public void SetPlaying(bool value)
        {
            charging = false;
            playing  = value;
            power    = 0.0f;

            if (!value)
            {
                Cursor.lockState = CursorLockMode.None;
            }

        }   // SetPlaying()


        // Fires the cue ball. Power is 0..1.
        public bool Shoot(Vector2 direction, float strength)
        {
            if (shotRunning || Rules.Winner >= 0 || Rules.BallInHand)
            {
                return false;
            }

            Table.BeginShot();
            Rules.CountShot();

            shotRunning             = true;
            Table.Balls[0].Velocity = direction.normalized * (Mathf.Clamp01(strength) * GameSettings.Get(Setting.CuePower));
            Audio.Strike(strength);

            return true;

        }   // Shoot()


        public void StartRack(int breaker)
        {
            currentBreaker = breaker;
            topView        = GameSettings.IsOn(Setting.TopDownStart);
            Restart();

        }   // StartRack()



        private void Aim()
        {
            if (Input.GetMouseButtonDown(0) && !PointerOverHud)
            {
                charging = true;
            }

            if (charging)
            {
                power = Mathf.Clamp01(power - Input.GetAxis("Mouse Y") * PowerSensitivity);

                if (!Input.GetMouseButtonUp(0))
                {
                    return;
                }

                if (power > 0.02f)
                {
                    Shoot(AimDirection, power);
                }

                charging = false;
                power    = 0.0f;
            }
            else if (topView)
            {
                if (!MouseOnTable(out Vector2 point))
                {
                    return;
                }

                Vector2 to = point - Table.Balls[0].Position;
                aimAngle   = Mathf.Atan2(to.y, to.x);
            }
            else
            {
                float fine = (Input.GetKey(KeyCode.LeftShift))
                           ? 0.2f
                           : 1.0f;

                aimAngle  -= Input.GetAxis("Mouse X") * GameSettings.Get(Setting.AimSensitivity) * fine * Mathf.Deg2Rad;
            }

        }   // Aim()


        private Vector2 AimDirection => new(Mathf.Cos(aimAngle), Mathf.Sin(aimAngle));


        private void Awake()
        {
            Audio               = gameObject.AddComponent<PoolAudio>();
            Audio.SetTracks(theme.tracks);

            baseMaterial        = GraphicsSettings.currentRenderPipeline.defaultMaterial;
            cam                 = Camera.main;
            cam.backgroundColor = new Color(0.07f, 0.08f, 0.10f);
            cam.clearFlags      = CameraClearFlags.SolidColor;
            cam.nearClipPlane   = 0.1f;
            Rules               = new PoolRules();
            Table               = new PoolPhysics();

            BuildTable();
            BuildBalls();
            BuildAimAids();
            BuildGlows();
            BuildHud();
            ApplySettings();

        }   // Awake()


        private void BuildAimAids()
        {
            guide       = NewGuide("Aim  Guide",    Color.white);
            targetGuide = NewGuide("Target  Guide", new Color(1.0f, 0.85f, 0.2f));

            for (int i = 0; i < ChainLength; i++)
            {
                chainGuides[i]                = NewGuide($"Chain  Guide  {i + 1}", Color.white);
                chainGuides[i].sharedMaterial = targetGuide.sharedMaterial;    // Follows the target line's colour.
                chainGuides[i].enabled        = false;
            }

            cue = new GameObject("Cue").transform;
            cue.SetParent(transform);

            Transform stick = Shape(PrimitiveType.Cylinder,
                                    "Stick",
                                    Vector3.zero,
                                    new Vector3(0.16f, 4.0f, 0.16f),
                                    NewMaterial(new Color(0.75f, 0.55f, 0.3f), 0.5f));

            stick.SetParent(cue, false);
            stick.SetLocalPositionAndRotation(new Vector3(0.0f, 0.0f, -4.0f), Quaternion.Euler(90.0f, 0.0f, 0.0f));

        }   // BuildAimAids()


        private void BuildBalls()
        {
            Color[] colors =
            {
                Color.white,
                new(0.95f, 0.75f, 0.05f),
                new(0.08f, 0.22f, 0.75f),
                new(0.80f, 0.08f, 0.08f),
                new(0.35f, 0.10f, 0.55f),
                new(0.95f, 0.40f, 0.05f),
                new(0.05f, 0.55f, 0.25f),
                new(0.45f, 0.05f, 0.10f),
                new(0.03f, 0.03f, 0.03f)
            };

            for (int i = 0; i < views.Length; i++)
            {
                Color     color    = colors[i <= 8 ? i : i - 8];
                Material  material = NewMaterial(Color.white, 0.8f);

                Texture2D texture  = new(1, 8)
                {
                    filterMode = FilterMode.Point,
                    wrapMode   = TextureWrapMode.Clamp
                };

                for (int y = 0; y < 8; y++)
                {
                    texture.SetPixel(0, y, (i > 8 && (y < 2 || y > 5))
                                            ? Color.white
                                            : color);
                }

                texture.Apply();
                material.SetTexture("_BaseMap", texture);

                views  [i] = Shape(PrimitiveType.Sphere,
                                   "Ball " + i,
                                   ToWorld(Table.Balls[i].Position),
                                   Vector3.one * (PoolPhysics.Radius * 2.0f),
                                   material);

                lastPos[i] = Table.Balls[i].Position;
            }

        }   // BuildBalls()


        // One halo per object ball, shown around the current player's remaining targets.
        private void BuildGlows()
        {
            glowMaterial = new Material(Resources.Load<Shader>("BallGlow"));

            for (int i = 1; i < glows.Length; i++)
            {
                Transform glow = Shape(PrimitiveType.Quad, $"Glow {i}", Vector3.zero, Vector3.one * GlowSize, glowMaterial);
                glows[i]       = glow.GetComponent<Renderer>();
                glows[i].shadowCastingMode = ShadowCastingMode.Off;
                glows[i].enabled           = false;
            }

        }   // BuildGlows()


        private void BuildHud()
        {
            var textures = new Texture2D[views.Length];

            for (int i = 0; i < views.Length; i++)
            {
                textures[i] = (Texture2D)views[i].GetComponent<Renderer>().sharedMaterial.GetTexture("_BaseMap");
            }

            hud = new PoolHud(transform, textures, theme);

        }   // BuildHud()


        private void BuildTable()
      {
            const float length = PoolPhysics.HalfLength;
            const float width  = PoolPhysics.HalfWidth;

            Material hole = NewMaterial(Color.clear, 0f);
            Material felt = NewMaterial(new Color(0.04f, 0.38f, 0.22f), 0.05f);
            Material wood = NewMaterial(new Color(0.28f, 0.13f, 0.06f), 0.40f);

            Shape(PrimitiveType.Cube, 
                  "Felt",
                  new Vector3(0.0f, -0.25f, 0.0f),
                  new Vector3(2.0f * length, 0.5f, 2.0f * width),
                  felt);

            foreach (float z in new[] { -width - 0.7f, width + 0.7f })
            {
                Shape(PrimitiveType.Cube,
                      "Rail",
                      new Vector3(0.0f, 0.0f, z),
                      new Vector3(2.0f * length + 2.8f, 0.8f, 1.4f),
                      wood);
            }

            foreach (float x in new[] { -length - 0.7f, length + 0.7f })
            {
                Shape(PrimitiveType.Cube,
                      "Rail",
                      new Vector3(x, 0.0f, 0.0f),
                      new Vector3(1.4f, 0.8f, 2.0f * width),
                      wood);
            }

            for (int i = 0; i < PoolPhysics.Pockets.Length; i++)
            {
                float size = 2.0f * ((i == 1 || i == 4)
                           ? PoolPhysics.SideCapture 
                           : PoolPhysics.CornerCapture);

                Shape(PrimitiveType.Cylinder,
                      "Pocket",
                      ToWorld(PoolPhysics.Pockets[i], 0.21f),
                      new Vector3(size, 0.2f, size),
                      hole);
            }

        }   // BuildTable()


        // Camera position at the given heading from which all four outer rail corners are on screen.
        private void FitTable(float yaw, out Vector3 position, out Vector3 look)
        {
            const float x = PoolPhysics.HalfLength + 1.4f;
            const float z = PoolPhysics.HalfWidth  + 1.4f;

            Quaternion rotation = Quaternion.Euler(TablePitch, yaw, 0.0f);
            Quaternion toCamera = Quaternion.Inverse(rotation);
            float      tanY     = Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad) * FitMargin;
            float      tanX     = tanY * cam.aspect;
            float      distance = 0.0f;

            for (int i = 0; i < 4; i++)
            {
                Vector3 corner = toCamera * new Vector3((i & 1) == 0 ? -x : x, 0.4f, (i & 2) == 0 ? -z : z);

                distance = Mathf.Max(distance,
                                     Mathf.Abs(corner.x) / tanX - corner.z,
                                     Mathf.Abs(corner.y) / tanY - corner.z);
            }

            position = rotation * Vector3.back * distance;
            look     = Vector3.zero;

        }   // FitTable()


        private void FixedUpdate()
        {
            if (!playing || !shotRunning)
            {
                return;
            }

            int pottedBefore = Table.PottedThisShot.Count;

            Table.Step(Time.fixedDeltaTime * GameSettings.Get(Setting.BallSpeed));

            Audio.Click  (Table.BallImpact);
            Audio.Cushion(Table.CushionImpact);

            if (Table.PottedThisShot.Count > pottedBefore)
            {
                Audio.Pocket();
            }

            if (Table.Moving)
            {
                return;
            }

            shotRunning = false;
            Rules.Resolve(Table);

        }   // FixedUpdate()


        private void LateUpdate()
        {
            cam.orthographic = topView;

            bool overview = (Rules.BallInHand) || (Rules.Winner >= 0);

            // Counts up while aiming, easing the camera back behind the cue ball after a shot or placement.
            settle = (topView || overview || shotRunning)
                   ? 0.0f
                   : Mathf.Min(1.0f, settle + Time.deltaTime);

            if (topView)
            {
                // Sized and shifted down to leave room for the player panels.
                cam.orthographicSize = Mathf.Max(10.0f, 16.0f / cam.aspect);
                cam.transform.SetPositionAndRotation(new Vector3(0.0f, 30.0f, 1.3f), Quaternion.Euler(90f, 0f, 0f));

                return;
            }

            Vector3 look;
            Vector3 forward = ToWorld(AimDirection, 0.0f);
            Vector3 target;
            float   rate;

            if (overview)
            {
                // Fixed view while placing the cue ball, so the camera never chases it.
                FitTable(0.0f, out target, out look);
                rate = 3.0f;
            }
            else if (shotRunning)
            {
                // Keep the shot heading and pull back until the whole table is in sight.
                FitTable(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, out target, out look);
                rate = 1.5f;
            }
            else
            {
                Vector3 focus = ToWorld(Table.Balls[0].Position);
                look          = focus + forward * 3.0f;
                rate          = Mathf.Lerp(2.5f, 12.0f, settle);
                target        = focus - forward * 9.0f + Vector3.up * 4.5f;
            }

            float blend = 1f - Mathf.Exp(-rate * Time.deltaTime);

            cam.fieldOfView        = FieldOfView;
            cam.transform.position = Vector3   .Lerp (cam.transform.position, target, blend);
            cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(look - cam.transform.position), blend);

        }   // LateUpdate()


        private bool MouseOnTable(out Vector2 point)
        {
            Ray     ray   = cam.ScreenPointToRay(Input.mousePosition);
            Plane   plane = new(Vector3.up, new Vector3(0.0f, PoolPhysics.Radius, 0.0f));
            bool    hit   = plane.Raycast(ray, out float distance);
            Vector3 world = ray.GetPoint(distance);
            point         = new Vector2(world.x, world.z);

            return hit;

        }   // MouseOnTable()


        private LineRenderer NewGuide(string name, Color color)
        {
            LineRenderer line      = new GameObject(name).AddComponent<LineRenderer>();
            line.positionCount     = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.sharedMaterial    = NewMaterial(color, 0.0f);
            line.widthMultiplier   = 0.05f;
            line.transform.SetParent(transform);

            return line;

        }   // NewGuide()


        private Material NewMaterial(Color color, float smoothness)
        {
            Material material = new(baseMaterial);

            material.SetColor("_BaseColor",  color);
            material.SetFloat("_Smoothness", smoothness);

            return material;

        }   // NewMaterial()


        private void PlaceCueBall()
        {
            if (topView)
            {
                if (!MouseOnTable(out Vector2 point))
                {
                    return;
                }

                placeTarget = point;
            }
            else
            {
                // Relative movement: the camera is fixed, so mouse right is +X and mouse up is +Z.
                float speed = (Input.GetKey(KeyCode.LeftShift))
                            ? PlaceSensitivity * 0.2f
                            : PlaceSensitivity;

                const float x = PoolPhysics.HalfLength - PoolPhysics.Radius;
                const float y = PoolPhysics.HalfWidth  - PoolPhysics.Radius;

                placeTarget  += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * speed;
                placeTarget.x = Mathf.Clamp(placeTarget.x, -x, x);
                placeTarget.y = Mathf.Clamp(placeTarget.y, -y, y);
            }

            if (!Table.IsFree(placeTarget, 0))
            {
                return;
            }

            Table.Place(0, placeTarget);

            if (Input.GetMouseButtonDown(0) && !PointerOverHud)
            {
                Rules.BallInHand = false;
            }

        }   // PlaceCueBall()


        // Only the top view has a free cursor that can be over a HUD button.
        private bool PointerOverHud => topView
                                    && UnityEngine.EventSystems.EventSystem.current != null
                                    && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();


        private void Restart()
        {
            aimAngle    = 0.0f;
            charging    = false;
            power       = 0.0f;
            shotRunning = false;
            wasPlacing  = false;
            Rules       = new PoolRules(currentBreaker);

            Table.Rack();

        }   // Restart()


        private Transform Shape(PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name       = name;

            Destroy(go.GetComponent<Collider>());

            go.transform.SetParent(transform);
            go.transform.localScale = scale;
            go.transform.position   = position;
            go.GetComponent<Renderer>().sharedMaterial = material;

            return go.transform;

        }   // Shape()


        private void SyncBalls()
        {
            for (int i = 0; i < views.Length; i++)
            {
                Ball ball = Table.Balls[i];

                if (views[i].gameObject.activeSelf == ball.Potted)
                {
                    views[i].gameObject.SetActive(!ball.Potted);
                }

                Vector2 delta     = ball.Position - lastPos[i];
                lastPos[i]        = ball.Position;
                views[i].position = ToWorld(ball.Position);
                float distance    = delta.magnitude;

                if (distance > 0.0001f && distance < 2.0f)
                {
                    views[i].Rotate(Vector3.Cross(Vector3.up,
                                    ToWorld(delta, 0.0f)),
                                    distance / PoolPhysics.Radius * Mathf.Rad2Deg,
                                    Space.World);
                }
            }

        }   // SyncBalls()


        private static Vector3 ToWorld(Vector2 p, float height = PoolPhysics.Radius) => new(p.x, height, p.y);


        // Draws a ball's path, rebounding off cushions. Returns the ball it strikes, or -1.
        private int Trace(LineRenderer line, Vector2 point, Vector2 dir, int skip, out Vector2 end)
        {
            const float x = PoolPhysics.HalfLength - PoolPhysics.Radius;
            const float y = PoolPhysics.HalfWidth  - PoolPhysics.Radius;

            line.positionCount = 1;
            line.SetPosition(0, ToWorld(point));

            int hit = -1;

            int bounces = Mathf.RoundToInt(GameSettings.Get(Setting.AimBounces));

            for (int bounce = 0; bounce <= bounces; bounce++)
            {
                // Balls in the skip mask are ignored, as they will have moved.
                float length = Travel(point, dir, skip, out hit);
                bool  potted = false;

                for (int i = 0; i < PoolPhysics.Pockets.Length; i++)
                {
                    float capture = (i == 1 || i == 4)
                                  ? PoolPhysics.SideCapture
                                  : PoolPhysics.CornerCapture;

                    Vector2 to     = PoolPhysics.Pockets[i] - point;
                    float   along  = Vector2.Dot(to, dir);
                    float   square = capture * capture - (to.sqrMagnitude - along * along);

                    if (along > 0.0f && square > 0.0f && along - Mathf.Sqrt(square) < length)
                    {
                        hit    = -1;
                        length = Mathf.Max(0.0f, along - Mathf.Sqrt(square));
                        potted = true;
                    }
                }

                point += dir * length;

                line.positionCount++;
                line.SetPosition(line.positionCount - 1, ToWorld(point));

                if (potted || hit >= 0)
                {
                    break;
                }

                // Same rebound as the simulation: the cushion takes some speed off the reversed axis.
                if (Mathf.Abs(point.x) >= x - 0.001f && dir.x * point.x > 0.0f)
                {
                    dir.x *= -Table.CushionBounce;
                }

                if (Mathf.Abs(point.y) >= y - 0.001f && dir.y * point.y > 0.0f)
                {
                    dir.y *= -Table.CushionBounce;
                }

                dir.Normalize();
            }

            end = point;

            return hit;

        }   // Trace()


        // Distance a ball centre can travel before touching a cushion or another ball (hit = -1 for none).
        private float Travel(Vector2 origin, Vector2 dir, int skip, out int hit)
        {
            float length = 40.0f;
            hit          = -1;

            if (Mathf.Abs(dir.x) > 0.0001f)
            {
                length = Mathf.Min(length, (Mathf.Sign(dir.x) * (PoolPhysics.HalfLength - PoolPhysics.Radius) - origin.x) / dir.x);
            }

            if (Mathf.Abs(dir.y) > 0.0001f)
            {
                length = Mathf.Min(length, (Mathf.Sign(dir.y) * (PoolPhysics.HalfWidth - PoolPhysics.Radius) - origin.y) / dir.y);
            }

            for (int i = 0; i < Table.Balls.Length; i++)
            {
                Ball ball = Table.Balls[i];

                if (ball.Potted || (skip & (1 << i)) != 0)
                {
                    continue;
                }

                Vector2 to     = ball.Position - origin;
                float   along  = Vector2.Dot(to, dir);
                float   square = 4f * PoolPhysics.Radius * PoolPhysics.Radius - (to.sqrMagnitude - along * along);

                if (along > 0f && square > 0f && along - Mathf.Sqrt(square) < length)
                {
                    length = along - Mathf.Sqrt(square);
                    hit    = i;
                }
            }

            return Mathf.Max(0f, length);

        }   // Travel()


        private void Update()
        {
            if (!playing)
            {
                SyncBalls();
                UpdateAimAids(false);
                UpdateGlows();

                hud.Refresh(Rules, Table, aimBall, shotRunning, power, Rules.RacksWon[0], Rules.RacksWon[1], Mathf.RoundToInt(GameSettings.Get(Setting.RacksToWin)));

                return;
            }

            if (Input.GetKeyDown(KeyCode.R) && Rules.Winner < 0)
            {
                Restart();
            }

            if (Input.GetKeyDown(KeyCode.Tab) || Input.GetMouseButtonDown(1))
            {
                topView = !topView;
            }

            bool placing = (Rules.BallInHand) && (Rules.Winner < 0);
            bool aiming  = (!shotRunning) && (!placing) && (Rules.Winner < 0);

            // Stays locked in 3D view so that relocking never causes a mouse jump.
            Cursor.lockState = (topView)
                             ? CursorLockMode.None
                             : CursorLockMode.Locked;

            if (placing && !wasPlacing)
            {
                placeTarget = Table.Balls[0].Position;
            }

            wasPlacing = placing;

            if (placing)
            {
                PlaceCueBall();
            }
            else if (aiming)
            {
                Aim();
            }
            else
            {
                charging = false;
                power    = 0f;
            }

            SyncBalls();
            UpdateAimAids(aiming);
            UpdateGlows();

            hud.Refresh(Rules, Table, aimBall, shotRunning, power, Rules.RacksWon[0], Rules.RacksWon[1], Mathf.RoundToInt(GameSettings.Get(Setting.RacksToWin)));

        }   // Update()


        private void UpdateAimAids(bool aiming)
        {
            aimBall             = -1;
            guide.enabled       = aiming && GameSettings.IsOn(Setting.AimLine);
            targetGuide.enabled = false;

            foreach (LineRenderer line in chainGuides)
            {
                line.enabled = false;
            }

            cue.gameObject.SetActive(aiming);

            if (!aiming)
            {
                return;
            }

            Vector2 origin = Table.Balls[0].Position;
            Vector2 dir    = AimDirection;
            int     moved  = 1;    // One bit per ball already set in motion, starting with the cue ball.
            int     hit    = Trace(guide, origin, dir, moved, out Vector2 contact);

            if (hit >= 0)
            {
                aimBall = hit;
            }

            // Follow the chain: the target ball, then each ball it goes on to strike.
            for (int link = 0; hit >= 0 && link <= ChainLength && GameSettings.IsOn(Setting.TargetLine); link++)
            {
                // A struck ball leaves along the line joining the two centres at contact.
                Vector2      start = Table.Balls[hit].Position;
                LineRenderer line  = (link == 0) ? targetGuide : chainGuides[link - 1];

                moved       |= 1 << hit;
                line.enabled = true;

                if (link > 0)
                {
                    // Each link is thinner, so the order of the hits is easy to read.
                    line.widthMultiplier = targetGuide.widthMultiplier * (1f - 0.2f * link);
                }

                hit = Trace(line, start, (start - contact).normalized, moved, out contact);
            }

            Vector3 forward = ToWorld(dir, 0f);

            cue.SetPositionAndRotation(ToWorld(origin) - forward * (0.5f + power * 3f) + Vector3.up * 0.15f,
                                       Quaternion.LookRotation(forward) * Quaternion.Euler(4f, 0f, 0f));

        }   // UpdateAimAids()


        private void UpdateGlows()
        {
            int  player  = Rules.Current;
            int  group   = Rules.Group(player);
            bool onEight = (group != 0) && (Rules.Remaining(Table, player) == 0);

            // Fades with the pull on the cue, goes out after release, and returns when the balls stop.
            if (shotRunning)
            {
                glowFade = Mathf.MoveTowards(glowFade, 0f, Time.deltaTime / GlowFadeOut);
            }
            else if (charging)
            {
                glowFade = Mathf.Lerp(1f, GlowAtFullPull, power);
            }
            else
            {
                glowFade = Mathf.MoveTowards(glowFade, 1f, Time.deltaTime * 3f);
            }

            Color colour = PoolHud.PlayerColors[player];
            colour.a     = glowFade;
            glowMaterial.SetColor("_Color", colour);

            for (int i = 1; i < glows.Length; i++)
            {
                Ball ball   = Table.Balls[i];
                bool target = (onEight)
                            ? i == 8
                            : group != 0 && PoolRules.GroupOf(i) == group;

                glows[i].enabled = target && !ball.Potted && (Rules.Winner < 0) && GameSettings.IsOn(Setting.TargetRings);

                if (glows[i].enabled)
                {
                    glows[i].transform.position = ToWorld(ball.Position);
                }
            }

        }   // UpdateGlows()


    }   // class PoolGame

}   // namespace Assets.Scenes.Billiards.Editor
