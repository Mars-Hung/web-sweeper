using Silkspan.Game;
using Silkspan.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Silkspan.UI
{
    public sealed class GameplayHud : MonoBehaviour
    {
        GameSession _session;
        Text _title;
        Text _timer;
        Text _score;
        Text _detail;
        Text _message;
        Text _hint;
        Image _cleanFill;
        Image _fuelFill;
        GameObject _pausePanel;
        GameObject _resultsPanel;
        Text _resultsTitle;
        Text _resultsBody;

        public void Bind(GameSession session)
        {
            _session = session;
            UiFactory.EnsureEventSystem();
            Build();
        }

        void Update()
        {
            if (_session == null || _session.Level == null)
            {
                return;
            }

            DistrictLevelLabel();
            _timer.text = Clock(_session.TimeRemaining);
            _timer.color = _session.TimeRemaining < 15f ? new Color(1f, 0.45f, 0.35f, 1f) : UiFactory.Paper;
            _score.text = "Pay " + _session.Score;
            float target = _session.Level.cleanTargetPercent;
            _detail.text = "Clean " + Mathf.RoundToInt(_session.CleanPercent) + "%  /  " + Mathf.RoundToInt(target)
                + "%     Strands " + _session.StrandsRemaining
                + "     Freed " + _session.TrappedFreed + "/" + _session.TrappedTotal;
            UiFactory.SetBar(_cleanFill, target <= 0.01f ? 1f : _session.CleanPercent / target);
            _cleanFill.color = _session.QuotaMet ? new Color(0.45f, 0.85f, 0.55f, 1f) : UiFactory.Amber;

            SweeperFuel();
            _message.text = Message();
            bool paused = _session.Phase == ShiftPhase.Paused;
            bool finished = _session.Phase == ShiftPhase.Won || _session.Phase == ShiftPhase.Lost;
            _pausePanel.SetActive(paused);
            _resultsPanel.SetActive(finished);
            if (finished)
            {
                FillResults();
            }
        }

        void DistrictLevelLabel()
        {
            _title.text = _session.Level.districtName + "  —  " + _session.Level.displayName;
        }

        void SweeperFuel()
        {
            SweeperController sweeper = FindAnyObjectByType<SweeperController>();
            float fuel = sweeper != null ? sweeper.FuelFraction : 0f;
            UiFactory.SetBar(_fuelFill, fuel);
            _hint.text = sweeper != null && sweeper.IsHovering
                ? "Compressor hover"
                : "A/D move    Space jump    Shift hover    Mouse aim    Hold LMB solvent    RMB span hook";
        }

        string Message()
        {
            if (_session.Phase == ShiftPhase.Playing && Time.unscaledTime < _session.LiftHintUntil)
            {
                return "Quota not met. Keep cutting.";
            }

            if (_session.Phase == ShiftPhase.Playing && _session.QuotaMet)
            {
                return "Quota met. Reach the service lift.";
            }

            if (_session.StrandsRemaining > 0 && _session.StrandsRemaining <= 8 && _session.Phase == ShiftPhase.Playing)
            {
                return "Last strands are marked.";
            }

            return _session.Level.MoodLabel;
        }

        void FillResults()
        {
            if (_session.Succeeded)
            {
                _resultsTitle.text = "Shift complete";
                _resultsBody.text = _session.Level.displayName
                    + "\nStars " + _session.Stars + " / 3"
                    + "\nPay " + _session.Score
                    + "\nClean " + Mathf.RoundToInt(_session.CleanPercent) + "%"
                    + "\nFreed " + _session.TrappedFreed + "/" + _session.TrappedTotal
                    + "\nTime left " + Clock(_session.TimeRemaining);
            }
            else
            {
                _resultsTitle.text = "Shift failed";
                _resultsBody.text = "The clock ran out with silk still blocking the street."
                    + "\nClean " + Mathf.RoundToInt(_session.CleanPercent) + "%  /  "
                    + Mathf.RoundToInt(_session.Level.cleanTargetPercent) + "%"
                    + "\nPay " + _session.Score;
            }
        }

        void Build()
        {
            Canvas canvas = UiFactory.CreateCanvas("HUD");
            Image top = UiFactory.CreatePanel(canvas.transform, new Color(0.05f, 0.06f, 0.09f, 0.72f));
            UiFactory.Stretch(top.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -108f), new Vector2(0f, 0f));

            _title = UiFactory.CreateText(top.transform, "", 28, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleLeft);
            UiFactory.Stretch(_title.rectTransform, new Vector2(0f, 0.45f), new Vector2(0.46f, 1f), new Vector2(28f, 0f), new Vector2(-8f, -8f));

            _timer = UiFactory.CreateText(top.transform, "", 40, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleCenter);
            UiFactory.Stretch(_timer.rectTransform, new Vector2(0.4f, 0.42f), new Vector2(0.6f, 1f), Vector2.zero, new Vector2(0f, -6f));

            _score = UiFactory.CreateText(top.transform, "", 28, FontStyle.Bold, UiFactory.Amber, TextAnchor.MiddleRight);
            UiFactory.Stretch(_score.rectTransform, new Vector2(0.62f, 0.45f), new Vector2(1f, 1f), new Vector2(8f, 0f), new Vector2(-28f, -8f));

            _detail = UiFactory.CreateText(top.transform, "", 22, FontStyle.Normal, UiFactory.Paper, TextAnchor.MiddleLeft);
            UiFactory.Stretch(_detail.rectTransform, new Vector2(0f, 0f), new Vector2(0.72f, 0.48f), new Vector2(28f, 6f), new Vector2(0f, 0f));

            Image cleanBar = UiFactory.CreateBar(top.transform, UiFactory.Amber, out _cleanFill);
            UiFactory.Place(cleanBar.rectTransform, new Vector2(1f, 0f), new Vector2(280f, 16f), new Vector2(-168f, 28f));

            Image fuelBar = UiFactory.CreateBar(canvas.transform, new Color(0.4f, 0.85f, 0.8f, 1f), out _fuelFill);
            UiFactory.Place(fuelBar.rectTransform, new Vector2(0f, 0f), new Vector2(220f, 14f), new Vector2(140f, 64f));
            Text fuelLabel = UiFactory.CreateText(canvas.transform, "Hover", 18, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleLeft);
            UiFactory.Place(fuelLabel.rectTransform, new Vector2(0f, 0f), new Vector2(80f, 24f), new Vector2(56f, 64f));

            _hint = UiFactory.CreateText(canvas.transform, "", 18, FontStyle.Normal, new Color(1f, 1f, 1f, 0.82f), TextAnchor.MiddleCenter);
            UiFactory.Stretch(_hint.rectTransform, new Vector2(0.15f, 0f), new Vector2(0.85f, 0f), new Vector2(0f, 16f), new Vector2(0f, 48f));

            _message = UiFactory.CreateText(canvas.transform, "", 30, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleCenter);
            UiFactory.Place(_message.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(900f, 48f), new Vector2(0f, 220f));

            _pausePanel = BuildPause(canvas.transform);
            _resultsPanel = BuildResults(canvas.transform);
            _pausePanel.SetActive(false);
            _resultsPanel.SetActive(false);
        }

        GameObject BuildPause(Transform parent)
        {
            Image panel = UiFactory.CreatePanel(parent, UiFactory.Ink);
            UiFactory.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(520f, 360f), Vector2.zero);
            Text title = UiFactory.CreateText(panel.transform, "Paused", 40, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleCenter);
            UiFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(400f, 60f), new Vector2(0f, -50f));
            Button resume = UiFactory.CreateButton(panel.transform, "Resume", () => _session.TogglePause());
            UiFactory.Place(resume.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(280f, 58f), new Vector2(0f, 30f));
            Button retry = UiFactory.CreateButton(panel.transform, "Retry shift", () => _session.Retry());
            UiFactory.Place(retry.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(280f, 58f), new Vector2(0f, -40f));
            Button select = UiFactory.CreateButton(panel.transform, "Level select", () => _session.ExitToSelect());
            UiFactory.Place(select.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(280f, 58f), new Vector2(0f, -110f));
            return panel.gameObject;
        }

        GameObject BuildResults(Transform parent)
        {
            Image panel = UiFactory.CreatePanel(parent, UiFactory.Ink);
            UiFactory.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(640f, 520f), Vector2.zero);
            _resultsTitle = UiFactory.CreateText(panel.transform, "", 42, FontStyle.Bold, UiFactory.Amber, TextAnchor.MiddleCenter);
            UiFactory.Place(_resultsTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(560f, 70f), new Vector2(0f, -56f));
            _resultsBody = UiFactory.CreateText(panel.transform, "", 26, FontStyle.Normal, UiFactory.Paper, TextAnchor.UpperCenter);
            UiFactory.Place(_resultsBody.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(560f, 220f), new Vector2(0f, 40f));
            Button next = UiFactory.CreateButton(panel.transform, "Continue", () => _session.GoToNext());
            UiFactory.Place(next.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(280f, 54f), new Vector2(0f, 196f));
            Button retry = UiFactory.CreateButton(panel.transform, "Retry shift", () => _session.Retry());
            UiFactory.Place(retry.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(280f, 54f), new Vector2(0f, 128f));
            Button select = UiFactory.CreateButton(panel.transform, "Level select", () => _session.ExitToSelect());
            UiFactory.Place(select.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(280f, 54f), new Vector2(0f, 60f));
            return panel.gameObject;
        }

        static string Clock(float seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            int minutes = total / 60;
            int remain = total % 60;
            return minutes + ":" + remain.ToString("00");
        }
    }
}
