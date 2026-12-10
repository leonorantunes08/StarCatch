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
        Sprite playerSprite;
        Sprite starSprite;
        Sprite meteorSprite;
        Sprite heartSprite;
        Sprite backgroundSprite;

        GameObject backgroundGO;
        SpriteRenderer backgroundRenderer;

        GameState gameState;

        void Awake()
        {
            spawner = new StarSpawner();
            meteors = new MeteorSpawner();
            player = FindAnyObjectByType<PlayerController>();
            LoadSprites();
            BuildScoreText();
            BuildLivesText();
            BuildGameOverText();
            SetupPlayer();
            SetupBackground();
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



        void SyncStarViews()
        {
            var stars = spawner.Stars;

            // Ensure we have exactly one view per star.
            while (starViews.Count < stars.Count)
            {
                var view = new GameObject("Star");
                var sr = view.AddComponent<SpriteRenderer>();
                sr.sprite = starSprite;
                sr.color = Color.white;
                sr.sortingOrder = 0;
                view.transform.localScale = ViewScale(starSprite);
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

            // Heart icon beside the lives text.
            var heartGO = new GameObject("HeartIcon");
            heartGO.transform.SetParent(canvasGO.transform, false);
            var heartImage = heartGO.AddComponent<Image>();
            heartImage.sprite = heartSprite;
            heartImage.color = Color.white;
            var heartRect = heartGO.GetComponent<RectTransform>();
            heartRect.anchorMin = new Vector2(0f, 1f);
            heartRect.anchorMax = new Vector2(0f, 1f);
            heartRect.pivot = new Vector2(0f, 1f);
            heartRect.anchoredPosition = new Vector2(20f, -20f);
            // 1.5x of the previous 32x32, preserving square aspect ratio.
            heartRect.sizeDelta = new Vector2(48f, 48f);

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
            rect.anchoredPosition = new Vector2(72f, -20f);
            rect.sizeDelta = new Vector2(400f, 40f);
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
                sr.color = Color.white;
                sr.sortingOrder = 0;
                view.transform.localScale = ViewScale(meteorSprite);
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


        // Visual size: diameter equals 2 * CatchRadius/HitRadius (0.8f) so the
        // sprite visual matches the gameplay collider radius.
        private const float ViewDiameter = 1.6f;

        // Visual width of the astronaut sprite on screen (visual only; does not
        // affect CatchRadius/HitRadius gameplay radii).
        private const float PlayerViewWidth = 2.6f;

        void LoadSprites()
        {
            // Load from Resources/Art/ so the sprites work in the Editor and in
            // packaged builds (no AssetDatabase / #if UNITY_EDITOR at runtime).
            playerSprite = Resources.Load<Sprite>("Art/astronaut_v2_nobg");
            starSprite = Resources.Load<Sprite>("Art/star_v1_nobg");
            meteorSprite = Resources.Load<Sprite>("Art/meteor_v2_nobg");
            heartSprite = Resources.Load<Sprite>("Art/heart_v2_nobg");
            backgroundSprite = Resources.Load<Sprite>("Art/background_v1");
        }

        void SetupPlayer()
        {
            if (player == null) return;
            var go = player.gameObject;

            // Mesh visuals are unused by gameplay (catches/hits are pure distance
            // checks); replace them with a sprite renderer.
            var meshRenderer = go.GetComponent<MeshRenderer>();
            var meshFilter = go.GetComponent<MeshFilter>();
            var meshCollider = go.GetComponent<MeshCollider>();
            if (meshRenderer != null) Object.Destroy(meshRenderer);
            if (meshFilter != null) Object.Destroy(meshFilter);
            if (meshCollider != null) Object.Destroy(meshCollider);

            var sr = go.GetComponent<SpriteRenderer>();
            if (sr == null) sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = playerSprite;
            sr.color = Color.white;
            sr.sortingOrder = 0;

            // Astronaut is drawn larger than the gameplay radius (visual only);
            // catches/hits still use the 0.8f CatchRadius/HitRadius in Tuning.cs.
            float playerScale = PlayerViewWidth / playerSprite.bounds.size.x;
            go.transform.localScale = new Vector3(playerScale, playerScale, 1f);
        }

        void SetupBackground()
        {
            backgroundGO = GameObject.Find("Background");
            if (backgroundGO == null)
            {
                backgroundGO = new GameObject("Background");
                backgroundGO.transform.position = new Vector3(0f, 0f, 1.5f);
            }
            backgroundRenderer = backgroundGO.GetComponent<SpriteRenderer>();
            if (backgroundRenderer == null)
                backgroundRenderer = backgroundGO.AddComponent<SpriteRenderer>();
            backgroundRenderer.sprite = backgroundSprite;
            backgroundRenderer.color = Color.white;
            backgroundRenderer.sortingOrder = -10; // behind gameplay
            backgroundGO.transform.position = new Vector3(0f, 0f, 1.5f);
            ScaleBackground();
        }

        void ScaleBackground()
        {
            if (backgroundSprite == null || backgroundRenderer == null) return;
            var camera = Camera.main;
            if (camera == null || !camera.orthographic) return;
            float orthoHeight = camera.orthographicSize * 2f;
            float orthoWidth = orthoHeight * camera.aspect;
            float spriteW = backgroundSprite.bounds.size.x;
            float spriteH = backgroundSprite.bounds.size.y;
            if (spriteW <= 0f || spriteH <= 0f) return;
            float scale = Mathf.Max(orthoWidth / spriteW, orthoHeight / spriteH) * 1.05f;
            backgroundGO.transform.localScale = new Vector3(scale, scale, 1f);
        }

        Vector3 ViewScale(Sprite sprite)
        {
            if (sprite == null) return Vector3.one * 0.64f;
            float scale = ViewDiameter / sprite.bounds.size.x;
            return new Vector3(scale, scale, 1f);
        }

    }
}
