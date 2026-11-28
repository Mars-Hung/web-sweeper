using Silkspan.Data;
using Silkspan.Web;
using Silkspan.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Silkspan.Game
{
    public enum ShiftPhase
    {
        Playing = 0,
        Paused = 1,
        Won = 2,
        Lost = 3
    }

    /// <summary>
    /// Timer, score, and the quota. The cleaner wins by reaching the service lift
    /// after enough silk is gone, or by still holding the quota when the clock hits zero.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        DistrictLevel _level;
        WebCleanupTracker _tracker;
        string _nextLevelId;
        bool _saved;

        public DistrictLevel Level => _level;

        public ShiftPhase Phase { get; private set; } = ShiftPhase.Playing;

        public float TimeRemaining { get; private set; }

        public int Score { get; private set; }

        public int Stars { get; private set; }

        public int TrappedTotal { get; private set; }

        public int TrappedFreed { get; private set; }

        public bool Succeeded { get; private set; }

        public float LiftHintUntil { get; private set; }

        public float CleanPercent => _tracker != null ? _tracker.CleanPercent : 0f;

        public int StrandsRemaining => _tracker != null ? _tracker.Remaining : 0;

        public bool QuotaMet => _level != null && CleanPercent + 0.05f >= _level.cleanTargetPercent;

        public bool AllTrappedFreed => TrappedTotal <= 0 || TrappedFreed >= TrappedTotal;

        public string NextLevelId => _nextLevelId;

        public void Configure(DistrictLevel level, WebCleanupTracker tracker, int trappedTotal, string nextLevelId)
        {
            _level = level;
            _tracker = tracker;
            TrappedTotal = trappedTotal;
            _nextLevelId = nextLevelId ?? "";
            TimeRemaining = level.timeLimitSeconds;
            Phase = ShiftPhase.Playing;
            Time.timeScale = 1f;
            if (_tracker != null)
            {
                _tracker.StrandCleared += OnStrandCleared;
            }
        }

        public void TryFinishAtLift()
        {
            if (Phase != ShiftPhase.Playing)
            {
                return;
            }

            if (!QuotaMet)
            {
                LiftHintUntil = Time.unscaledTime + 2.2f;
                return;
            }

            Complete(true);
        }

        public void PenalizeFall()
        {
            if (Phase != ShiftPhase.Playing)
            {
                return;
            }

            TimeRemaining = Mathf.Max(0f, TimeRemaining - 8f);
            Score = Mathf.Max(0, Score - 25);
        }

        public void TogglePause()
        {
            if (Phase == ShiftPhase.Playing)
            {
                Phase = ShiftPhase.Paused;
                Time.timeScale = 0f;
                return;
            }

            if (Phase == ShiftPhase.Paused)
            {
                Phase = ShiftPhase.Playing;
                Time.timeScale = 1f;
            }
        }

        public void Retry()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.Game);
        }

        public void ExitToSelect()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.LevelSelect);
        }

        public void GoToNext()
        {
            if (string.IsNullOrEmpty(_nextLevelId))
            {
                ExitToSelect();
                return;
            }

            RunSelection.Select(_nextLevelId);
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.Game);
        }

        void Update()
        {
            if (Phase == ShiftPhase.Playing && Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
            else if (Phase == ShiftPhase.Paused && Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }

            if (Phase != ShiftPhase.Playing)
            {
                return;
            }

            TimeRemaining -= Time.deltaTime;
            if (TimeRemaining > 0f)
            {
                return;
            }

            TimeRemaining = 0f;
            Complete(QuotaMet);
        }

        void OnStrandCleared(WebStrand strand)
        {
            int points = Mathf.RoundToInt(strand.Mass * 140f);
            if (strand.Blocking)
            {
                points += 35;
                CameraRigShake();
            }

            if (strand.HadTrapped)
            {
                TrappedFreed++;
                points += 200;
            }
            else if (strand.HadDebris)
            {
                points += 40;
            }

            Score += points;
        }

        void Complete(bool success)
        {
            if (Phase == ShiftPhase.Won || Phase == ShiftPhase.Lost)
            {
                return;
            }

            Succeeded = success;
            Phase = success ? ShiftPhase.Won : ShiftPhase.Lost;
            Time.timeScale = 0f;
            if (!success)
            {
                Stars = 0;
                ShiftAudio.Fail();
                return;
            }

            Score += Mathf.RoundToInt(TimeRemaining * 8f);
            float ratio = _level.timeLimitSeconds <= 0.01f ? 0f : TimeRemaining / _level.timeLimitSeconds;
            Stars = StarRating.Evaluate(true, CleanPercent, ratio, AllTrappedFreed);
            if (!_saved)
            {
                ProgressStore.Submit(_level.levelId, Stars, Score);
                _saved = true;
            }

            ShiftAudio.Success();
        }

        static void CameraRigShake()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            CameraRig rig = camera.GetComponent<CameraRig>();
            if (rig != null)
            {
                rig.AddShake(0.14f);
            }
        }
    }
}
