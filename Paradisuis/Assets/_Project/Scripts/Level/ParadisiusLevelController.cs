using Paradisius.Core;
using Paradisius.Doubt;
using Paradisius.Player;
using Paradisius.UI;
using UnityEngine;

namespace Paradisius.Level
{
    /// <summary>
    /// Applies Paradisius settings and begins its ordered intro sequence.
    /// </summary>
    public sealed class ParadisiusLevelController : MonoBehaviour
    {
        [SerializeField] private DoubtEngine doubtEngine;
        [SerializeField] private PlayerController25D player;
        [SerializeField] private GameFlowController gameFlow;
        [SerializeField] private IntroSequenceUI introSequence;
        [SerializeField] private FloorSettings floorSettings;
        [SerializeField] private DialoguePool introPool;
        [SerializeField] private DialoguePool praisePool;
        [SerializeField] private DoubtUIScaler dialogueScaler;
        [SerializeField] private LightingController lightingController;

        private void Start()
        {
            if (doubtEngine == null
                || player == null
                || gameFlow == null
                || introSequence == null
                || floorSettings == null
                || introPool == null
                || praisePool == null
                || dialogueScaler == null
                || lightingController == null)
            {
                Debug.LogError("ParadisiusLevelController has missing Inspector references.", this);
                return;
            }

            doubtEngine.SetTierCap(DoubtTier.Protective);
            doubtEngine.SetSuccessPool(praisePool);
            dialogueScaler.SetFloorScale(floorSettings.DialogueBoxScale);
            lightingController.SetFloorDarkness(floorSettings.Darkness);
            player.SetInputEnabled(false);
            gameFlow.BeginIntro();
            introSequence.PlaySequence(introPool, gameFlow.BeginPlaying);
        }
    }
}
