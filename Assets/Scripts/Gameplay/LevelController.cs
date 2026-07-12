using System.Collections.Generic;
using AlgoRun.Algorithms;
using AlgoRun.Core;
using AlgoRun.Data;
using AlgoRun.Effects;
using AlgoRun.UI;
using UnityEngine;

namespace AlgoRun.Gameplay
{
    /// <summary>
    /// Orchestrates a single level: builds the block row from the level config,
    /// tracks moves, keeps the HUD in sync, awards stars, unlocks the door and
    /// hands control to the pause / completion screens. It wires together the
    /// gameplay objects but delegates the actual work to focused components.
    /// </summary>
    public sealed class LevelController : MonoBehaviour
    {
        [Header("Level data (assigned per-scene by the bootstrap)")]
        [SerializeField] private LevelConfig config;

        [Header("Scene references")]
        [SerializeField] private Block blockPrefab;
        [SerializeField] private Transform blocksStartPoint;
        [SerializeField] private float slotSpacing = 1.5f;
        [SerializeField] private SortManager sortManager;
        [SerializeField] private ExitDoor exitDoor;
        [SerializeField] private PlayerController player;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private ParticleSystem successParticles;

        [Header("UI references")]
        [SerializeField] private HUDController hud;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField] private LevelCompleteScreen levelCompleteScreen;

        private readonly List<Block> _blocks = new List<Block>();
        private int[] _startingValues;
        private int _moves;
        private int _optimalMoves;
        private int _previousInversions;
        private int _mistakes;
        private int _stars;
        private bool _finished;

        private void Start()
        {
            if (config == null)
            {
                // Fall back to a config asset in Resources/Levels if not wired.
                config = Resources.Load<LevelConfig>("Levels/Level" + GameManager.Instance.CurrentLevel);
            }
            if (config == null)
            {
                Debug.LogError("[LevelController] No LevelConfig assigned – cannot start level.");
                return;
            }

            // Remember which level we are on so Restart / Next behave correctly.
            if (GameManager.Exists)
            {
                GameManager.Instance.LoadLevelBookkeeping(config.LevelNumber);
            }

            // Fresh random numbers every playthrough instead of the level's fixed
            // designer values – only the block COUNT is taken from the level config.
            _startingValues = SortingUtility.GenerateRandomStartingValues(config.BlockCount);
            BuildBlocks();

            ISortingAlgorithm algorithm = SortingUtility.Create(config.Algorithm);
            Vector3[] positions = BuildSlotPositions(config.BlockCount);
            sortManager.Initialise(_blocks, positions, algorithm);

            _optimalMoves = SortingUtility.CountInversions(sortManager.CurrentValues());
            _previousInversions = _optimalMoves;
            _moves = 0;
            _mistakes = 0;

            sortManager.OnSwapPerformed += HandleSwap;
            sortManager.OnSolved += HandleSolved;
            sortManager.OnInvalidMove += HandleInvalidMove;
            exitDoor.OnPlayerEntered += HandleDoorEntered;

            if (cameraController != null && player != null)
            {
                cameraController.SetTarget(player.transform);
            }

            // Initialise the HUD.
            hud.SetAlgorithm(algorithm.DisplayName, algorithm.Instructions);
            hud.SetOptimal(_optimalMoves);
            hud.UpdateMoves(_moves);
            RefreshHud();
        }

        private void OnDestroy()
        {
            if (sortManager != null)
            {
                sortManager.OnSwapPerformed -= HandleSwap;
                sortManager.OnSolved -= HandleSolved;
                sortManager.OnInvalidMove -= HandleInvalidMove;
            }
            if (exitDoor != null)
            {
                exitDoor.OnPlayerEntered -= HandleDoorEntered;
            }
        }

        private void Update()
        {
            if (_finished)
            {
                return;
            }

            // Pause / resume.
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
            {
                pauseMenu.Toggle();
                if (player != null)
                {
                    player.SetControlsEnabled(!pauseMenu.IsOpen);
                }
            }

            // Restart current level.
            if (Input.GetKeyDown(KeyCode.R) && GameManager.Exists)
            {
                GameManager.Instance.RestartCurrentLevel();
            }
        }

        // ---------------------------------------------------------------------

        private void BuildBlocks()
        {
            _blocks.Clear();
            Vector3[] positions = BuildSlotPositions(config.BlockCount);

            for (int i = 0; i < config.BlockCount; i++)
            {
                Block block = Instantiate(blockPrefab, positions[i], Quaternion.identity, transform);
                block.name = $"Block_{_startingValues[i]}";
                block.Initialise(_startingValues[i], i, positions[i]);
                _blocks.Add(block);
            }
        }

        private Vector3[] BuildSlotPositions(int count)
        {
            var positions = new Vector3[count];
            Vector3 origin = blocksStartPoint != null ? blocksStartPoint.position : Vector3.zero;
            for (int i = 0; i < count; i++)
            {
                positions[i] = origin + Vector3.right * (slotSpacing * i);
            }
            return positions;
        }

        private void HandleSwap()
        {
            _moves++;
            hud.UpdateMoves(_moves);
            RefreshHud();

            // A "mistake" is a swap that makes the row LESS sorted – shake the camera.
            int inversions = SortingUtility.CountInversions(sortManager.CurrentValues());
            if (inversions > _previousInversions && cameraController != null)
            {
                cameraController.Shake();
            }
            _previousInversions = inversions;
        }

        private void HandleInvalidMove()
        {
            // The move was rejected by SortManager because it doesn't match the algorithm's
            // next step. This is the only thing that can still vary in skill now that every
            // ACCEPTED push is optimal by construction, so it's what the star rating counts.
            _mistakes++;

            if (cameraController != null)
            {
                cameraController.Shake();
            }
            hud.ShowInvalidMove();
        }

        private void HandleSolved()
        {
            _stars = StarRating.Evaluate(_mistakes);

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(Sfx.Success);
            }
            if (successParticles != null)
            {
                successParticles.Play();
            }

            RefreshHud();
            hud.ShowSolvedMessage();

            // Open the door – the player must now walk into it to finish.
            exitDoor.Open();

            if (GameManager.Exists)
            {
                GameManager.Instance.RecordLevelResult(config.LevelNumber, _moves, _stars);
            }
        }

        private void HandleDoorEntered()
        {
            if (_finished)
            {
                return;
            }
            _finished = true;

            if (player != null)
            {
                player.SetControlsEnabled(false);
            }

            bool isLast = GameManager.Exists && GameManager.Instance.IsLastLevel(config.LevelNumber);
            if (isLast && AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(Sfx.GameComplete);
            }

            levelCompleteScreen.Show(_stars, _moves, _optimalMoves, _mistakes, isLast);
        }

        private void RefreshHud()
        {
            hud.UpdateOrder(sortManager.CurrentValues());
            hud.UpdateTeaching(sortManager.GetTeachingInfo());
        }
    }
}
