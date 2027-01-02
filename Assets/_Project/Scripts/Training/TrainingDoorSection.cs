using System.Collections;
using Padik.Interaction;
using UnityEngine;

namespace Padik.Training
{
    [DisallowMultipleComponent]
    public sealed class TrainingDoorSection : MonoBehaviour
    {
        [SerializeField, Tooltip("Timing settings shared by training sections.")]
        private TrainingApartmentConfig config;
        [SerializeField, Tooltip("Reusable breakable door mounted in this practice doorway.")]
        private ApartmentDoor door;
        [SerializeField, Tooltip("Solid door collider enabled before the kick. Its original bounds protect the doorway during resets.")]
        private Collider mountedDoor;
        [SerializeField, Tooltip("Practice opponent behind this door. This section owns its respawn.")]
        private TrainingTarget target;
        [SerializeField, Tooltip("Controller on the practice opponent at its initial spawn position.")]
        private CharacterController targetBody;
        [SerializeField, Tooltip("Player controller that must clear both spawn volumes before a reset.")]
        private CharacterController playerBody;

        private Pose mount;
        private Bounds doorSpace;
        private Bounds targetSpace;
        private double resetAt;
        private bool pending;

        private void Awake()
        {
            mount = new Pose(door.transform.position, door.transform.rotation);
            doorSpace = mountedDoor.bounds;
            targetSpace = targetBody.bounds;
        }

        private void OnEnable()
        {
            door.OnKickedOut += ScheduleReset;
            if (pending)
                StartCoroutine(ResetWhenClear());
        }

        private void OnDisable()
        {
            door.OnKickedOut -= ScheduleReset;
            StopAllCoroutines();
        }

        private void ScheduleReset()
        {
            pending = true;
            resetAt = Time.timeAsDouble + config.DoorResetDelay;
            StartCoroutine(ResetWhenClear());
        }

        private IEnumerator ResetWhenClear()
        {
            while (Time.timeAsDouble < resetAt)
                yield return null;

            while (playerBody.bounds.Intersects(doorSpace) || playerBody.bounds.Intersects(targetSpace))
                yield return null;

            pending = false;
            target.Respawn();
            door.Remount(mount);
        }
    }
}
