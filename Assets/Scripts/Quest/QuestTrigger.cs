using UnityEngine;

namespace KayipAdaKasifleri
{
    public class QuestTrigger : MonoBehaviour
    {
        public enum TriggerKind { Clue, Treasure }

        [SerializeField] private TriggerKind kind;
        [SerializeField] private QuestManager questManager;
        private bool activated;

        private void OnTriggerEnter(Collider other)
        {
            if (activated || !other.GetComponentInParent<PlayerMovement>()) return;
            if (questManager == null) questManager = FindObjectOfType<QuestManager>();
            if (questManager == null) return;

            activated = true;
            if (kind == TriggerKind.Clue) questManager.CompleteClue();
            else questManager.CompleteTreasure();
        }
    }
}
