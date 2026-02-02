using System;
using _01_Scripts.Gameplay;
using BasicTools.InjectorMaster;
using GameSystems.LevelBoundingBox;
using Unity.VisualScripting;
using UnityEngine;
using FinishLine = _01_Scripts.Gameplay.FinishLine;

namespace GameSystems.SlingShot
{
    /// <summary>
    /// Velocity clamp and reduction based,
    /// Glider - airtime will be basedon drop to the ground from speciffic height and wouldn't change velocity, so airtime would simply have drop rate reduced by the upgrade
    /// Board - drag rate or velocity reduction distance based, + factors like slope +- velocity and various surfaces water velocity reduction multiplier and sand velocity reduction multiplier
    /// Slingshot - gives the starting velocity which we reduce over time based on air time/ground time and start velocity... max upgrade wouldn't reduce velocity almost at all
    /// and all would depend from the player to "drive" it home... 
    /// </summary>
    public class ProjectileController : MonoBehaviour
    {
        
        [SerializeField] private SlingshotUpgrade slingShotUpgrade;
        [SerializeField] private BoardUpgrade boardUpgrade;
        [SerializeField] private GliderUpgrade glider;
        [SerializeField] private FinishLine finishLine;
        [SerializeField] private StartLine startLine;
        [SerializeField] private Transform startObject, finishObject;
        [SerializeField] private Projectile projectile;
        [SerializeField] private float launchPowerMultiplier, dragBoardMultiplier, airborneDropMultiplier;
        private void OnEnable()
        {
            InjectorMaster.GetDependency<FinishLine>(InjectFinishLine);
        }
        private void InjectStartLine(StartLine obj)
        {
            startLine = obj;

            startObject.transform.position = startLine.transform.position.FlattenedXZ();
        }

        private void InjectFinishLine(FinishLine obj)
        {
            finishLine = obj;
            finishObject.transform.position = finishLine.transform.position.FlattenedXZ();
            InjectorMaster.GetDependency<StartLine>(InjectStartLine);
        }

        public float GetLaunchPower()
        {
            return slingShotUpgrade.GetLaunchPower();
        }

        public float GetBoardDrag()
        {
            return boardUpgrade.CurrentLevel * dragBoardMultiplier;

        }

        public float GetGliderDrop()
        {
            return glider.CurrentLevel * airborneDropMultiplier;
        }
    }
}
