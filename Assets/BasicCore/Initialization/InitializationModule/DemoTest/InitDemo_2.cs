using System.Collections;
using BasicCore.Initialization.InitializationModule;
using UnityEngine;

namespace BasicCore.InjectModule.InitiMaster.DemoTest
{
    public class InitDemo_2 : InitMono
    {
        public float initduration = 1f;
        public override IEnumerator Initialize()
        {
            yield return new WaitForSeconds(initduration);
            yield return base.Initialize();
        }
    }
}
