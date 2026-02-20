using System.Collections;
using BasicCore.InjectModule.InitiMaster;
using BasicTools.InjectorMaster;
using UnityEngine;

namespace BasicCore.Initialization.InitializationModule
{
    public abstract class InitMono : MonoBehaviour
    {
        protected Initializer initializerInstance;
        [SerializeField] private int tier;
        public int Tier => tier;
        public void SetTier(int value)
        {
            tier = value;
        }
        public int OrderId => tier;
        public void SetOrderId(int value)
        {
            tier = value;
        }

        protected bool isInitialized = false;
        public bool IsInitialized => isInitialized;
        public virtual void OnEnable()
        {
            InjectorMaster.GetDependency<Initializer>(Inject);
        }
        protected void Inject(Initializer initializer)
        {
            initializerInstance = initializer;
            initializer.RegisterInitObject(this);
        }
        public virtual IEnumerator Initialize()
        {
            // Start the specific initialization logic
            yield return null;
            // Mark as initialized once done
            isInitialized = true;
            Debug.Log($"Initialized object {gameObject.name}");
        }
    }
}