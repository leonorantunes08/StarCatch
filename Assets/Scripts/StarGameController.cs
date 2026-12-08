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
        PlayerController player;

        readonly List<GameObject> starViews = new List<GameObject>();
        Text scoreText;
        Sprite starSprite;

        void Awake()
        {
            spawner = new StarSpawner();
            player = FindObjectOfType<PlayerController>();
            BuildScoreText();
            starSprite = MakeStarSprite();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            spawner.Step(dt);

            if (player != null)
            {
                spawner.CheckCatches(player.transform.position);
            }

            UpdateScoreText();
            SyncStarViews();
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
    }
}
