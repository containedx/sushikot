using System.Collections;
using UnityEngine;

namespace BluePudding.ConveyorSushiShop
{
    /// <summary>
    /// Express-lane delivery: the train waits at the kitchen end, runs to a seat, waits, and comes back.
    /// Call Deliver(seatDistance) from your game, or tick "Auto Demo" to loop back and forth.
    /// Movement is along the parent's local axis (the express lane runs along local X).
    /// </summary>
    [AddComponentMenu("Conveyor Sushi Shop/Express Train")]
    public class CSR_ExpressTrain : MonoBehaviour
    {
        [Tooltip("Local direction of travel towards the seats.")]
        public Vector3 direction = Vector3.left;
        public float speed = 0.9f;
        public float waitAtSeat = 2.5f;
        public bool autoDemo = true;
        [Tooltip("Distance used by Auto Demo.")]
        public float demoDistance = 3f;

        Vector3 home;
        bool busy;

        void Start()
        {
            home = transform.localPosition;
            if (autoDemo) StartCoroutine(Demo());
        }

        IEnumerator Demo()
        {
            while (autoDemo)
            {
                yield return new WaitForSeconds(1.5f);
                yield return Run(demoDistance);
            }
        }

        public void Deliver(float distance)
        {
            if (!busy) StartCoroutine(Run(distance));
        }

        IEnumerator Run(float distance)
        {
            busy = true;
            var dir = direction.normalized;
            yield return Move(home + dir * distance);
            yield return new WaitForSeconds(waitAtSeat);
            yield return Move(home);
            busy = false;
        }

        IEnumerator Move(Vector3 target)
        {
            while ((transform.localPosition - target).sqrMagnitude > 1e-6f)
            {
                float dist = Vector3.Distance(transform.localPosition, target);
                float v = speed * Mathf.Clamp(dist / 0.3f, 0.15f, 1f);   // slow down near the stop
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, v * Time.deltaTime);
                yield return null;
            }
        }
    }
}
