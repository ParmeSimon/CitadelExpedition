using UnityEngine;

namespace CitadelExpedition.Gameplay
{
    public class TopDownCamera : MonoBehaviour
    {
        [SerializeField] private float height = 25f;
        [SerializeField] private float pitch = 80f;

        void LateUpdate()
        {
            transform.position = new Vector3(0f, height, -height * 0.25f);
            transform.rotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
