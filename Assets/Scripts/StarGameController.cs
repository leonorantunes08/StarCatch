using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    // MonoBehaviour bridge: spawns yellow square star placeholders each
    // StarSpawnInterval, steps them down each frame, checks catches against
    // the Player, and updates an on-screen Score text.
    public class StarGameController : MonoBehaviour
    {
        StarSpawner spawner;
        MeteorSpawner meteors;
        PlayerController player;

        readonly List<GameObject> starViews = new List<GameObject>();
        readonly List<GameObject> meteorViews = new List<GameObject>();
        Text scoreText;
        Text livesText;
        Text gameOverText;
        GameObject gameOverCanvas;
        Sprite starSprite;
        Sprite meteorSprite;

        GameState gameState;

        void Awake()
        {
            spawner = new StarSpawner();
            meteors = new MeteorSpawner();
            player = FindAnyObjectByType<PlayerController>();
            BuildScoreText();
            BuildLivesText();
            BuildGameOverText();
            starSprite = MakeStarSprite();
            meteorSprite = MakeMeteorSprite();
            gameState = new GameState();
        }

        void Update()
        {
            if (gameState.IsGameOver)
            {
                gameOverCanvas.SetActive(true);
                UpdateGameOverText();
                if (Input.GetKeyDown(Tuning.RestartKey))
                {
                    RestartGame();
                }
                return;
            }

            // Hide the Game Over panel when not in Game Over (at start and after restart).
            gameOverText.text = "";
            gameOverCanvas.SetActive(false);

            // Lives reached zero: enter Game Over before stepping this frame.
            if (meteors.Lives == 0)
            {
                gameState.EndRun(spawner.Score);
            }

            float dt = Time.deltaTime;
            spawner.Step(dt);
            meteors.Step(dt);

            if (player != null)
            {
                spawner.CheckCatches(player.transform.position);
                meteors.CheckHits(player.transform.position);
            }

            UpdateScoreText();
            UpdateLivesText();
            SyncStarViews();
            SyncMeteorViews();
        }

        void RestartGame()
        {
            gameState.Restart(player.Player, spawner, meteors);

            // Destroy every spawned star/meteor view so nothing falls during Game Over.
            foreach (var view in starViews)
            {
                if (view != null)
                {
                    Object.Destroy(view);
                }
            }
            starViews.Clear();

            foreach (var view in meteorViews)
            {
                if (view != null)
                {
                    Object.Destroy(view);
                }
            }
            meteorViews.Clear();
        }

        void BuildScoreText()
        {
            var canvasGO = new GameObject("ScoreCanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var textGO = new GameObject("ScoreText");
            textGO.transform.SetParent(canvasGO.transform, false);
            scoreText = textGO.AddComponent<Text>();
            scoreText.text = "Score: 0";
            scoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            scoreText.fontSize = 24;
            scoreText.alignment = TextAnchor.MiddleCenter;
            scoreText.color = Color.white;

            var rect = textGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -20f);
            rect.sizeDelta = new Vector2(400f, 40f);
        }

        Sprite MakeStarSprite()
        {
            var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var pixels = new Color[64 * 64];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        }

        void SyncStarViews()
        {
            var stars = spawner.Stars;

            // Ensure we have exactly one view per star.
            while (starViews.Count < stars.Count)
            {
                var view = new GameObject("Star");
                var sr = view.AddComponent<SpriteRenderer>();
                sr.sprite = starSprite;
                sr.color = Color.yellow;
                // ~0.64 units at the default 100 PPU.
                view.transform.localScale = Vector3.one * 0.64f;
                starViews.Add(view);
            }
            while (starViews.Count > stars.Count)
            {
                int last = starViews.Count - 1;
                if (starViews[last] != null)
                {
                    Object.Destroy(starViews[last]);
                }
                starViews.RemoveAt(last);
            }

            // Assign positions.
            for (int i = 0; i < stars.Count; i++)
            {
                starViews[i].transform.position = new Vector3(stars[i].x, stars[i].y, 0f);
            }
        }

        void UpdateScoreText()
        {
            if (scoreText != null)
            {
                scoreText.text = "Score: " + spawner.Score;
            }
        }

        void BuildLivesText()
        {
            var canvasGO = new GameObject("LivesCanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var textGO = new GameObject("LivesText");
            textGO.transform.SetParent(canvasGO.transform, false);
            livesText = textGO.AddComponent<Text>();
            livesText.text = "Lives: " + meteors.Lives;
            livesText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            livesText.fontSize = 24;
            livesText.alignment = TextAnchor.MiddleLeft;
            livesText.color = Color.white;

            var rect = textGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(20f, -20f);
            rect.sizeDelta = new Vector2(400f, 40f);
        }

        Sprite MakeMeteorSprite()
        {
            var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var pixels = new Color[64 * 64];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.red;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        }

        void SyncMeteorViews()
        {
            var ms = meteors.Meteors;

            // Ensure we have exactly one view per meteor.
            while (meteorViews.Count < ms.Count)
            {
                var view = new GameObject("Meteor");
                var sr = view.AddComponent<SpriteRenderer>();
                sr.sprite = meteorSprite;
                sr.color = Color.red;
                // ~0.64 units at the default 100 PPU.
                view.transform.localScale = Vector3.one * 0.64f;
                meteorViews.Add(view);
            }
            while (meteorViews.Count > ms.Count)
            {
                int last = meteorViews.Count - 1;
                if (meteorViews[last] != null)
                {
                    Object.Destroy(meteorViews[last]);
                }
                meteorViews.RemoveAt(last);
            }

            // Assign positions.
            for (int i = 0; i < ms.Count; i++)
            {
                meteorViews[i].transform.position = new Vector3(ms[i].x, ms[i].y, 0f);
            }
        }

        void UpdateLivesText()
        {
            if (livesText != null)
            {
                livesText.text = "Lives: " + meteors.Lives;
            }
        }

        void BuildGameOverText()
        {
            gameOverCanvas = new GameObject("GameOverCanvas");
            var canvas = gameOverCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var textGO = new GameObject("GameOverText");
            textGO.transform.SetParent(gameOverCanvas.transform, false);
            gameOverText = textGO.AddComponent<Text>();
            gameOverText.text = "";
            gameOverText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            gameOverText.fontSize = 30;
            gameOverText.alignment = TextAnchor.MiddleCenter;
            gameOverText.color = Color.white;

            var rect = textGO.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(600f, 200f);
        }

        void UpdateGameOverText()
        {
            if (gameOverText != null)
            {
                gameOverText.text = "GAME OVER\nFinal Score: " + spawner.Score +
                    "\nBest Score: " + gameState.BestScore +
                    "\nPress R to Restart";
            }
        }
    }
}
