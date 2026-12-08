using System.Collections;
using UnityEngine;

namespace ArrowPuzzle
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class ArrowBehaviour : MonoBehaviour
    {
        private SpriteRenderer sprite;
        private LineRenderer stroke;
        private Vector3[] spine;
        private Vector3 origin;
        private Vector3 direction;

        public void Initialize(ArrowEntity arrow, Sprite artwork)
        {
            sprite = GetComponent<SpriteRenderer>();
            sprite.sprite = artwork;
            origin = new Vector3(arrow.Cell.x, arrow.Cell.y);
            direction = new Vector3(arrow.Direction.x, arrow.Direction.y);
            transform.localPosition = origin;
            transform.localRotation = Quaternion.Euler(0f, 0f, Vector3.SignedAngle(Vector3.right, direction, Vector3.forward));
            stroke = gameObject.AddComponent<LineRenderer>();
            stroke.sharedMaterial = sprite.sharedMaterial;
            stroke.useWorldSpace = false;
            stroke.widthMultiplier = 0.095f;
            stroke.numCornerVertices = 6;
            stroke.numCapVertices = 5;
            spine = new Vector3[arrow.Path.Count];
            for (int i = 0; i < spine.Length; i++)
            {
                var offset = arrow.Path[i] - arrow.Cell;
                spine[i] = Quaternion.Inverse(transform.localRotation) * new Vector3(offset.x, offset.y);
            }
            stroke.positionCount = spine.Length;
            stroke.SetPositions(spine);
        }

        public void Resolve(bool escaped, float travelDistance)
        {
            StopAllCoroutines();
            transform.localPosition = origin;
            StartCoroutine(Animate(escaped, travelDistance));
        }

        private IEnumerator Animate(bool escaped, float travelDistance)
        {
            const float duration = 0.24f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / duration;
                float offset = escaped ? travelDistance * progress * progress : Mathf.Sin(progress * Mathf.PI) * 0.18f;
                transform.localPosition = origin + direction * offset;
                sprite.color = new Color(1f, 1f, 1f, escaped ? 1f - progress : Mathf.Lerp(0.45f, 1f, progress));
                stroke.startColor = stroke.endColor = sprite.color;
                if (escaped)
                {
                    // Feed the tail through its original turns as the head leaves.
                    for (int i = 0; i < spine.Length; i++)
                    {
                        float along = i - offset;
                        Vector3 point = along <= 0 ? Vector3.right * -along :
                            Vector3.Lerp(spine[(int)along], spine[Mathf.Min((int)along + 1, spine.Length - 1)], along % 1f);
                        stroke.SetPosition(i, point - Vector3.right * offset);
                    }
                }
                yield return null;
            }
            if (escaped) Destroy(gameObject);
            else
            {
                transform.localPosition = origin;
                sprite.color = Color.white;
                stroke.startColor = stroke.endColor = Color.white;
            }
        }
    }
}
