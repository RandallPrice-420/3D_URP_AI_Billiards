using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace Assets.Scenes.Billiards.Scripts
{
    // Win screen effects, drawn with textures made in code.
    internal static class UiArt
    {
        private static Texture2D coin;
        private static Texture2D dot;
        private static Texture2D glint;


        public static Texture2D Coin  => coin  != null ? coin  : coin  = Draw(128, CoinPixel);
        public static Texture2D Dot   => dot   != null ? dot   : dot   = Draw(32, DotPixel);
        public static Texture2D Glint => glint != null ? glint : glint = Draw(64, GlintPixel);


        private static Texture2D Draw(int size, System.Func<float, float, Color> pixel)
        {
            var texture = new Texture2D(size, size) { wrapMode = TextureWrapMode.Clamp };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    texture.SetPixel(x, y, pixel((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f));
                }
            }

            texture.Apply();

            return texture;

        }   // Draw()


        private static Color CoinPixel(float x, float y)
        {
            float r     = Mathf.Sqrt(x * x + y * y);
            float light = 0.5f + 0.5f * (y - x) * 0.7f;
            Color gold  = Color.Lerp(new Color(0.72f, 0.42f, 0.02f), new Color(1f, 0.9f, 0.35f), light);

            // A raised rim, a groove and a five-point star.
            float angle = Mathf.Repeat(Mathf.Atan2(x, y), Mathf.PI * 0.4f) - Mathf.PI * 0.2f;
            float star  = Mathf.Lerp(0.52f, 0.22f, 1f - Mathf.Abs(angle) / (Mathf.PI * 0.2f));

            if (r > 0.84f)      gold = Color.Lerp(gold, Color.white, 0.25f * light);
            else if (r > 0.72f) gold *= 0.72f;
            else if (r < star)  gold = Color.Lerp(gold, new Color(1f, 0.97f, 0.7f), 0.7f);

            gold.a = Mathf.Clamp01((0.98f - r) * 40f);

            return gold;

        }   // CoinPixel()


        private static Color GlintPixel(float x, float y)
        {
            float rays = Mathf.Max(0f, 1f - Mathf.Abs(x * y) * 60f) * Mathf.Max(0f, 1f - Mathf.Sqrt(x * x + y * y));

            return new Color(1f, 1f, 0.9f, rays);

        }   // GlintPixel()


        private static Color DotPixel(float x, float y) =>
            new(1f, 1f, 1f, Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y)) * 1.6f);


        public static RawImage NewImage(Transform parent, Texture2D texture, float size)
        {
            var image = new GameObject("Effect", typeof(RawImage)).GetComponent<RawImage>();

            image.raycastTarget = false;
            image.texture       = texture;
            image.transform.SetParent(parent, false);
            image.rectTransform.sizeDelta = new Vector2(size, size);

            return image;

        }   // NewImage()


    }   // class UiArt



    // A shower of spinning, glinting coins, with the winner's award popping in and counting up.
    public sealed class UiCoins : MonoBehaviour
    {
        public Text      counter;      // Counts up to the award.
        public Transform rowParent;    // Optional: where one coin per award coin is lined up.
        public PoolAudio sound;
        public int       award;
        public float     rowY;
        public int       shower = 40;
        public float     minimumSeconds = 3f;
        public bool      alreadyShown;    // Show the result at rest, with no falling coins or sound.

        private sealed class Coin
        {
            public RectTransform Body;
            public RawImage      Glint;
            public float         Phase;
            public Vector2       Speed;
        }

        private readonly List<Coin> falling = new();
        private readonly List<Coin> row     = new();

        // The coins stop once every award coin has been shown, but never sooner than the minimum.
        private float Lifetime => Mathf.Max(minimumSeconds, 0.6f + award / PerSecond);

        // Quick enough that even 100 coins take about two seconds.
        private float PerSecond => Mathf.Max(6f, award / 2f);

        private int   counted = -1;
        private float nextChink;
        private float time;



        private Coin NewCoin(Transform parent, float size)
        {
            RawImage body  = UiArt.NewImage(parent, UiArt.Coin, size);
            RawImage glint = UiArt.NewImage(body.transform, UiArt.Glint, size * 1.3f);

            glint.rectTransform.anchoredPosition = new Vector2(size * 0.22f, size * 0.22f);

            return new Coin { Body = body.rectTransform, Glint = glint, Phase = Random.value * 10f };

        }   // NewCoin()


        private void Start()
        {
            if (alreadyShown)
            {
                ShowAward();

                return;
            }

            for (int i = 0; i < shower; i++)
            {
                Coin coin                  = NewCoin(transform, Random.Range(34f, 70f));
                coin.Body.anchoredPosition = new Vector2(Random.Range(-950f, 950f), Random.Range(580f,  1700f));
                coin.Speed                 = new Vector2(Random.Range( -30f,  30f), Random.Range(-520f, -280f));
                falling.Add(coin);
            }

        }   // Start()


        // The finished state: the total, and the lined-up coins standing still.
        private void ShowAward()
        {
            counter.text = $"+{award}  COINS";

            for (int i = 0; rowParent != null && i < award; i++)
            {
                AddRowCoin();
            }

            Finish();

        }   // ShowAward()


        private void AddRowCoin()
        {
            Coin coin                  = NewCoin(rowParent, 46f);
            coin.Body.anchoredPosition = new Vector2((row.Count - (award - 1) * 0.5f) * 54f, rowY);
            row.Add(coin);

        }   // AddRowCoin()


        private void Update()
        {
            time += Time.unscaledDeltaTime;

            // The shower fades out over its last second.
            float opacity = Mathf.Clamp01(Lifetime - time);

            foreach (Coin coin in falling)
            {
                coin.Body.anchoredPosition += coin.Speed * Time.unscaledDeltaTime;

                if (coin.Body.anchoredPosition.y < -580f)
                {
                    coin.Body.anchoredPosition = new Vector2(Random.Range(-950f, 950f), Random.Range(580f, 900f));
                }

                Shimmer(coin, 1f);

                coin.Body.GetComponent<RawImage>().color = new Color(1f, 1f, 1f, opacity);
                coin.Glint.color *= new Color(1f, 1f, 1f, opacity);
            }

            CountUp();

            if (time >= Lifetime)
            {
                Finish();

                return;
            }

            // Loose jingling while the first coins come down.
            if (time < 3f && time > nextChink)
            {
                sound.Coin(0.35f);
                nextChink = time + Random.Range(0.08f, 0.22f);
            }

        }   // Update()


        // Removes the shower, rests the award coins face on, and stops animating.
        private void Finish()
        {
            foreach (Coin coin in falling)
            {
                Destroy(coin.Body.gameObject);
            }

            foreach (Coin coin in row)
            {
                coin.Body.localScale = Vector3.one;
                coin.Glint.enabled   = false;
            }

            falling.Clear();
            counter.transform.localScale = Vector3.one;
            enabled = false;

        }   // Finish()


        private void CountUp()
        {
            int   value     = Mathf.Min(award, Mathf.FloorToInt(Mathf.Max(0f, time - 0.5f) * PerSecond));

            if (value != counted)
            {
                if (value > 0)
                {
                    sound.Coin(0.8f);

                    if (rowParent != null && row.Count < value)
                    {
                        AddRowCoin();
                    }
                }

                counted      = value;
                counter.text = $"+{value}  COINS";
            }

            counter.transform.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(time * 7f));

            foreach (Coin coin in row)
            {
                Shimmer(coin, 0.6f);
            }

        }   // CountUp()


        private void Shimmer(Coin coin, float spin)
        {
            float angle = time * 4f * spin + coin.Phase;

            coin.Body.localScale = new Vector3(Mathf.Max(0.12f, Mathf.Abs(Mathf.Cos(angle))), 1f, 1f);
            coin.Glint.color     = new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Max(0f, Mathf.Sin(angle * 1.7f)), 6f));

        }   // Shimmer()


    }   // class UiCoins



    // Rockets that climb and burst into falling sparks.
    public sealed class UiFireworks : MonoBehaviour
    {
        private const float Duration = 8.5f;    // The last sparks are gone by about 10 seconds.
        private const int   Sparks   = 56;

        public PoolAudio sound;

        private sealed class Spark
        {
            public float    Age;
            public Color    Colour;
            public RawImage Image;
            public float    Life;
            public bool     Rocket;
            public Vector2  Speed;
        }

        private readonly List<Spark>  live = new();
        private readonly Stack<Spark> pool = new();

        private float nextLaunch = 0.3f;
        private float time;



        private void Burst(Vector2 centre, Color colour)
        {
            Color second = Color.HSVToRGB(Random.value, 0.6f, 1f);

            for (int i = 0; i < Sparks; i++)
            {
                float   angle = i * Mathf.PI * 2f / Sparks;
                bool    inner = i % 3 == 0;
                Vector2 dir   = new(Mathf.Cos(angle), Mathf.Sin(angle));

                Emit(centre,
                     dir * Random.Range((inner) ? 120f : 300f,
                                        (inner) ? 220f : 430f),
                     (inner) ? second : colour,
                     Random.Range( 1f, 1.7f),
                     Random.Range(12f, 22f));
            }

            sound.Boom();

        }   // Burst()


        private Spark Emit(Vector2 position, Vector2 speed, Color colour, float life, float size)
        {
            Spark spark = (pool.Count > 0) ? pool.Pop() : new Spark { Image = UiArt.NewImage(transform, UiArt.Dot, size) };

            spark.Age    = 0f;
            spark.Colour = colour;
            spark.Life   = life;
            spark.Rocket = false;
            spark.Speed  = speed;

            spark.Image.color                          = colour;
            spark.Image.enabled                        = true;
            spark.Image.rectTransform.anchoredPosition = position;
            spark.Image.rectTransform.sizeDelta        = new Vector2(size, size);
            live.Add(spark);

            return spark;

        }   // Emit()


        private void Update()
        {
            float delta = Time.unscaledDeltaTime;
            time       += delta;

            if (time < Duration && time > nextLaunch)
            {
                nextLaunch = time + Random.Range(0.35f, 0.8f);

                Emit(new Vector2(Random.Range(-750f, 750f), -560f), 
                     new Vector2(0f, Random.Range(900f, 1150f)),
                     Color.HSVToRGB(Random.value, 0.85f, 1f),
                     Random.Range(0.7f, 0.9f), 20f).Rocket = true;

                sound.Launch();
            }

            for (int i = live.Count - 1; i >= 0; i--)
            {
                Spark         spark = live[i];
                RectTransform rect  = spark.Image.rectTransform;

                spark.Age             += delta;
                spark.Speed.y         -= (spark.Rocket ? 300f : 220f)           * delta;
                spark.Speed           *=  spark.Rocket ?   1f : Mathf.Exp(-1.4f * delta);
                rect.anchoredPosition +=  spark.Speed * delta;

                float twinkle    = spark.Rocket ? 1f : 0.7f + 0.3f * Mathf.Sin(spark.Age * 40f + i);
                Color colour     = spark.Colour;
                colour.a         = spark.Rocket ? 1f : (1f - spark.Age / spark.Life) * twinkle;
                spark.Image.color = colour;

                if (spark.Age < spark.Life)
                {
                    continue;
                }

                spark.Image.enabled = false;
                live.RemoveAt(i);
                pool.Push(spark);

                if (spark.Rocket)
                {
                    Burst(rect.anchoredPosition, spark.Colour);
                }
            }

        }   // Update()


    }   // class UiFireworks

}   // namespace Assets.Scenes.Billiards.Scripts
