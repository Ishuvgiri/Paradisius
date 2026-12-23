using Paradisius.Core;
using Paradisius.Doubt;
using Paradisius.Player;
using Paradisius.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Paradisius.Level
{
    /// <summary>
    /// Presents the Stay or Climb choice when the player reaches the open exit.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class ExitGate : MonoBehaviour
    {
        [SerializeField] private DoubtEngine doubtEngine;
        [SerializeField] private GameFlowController gameFlow;
        [SerializeField] private IntroSequenceUI sequenceUI;
        [SerializeField] private ChoicePromptUI choicePrompt;
        [SerializeField] private DialoguePool exitQuestionPool;
        [SerializeField] private DialoguePool exitStayPool;
        [SerializeField] private DialoguePool exitClimbPool;
        [SerializeField] private string paradisiusSceneName = "Paradisius";
        [SerializeField] private string floorOneSceneName = "Floor1";

        private bool hasTriggered;

        private void Start()
        {
            if (!GetComponent<Collider>().isTrigger)
            {
                Debug.LogError("ExitGate requires a trigger collider.", this);
            }

            if (doubtEngine == null
                || gameFlow == null
                || sequenceUI == null
                || choicePrompt == null
                || exitQuestionPool == null
                || exitStayPool == null
                || exitClimbPool == null)
            {
                Debug.LogError("ExitGate has missing Inspector references.", this);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered)
            {
                return;
            }

            PlayerController25D player = other.GetComponentInParent<PlayerController25D>();
            if (player == null)
            {
                return;
            }

            hasTriggered = true;
            player.SetInputEnabled(false);
            gameFlow.EnterChoice();
            doubtEngine.OnFloorCompleted("Paradisius", gameFlow.LevelElapsedTime);
            sequenceUI.PlaySequence(
                exitQuestionPool,
                () => choicePrompt.Show(Stay, Climb));
        }

        private void Stay()
        {
            doubtEngine.RecordStay();
            sequenceUI.PlaySequence(
                exitStayPool,
                () => SceneManager.LoadScene(paradisiusSceneName));
        }

        private void Climb()
        {
            sequenceUI.PlaySequence(
                exitClimbPool,
                () => SceneManager.LoadScene(floorOneSceneName));
        }
    }
}
