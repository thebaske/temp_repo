using System.Collections.Generic;
using UnityEngine;

namespace _01_Scripts.GameDataSystemScripts
{
    [CreateAssetMenu(fileName = "GlobalColors", menuName = "Settings/Global Colors")]
    public class GlobalColors : ScriptableObject
    {
        public enum ColorType
        {
            Red,
            Green,
            Blue,
            Yellow,
            Orange,
            Pink,
            Purple,
            Brown,
            Black,
            White,
        }

        public Material soapPieceBoxOutlineMaterial;
        [SerializeField] private List<ColorEntry> colorDefinitions;

        public Color GetColor(ColorType colorType)
        {
            foreach (ColorEntry colorDefinition in colorDefinitions)
            {
                if (colorDefinition.colorType == colorType)
                    return colorDefinition.colorValue;
            }

            return Color.black; // fallback
        }

        public Material GetSoapPieceMaterial(ColorType colorType)
        {
            foreach (ColorEntry colorDefinition in colorDefinitions)
            {
                if (colorDefinition.colorType == colorType)
                    return colorDefinition.soapPieceMaterial;
            }
            
            return null;
        }

        public Material GetSoapPieceBoxNormalMaterial(ColorType colorType)
        {
            foreach (ColorEntry colorDefinition in colorDefinitions)
            {
                if (colorDefinition.colorType == colorType)
                    return colorDefinition.soapPieceBoxNormalMaterial;
            }
            
            return null;
        }

        public Material GetSoapPieceBoxLockedMaterial(ColorType colorType)
        {
            foreach (ColorEntry colorDefinition in colorDefinitions)
            {
                if (colorDefinition.colorType == colorType)
                    return colorDefinition.soapPieceBoxLockedMaterial;
            }
            
            return null;
        }
        
        [System.Serializable]
        private struct ColorEntry
        {
            public ColorType colorType;
            public Color colorValue;
            public Material soapPieceMaterial;
            public Material soapPieceBoxNormalMaterial;
            public Material soapPieceBoxLockedMaterial;
        }
    }
}