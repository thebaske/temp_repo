using Sirenix.OdinInspector;
using UnityEngine;

namespace GameSystems.RopeSystem
{
    public class RopeRenderSpawner : MonoBehaviour
    {
        [SerializeField] private RopeRenderer defaultRopeRenderer;
        [SerializeField] private Rope defaultRope;
        [SerializeField] private Transform ropeRendererParent;
        [Button("Add rope")] 
        public RopeRenderer AddRopeRenderer()
        {

            RopeRenderer newRopeRenderer = Instantiate(defaultRopeRenderer, defaultRope.transform.position.WithAddY(5f),
                Quaternion.identity, ropeRendererParent);
            defaultRope.AddRopeRenderer(newRopeRenderer);

            return newRopeRenderer;
        }

        [Button("Remove rope")]
        public void RemoveRope()
        {
            int childCount = ropeRendererParent.childCount - 1;
            for (int i = childCount; i >= 1; i--)
            {
                if (ropeRendererParent.GetChild(i).TryGetComponent(out RopeRenderer result))
                {
                    defaultRope.RemoveRenderer(result);
                    Destroy(result.gameObject);
                    return;
                }
            }
        }
        
        public RopeRenderer GetDefaultRenderer() => defaultRopeRenderer;
    }
}
