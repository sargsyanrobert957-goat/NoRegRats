using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Plays a Conversation when the hero is in this trigger (once per run). Make the trigger tall,
    /// so it fires whether the hero walks, jumps or stands on something there.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ConversationTrigger : MonoBehaviour
    {
        [SerializeField] Conversation conversation;

        void OnTriggerEnter2D(Collider2D other) => TryPlay(other);

        // Also while inside, in case the hero was there while the game was frozen.
        void OnTriggerStay2D(Collider2D other) => TryPlay(other);

        void TryPlay(Collider2D other)
        {
            if (conversation.Played || Conversation.IsPlaying || GamePause.IsFrozen)
                return;
            if (other.attachedRigidbody == null || !other.attachedRigidbody.TryGetComponent(out PlayerMovement _))
                return;
            conversation.Play();
        }
    }
}
