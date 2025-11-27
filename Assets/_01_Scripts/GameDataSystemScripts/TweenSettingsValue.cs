using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [Serializable]
    [CreateAssetMenu(fileName = "TweenSettingsValue", menuName = "Values/TweenSettingsValue")]
    public class TweenSettingsValue : ScriptableObject
    {
        [FoldoutGroup("Soap Layers")] public float soapLayersMoveSpeed;
        [FoldoutGroup("Soap Layers")] public Ease soapLayersMoveEase;
        
        [FoldoutGroup("Soap Box")] public float soapBoxJumpToProcessingPower;
        [FoldoutGroup("Soap Box")] public float soapBoxJumpToProcessingDuration;
        [FoldoutGroup("Soap Box")] public Ease soapBoxJumpToProcessingEase;
        [PropertySpace(SpaceBefore = 20)]
        [FoldoutGroup("Soap Box")] public Vector3 soapBoxFullMoveUpAmount;
        [FoldoutGroup("Soap Box")] public float soapBoxFullMoveUpDuration;
        [FoldoutGroup("Soap Box")] public Ease soapBoxFullMoveUpEase;
        [FoldoutGroup("Soap Box")] public Vector3 soapBoxFullMoveOutOfScreenAmount;
        [FoldoutGroup("Soap Box")] public float soapBoxFullMoveOutOfScreenDuration;
        [FoldoutGroup("Soap Box")] public Ease soapBoxFullMoveOutOfScreenEase;
        [FoldoutGroup("Soap Piece")] public float soapPieceJumpToBoxPower;
        [FoldoutGroup("Soap Piece")] public float soapPieceJumpToBoxDuration;
        [FoldoutGroup("Soap Piece")] public Ease soapPieceJumpToBoxEase;
        [FoldoutGroup("Soap Piece")] public float soapPieceJumpToBoxDelayBetweenPieces;
        [FoldoutGroup("Soap Piece")] public Vector3 soapPieceJumpToBoxScale;
        [FoldoutGroup("Soap Piece")] public Ease soapPieceJumpToBoxScaleEase;
        [FoldoutGroup("Soap Piece")] public Vector3 soapPieceJumpToBoxLocalRotation;
        [FoldoutGroup("Soap Piece")] public Ease soapPieceJumpToBoxLocalRotationEase;
        [PropertySpace(SpaceBefore = 20)]
        [FoldoutGroup("Soap Piece")] public float soapPieceRollDuration;
        [FoldoutGroup("Soap Piece")] public float soapPieceRollDelayBetweenPieces;
        [FoldoutGroup("Soap Piece")] public Ease soapPieceRollEase;
        [PropertySpace(SpaceBefore = 20)]
        [FoldoutGroup("Soap Piece")] public float soapPieceVisualScaleUpFactor;
        [FoldoutGroup("Soap Piece")] public float soapPieceVisualPulseDuration;
        [FoldoutGroup("Soap Piece")] public float soapPieceVisualPulsePauseDuration;
        [FoldoutGroup("Soap Piece")] [Range(0f, 1f)] public float soapPieceVisualFlashBlend; // how much to brighten
        [FoldoutGroup("Soap Piece")] public Ease soapPieceVisualPulseEase;
    }
}
