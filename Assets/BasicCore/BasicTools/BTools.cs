using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

using Random = UnityEngine.Random;
using Object = UnityEngine.Object;

namespace BasicTools
{
    /// <summary>
    /// Various utility functions. 
    /// </summary>
    public static class BTools
    {
        private static Camera _camera;

        public static Camera Camera
        {
            get
            {
                if (_camera == null) _camera = Camera.main;
                return _camera;
            }
        }
        public static T[] ShuffleArray<T>(T[] array, int seed)
        {
            System.Random prng = new System.Random(seed);

            for (int i = 0; i < array.Length - 1; i++)
            {
                int randomIndex = prng.Next(i, array.Length);
                T tempItem = array[randomIndex];
                array[randomIndex] = array[i];
                array[i] = tempItem;
            }

            return array;
        }
        public static T[] GetRandomizedArrayUnlimitedSize<T>(T[] array, int collectionSize, int seed)
        {
            System.Random prng = new System.Random(seed);
            int lastIndex = 1110;
            int[] collectionIndexes = new int[collectionSize];

            for (int i = 1; i < collectionSize; i++)
            {
                for (int z = 0; z < 1; z++)
                {
                    int index = prng.Next(0, array.Length);
                    if (index == lastIndex)
                    {
                        z = -1;
                    }
                    else
                    {
                        collectionIndexes[i] = index;
                        lastIndex = index;
                        z = 2;
                    }
                }
            }

            T[] resultingArray = new T[collectionIndexes.Length];
            for (int i = 0; i < collectionIndexes.Length; i++)
            {
                resultingArray[i] = array[collectionIndexes[i]];
            }

            return resultingArray;
        }
        public static bool GetProbability(float percent)
        {
            int randomRange = Random.Range(0, 101);
            if (randomRange > RemapValues(0f, 1f, 0, 100, percent))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static T[] Randomize<T>(this T[] array, int seed)
        {
            array = ShuffleArray<T>(array, seed);
            return array;
        }
        public static T RandomButNotThis<T>(this T[] array, int ExcludeMe)
        {
            if (array.Length > 1)
            {
                T zeroElement = array[0];
                T excluded = array[ExcludeMe];
                array[0] = excluded;
                array[ExcludeMe] = zeroElement;
                return array[Random.Range(1, array.Length)];
            }
            else
            {
                return array[0];
            }
        }
        public static string ColorToHex(Color color)
        {
            int r = Mathf.RoundToInt(color.r * 255);
            int g = Mathf.RoundToInt(color.g * 255);
            int b = Mathf.RoundToInt(color.b * 255);
            int a = Mathf.RoundToInt(color.a * 255);

            return string.Format("#{0:X2}{1:X2}{2:X2}{3:X2}", r, g, b, a);
        }
        public static T RandomMe<T>(this T[] arry)
        {
            int index = Random.Range(0, arry.Length);
            return arry[index];
        }
        public static T RandomButNotThisByElement<T>(this T[] array, T toExclude)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Equals(toExclude))
                {
                    T elemnt = toExclude;
                    T zeroElement = array[0];
                    array[0] = elemnt;
                    array[i] = zeroElement;
                    break;
                }
            }

            return array[Random.Range(1, array.Length)];
        }
        private static PointerEventData _eventDataCurrentPosition;
        private static List<RaycastResult> _result;
        public static bool IsOverUI()
        {
            _eventDataCurrentPosition = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
            _result = new List<RaycastResult>();
            EventSystem.current.RaycastAll(_eventDataCurrentPosition, _result);
            return _result.Count > 0;
        }

        public static Vector2 GetWorldPositionOfCanvasElement(RectTransform element)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(element, element.position, Camera, out var result);
            return result;
        }

        public static Vector3 GetWorldPositionFromScreen(Vector2 screenPosition, float distance)
        {
            Vector3 resultingVector = Camera.ScreenToWorldPoint(screenPosition).TakeZ(new Vector3(0f, 0f, distance));
            return resultingVector;
        }

        public static Vector3 GetWorldPointFromCamRaycast(Vector2 inputPosition, LayerMask layer, out bool hitLayer)
        {
            Ray camRay = Camera.ScreenPointToRay(inputPosition);
            Debug.DrawRay(camRay.origin, camRay.direction * 1000, Color.blue, 10);
            if (Physics.Raycast(camRay.origin, camRay.direction, out RaycastHit hitInfo, Mathf.Infinity, layer, QueryTriggerInteraction.Ignore))
            {
                hitLayer = true;
                return hitInfo.point;
            }

            hitLayer = false;
            return Camera.transform.position;
        }
        public static Vector2 GetScreenPointfromWorld(Vector3 worldPoint)
        {
            Vector3 resultingVector = Camera.WorldToScreenPoint(worldPoint);
            return resultingVector;
        }
        public static Vector2 GetScreenPointfromWorld(Vector3 worldPoint, Camera cam)
        {
            Vector3 resultingVector = cam.WorldToScreenPoint(worldPoint);
            return resultingVector;
        }
        public static Vector2 WorldToCanvasPosition(Canvas canvas, RectTransform canvasRect, Camera camera, Vector3 position)
        {
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(camera, position);
            Vector2 result;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : camera, out result);

            return canvas.transform.TransformPoint(result);
        }
        public static string FormatTime(float totalSeconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(totalSeconds);

            if (time.TotalHours >= 1)
            {
                // Display in hours, minutes, and seconds
                return time.ToString(@"hh\:mm\:ss");
            }
            else
            {
                // Display in minutes and seconds
                return time.ToString(@"mm\:ss");
            }
        }

        public struct HitInfo
        {
            public RaycastHit hit;
        }

        public static LayerMask GetLayerMask(int layer)
        {
            LayerMask mask = 1 << layer;
            return mask;
        }
        public static bool IsInLayerMask(int layer, LayerMask mask)
        {
            // Shift 1 to the left by 'layer' bits to get the bitmask for this specific layer.
            // Then combine with the mask using bitwise AND (&).
            // If the result is not zero, the layer is in the mask.
            return (mask.value & (1 << layer)) != 0;
        }
        public static void GetWorldHitPointWithFilter(Vector2 screenPosition, out HitInfo hitInfo)
        {
            hitInfo = new HitInfo();
            Ray camRay = Camera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(camRay.origin, camRay.direction, out RaycastHit hit, 100f))
            {
                hitInfo.hit = hit;
            }
        }
        public static void DeleteChildren(this Transform t)
        {
            foreach (Transform child in t) Object.Destroy(child.gameObject);
        }
        public static void DeactivateChildren(this Transform t, bool activation)
        {
            foreach (Transform child in t)
            {
                child.gameObject.SetActive(activation);
            }
        }
        public static void DeleteChildrenEditor(this Transform t)
        {
            foreach (Transform child in t) Object.DestroyImmediate(child.gameObject);
        }
        public static Vector3[] BoundsGridGeneratorXZPlane(GameObject bounder, float spacing, float padding)
        {
            Bounds bnds = BTools.GetMaxBoundsOmniKnowing(bounder);
            Vector3 localXPosLeftFront = bnds.center + new Vector3(-bnds.extents.x, 0f, bnds.extents.z);
            Vector3 localxPosRightFront = bnds.center + new Vector3(bnds.extents.x, 0f, bnds.extents.z);
            Vector3 localXPosLeftBack = bnds.center + new Vector3(-bnds.extents.x, 0f, -bnds.extents.z);
            Vector3 localxPosRightBack = bnds.center + new Vector3(bnds.extents.x, 0f, -bnds.extents.z);
            int extentsx = (int)(bnds.extents.x * 2f);
            int extentsz = (int)(bnds.extents.z * 2f);

            int gridSizeX = (int)(extentsx / spacing);
            int gridSizeZ = (int)(extentsz / spacing);
            Vector3[] localGrid = new Vector3[gridSizeX * gridSizeZ];
            int gridCounter = 0;

            for (int i = 0; i < gridSizeZ; i++)
            {
                for (int j = 0; j < gridSizeX; j++)
                {
                    float x = Vector3.Lerp(localXPosLeftFront, localxPosRightFront, BTools.RemapValues(0, gridSizeX - 1, 0f + padding, 1 - padding, j)).x;
                    float y = bounder.transform.localPosition.y;
                    float z = Vector3.Lerp(localXPosLeftFront, localXPosLeftBack, BTools.RemapValues(0, gridSizeZ - 1, 0f + padding, 1 - padding, i)).z;
                    localGrid[gridCounter] = new Vector3(x, y, z);
                    gridCounter++;

                }
            }
            return localGrid;
        }

        //ExampleResult of using this method. Input 123456789123 (123 Billion) - Result: 123.45B
        //Extended suffixes: p, K, M, B, T, Q, AA, AB, AC... AAA, AAB, AAC...

        //We make an enum that contains our basic suffixes.
        public enum suffixes
        {
            p, // p is a placeholder if the value is under 1 thousand
            K, // Thousand
            M, // Million
            B, // Billion
            T, // Trillion
            Q, //Quadrillion
        }

        /// <summary>
        /// Generates suffix for values beyond Quadrillion using AA, AB, AC... AAA, AAB, AAC... pattern
        /// </summary>
        /// <param name="index">The index beyond basic suffixes (0 = AA, 1 = AB, etc.)</param>
        /// <returns>Generated suffix string</returns>
        private static string GenerateExtendedSuffix(int index)
        {
            // Simple approach:
            // 0-25: AA, AB, AC... AZ (26 values)
            // 26-51: BA, BB, BC... BZ (26 values)
            // ...
            // 676-701: AAA, AAB, AAC... AAZ (26 values)
            // etc.

            if (index < 676) // Two letter combinations (AA-ZZ)
            {
                int firstLetter = index / 26;
                int secondLetter = index % 26;
                return "" + (char)('A' + firstLetter) + (char)('A' + secondLetter);
            }
            else if (index < 18278) // Three letter combinations (AAA-ZZZ)
            {
                int adjustedIndex = index - 676;
                int firstLetter = adjustedIndex / (26 * 26);
                int secondLetter = (adjustedIndex / 26) % 26;
                int thirdLetter = adjustedIndex % 26;
                return "" + (char)('A' + firstLetter) + (char)('A' + secondLetter) + (char)('A' + thirdLetter);
            }
            else // Four letter combinations and beyond (AAAA-ZZZZ, etc.)
            {
                int adjustedIndex = index - 18278;
                int letterCount = 4;

                // Find how many letters we need
                int rangeSize = (int)Math.Pow(26, letterCount);
                while (adjustedIndex >= rangeSize)
                {
                    adjustedIndex -= rangeSize;
                    letterCount++;
                    rangeSize = (int)Math.Pow(26, letterCount);
                }

                // Generate the suffix
                string result = "";
                for (int i = letterCount - 1; i >= 0; i--)
                {
                    int letterIndex = (adjustedIndex / (int)Math.Pow(26, i)) % 26;
                    result += (char)('A' + letterIndex);
                }
                return result;
            }
        }

        /// <summary>
        /// Formats numbers with BigDouble support and extended suffixes
        /// Supports: p, K, M, B, T, Q, AA, AB, AC... AAA, AAB, AAC...
        /// </summary>
        /// <param name="value">BigDouble value to format</param>
        /// <param name="decimals">Number of decimal places (default: 2)</param>
        /// <returns>Formatted string with appropriate suffix</returns>
        // public static string NumberFormat(BigDouble value, int decimals = 0)
        // {
        //     if (BigDouble.IsNaN(value) || BigDouble.IsInfinity(value))
        //         return value.ToString();
        //
        //     // Handle values less than 1000 (no suffix)
        //     if (value < 1000)
        //         return value.ToString($"F{decimals}");
        //
        //     // Handle basic suffixes (K, M, B, T, Q)
        //     string[] basicSuffixes = { "", "K", "M", "B", "T", "Q" };
        //
        //     for (int i = 1; i < basicSuffixes.Length; i++)
        //     {
        //         BigDouble threshold = BigDouble.Pow(1000, i);
        //         BigDouble nextThreshold = BigDouble.Pow(1000, i + 1);
        //
        //         if (value >= threshold && (i == basicSuffixes.Length - 1 || value < nextThreshold))
        //         {
        //             BigDouble scaledValue = value / threshold;
        //
        //             // If this is the last basic suffix (Q) and value is >= next threshold,
        //             // we need to move to extended suffixes
        //             if (i == basicSuffixes.Length - 1 && value >= nextThreshold)
        //             {
        //                 break; // Exit to handle extended suffixes
        //             }
        //
        //             return scaledValue.ToString($"F{decimals}") + basicSuffixes[i];
        //         }
        //     }
        //
        //     // Handle extended suffixes (AA, AB, AC... AAA, AAB, AAC...)
        //     BigDouble quintillionThreshold = BigDouble.Pow(1000, 6); // 10^18 (after Quadrillion)
        //     if (value >= quintillionThreshold)
        //     {
        //         // Calculate which extended suffix we need
        //         // Each extended suffix represents another factor of 1000
        //         BigDouble logValue = BigDouble.Log10(value);
        //         int suffixIndex = (int)((logValue - 18) / 3).ToDouble(); // Start from index 0 for AA (10^18)
        //
        //         BigDouble currentThreshold = quintillionThreshold * BigDouble.Pow(1000, suffixIndex);
        //         BigDouble scaledValue = value / currentThreshold;
        //
        //         string extendedSuffix = GenerateExtendedSuffix(suffixIndex);
        //         return scaledValue.ToString($"F{decimals}") + extendedSuffix;
        //     }
        //
        //     return value.ToString($"F{decimals}");
        // }
        //
        // /// <summary>
        // /// Legacy NumberFormat function for backward compatibility with ulong
        // /// </summary>
        // /// <param name="money">ulong value to format</param>
        // /// <returns>Formatted string with appropriate suffix</returns>
        // public static string NumberFormat(ulong money)
        // {
        //     return NumberFormat(new BigDouble(money));
        // }
        //
        // /// <summary>
        // /// NumberFormat overload for int values
        // /// </summary>
        // /// <param name="value">int value to format</param>
        // /// <returns>Formatted string with appropriate suffix</returns>
        // public static string NumberFormat(int value)
        // {
        //     return NumberFormat(new BigDouble(value));
        // }
        //
        // /// <summary>
        // /// NumberFormat overload for long values
        // /// </summary>
        // /// <param name="value">long value to format</param>
        // /// <returns>Formatted string with appropriate suffix</returns>
        // public static string NumberFormat(long value)
        // {
        //     return NumberFormat(new BigDouble(value));
        // }
        //
        // /// <summary>
        // /// NumberFormat overload for float values
        // /// </summary>
        // /// <param name="value">float value to format</param>
        // /// <returns>Formatted string with appropriate suffix</returns>
        // public static string NumberFormat(float value)
        // {
        //     return NumberFormat(new BigDouble(value));
        // }
        //
        // /// <summary>
        // /// NumberFormat overload for double values
        // /// </summary>
        // /// <param name="value">double value to format</param>
        // /// <returns>Formatted string with appropriate suffix</returns>
        // public static string NumberFormat(double value)
        // {
        //     return NumberFormat(new BigDouble(value));
        // }

        /// <summary>
        /// Test method to verify NumberFormat functionality with extended suffixes
        /// Call this method to test the suffix generation
        /// </summary>
        // [System.Diagnostics.Conditional("UNITY_EDITOR")]
        // public static void TestNumberFormat()
        // {
        //     Debug.Log("=== NumberFormat Test Results ===");
        //
        //     // Test basic values
        //     Debug.Log($"999: {NumberFormat(999)}");
        //     Debug.Log($"1,000: {NumberFormat(1000)}");
        //     Debug.Log($"1,500: {NumberFormat(1500)}");
        //     Debug.Log($"1,000,000: {NumberFormat(1000000)}");
        //     Debug.Log($"1,500,000,000: {NumberFormat(1500000000)}");
        //
        //     // Test BigDouble values for extended suffixes
        //     BigDouble quintillion = BigDouble.Pow(10, 18); // First extended suffix (AA)
        //     Debug.Log($"10^18 (Quintillion): {NumberFormat(quintillion)}");
        //
        //     BigDouble sextillion = BigDouble.Pow(10, 21); // Second extended suffix (AB)
        //     Debug.Log($"10^21 (Sextillion): {NumberFormat(sextillion)}");
        //
        //     BigDouble septillion = BigDouble.Pow(10, 24); // Third extended suffix (AC)
        //     Debug.Log($"10^24 (Septillion): {NumberFormat(septillion)}");
        //
        //     // Test some very large numbers
        //     BigDouble huge1 = BigDouble.Pow(10, 30); // Should be AG or similar
        //     Debug.Log($"10^30: {NumberFormat(huge1)}");
        //
        //     BigDouble huge2 = BigDouble.Pow(10, 60); // Should be in AAA range
        //     Debug.Log($"10^60: {NumberFormat(huge2)}");
        //
        //     Debug.Log("=== End NumberFormat Test ===");
        // }
        public static int GetCurrentLoopIndex<T>(T[] array, int cycles)
        {
            int counter = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (i % cycles == 0)
                {
                    counter++;
                    if (counter > array.Length - 1)
                    {
                        counter = 0;
                    }
                }
            }
            return counter;
        }
        public static int GetArrayIndex<T>(T[] arr, int levelsUntilNext, int currentLevel)
        {
            int index = currentLevel / levelsUntilNext;
            return Math.Min(index, arr.Length - 1);
        }
        public static int GetCurrentLoopIndex(int total, int cycles)
        {
            int counter = 0;
            for (int i = 0; i < total; i++)
            {
                if (i % cycles == 0)
                {
                    counter++;
                    if (counter > total)
                    {
                        counter = 0;
                    }
                }
            }
            return counter;
        }
        public static int GetRandomIndex<T>(List<T> list)
        {
            int index = UnityEngine.Random.Range(0, list.Count);

            return index;
        }
        public static float LerpCustom(float a, float b, float t)
        {
            return (1.0f - t) * a + b * t;
        }
        public static float InverseLerpCUstom(float a, float b, float v)
        {
            return (v - a) / (b - a);
        }
        /// <summary>
        /// Takes two input parameters(iMin, iMax) and remaps those values to 
        /// oMin and oMax by v.
        /// if v == iMin output = oMin
        /// if v == iMax output = oMax
        /// </summary>    
        public static float RemapValues(float iMin, float iMax, float oMin, float oMax, float v)
        {
            float t = InverseLerpCUstom(iMin, iMax, v);
            return LerpCustom(oMin, oMax, t);
        }
        public static void DebugText(string message, string color)
        {
            if (Application.isEditor)
                Debug.Log("<color=" + color + ">" + " " + Application.productName + "_" + message + "</color>");
        }
        public static Vector3 CalculateElementPosition(int numberOfelements, int currentElement, float elementsDistance, float elementsSize)
        {
            float screenWidth = (numberOfelements * elementsSize) + ((numberOfelements - 1) * elementsDistance);
            float endXPointLeft = screenWidth / 2f;
            Vector3 result = Vector3.zero;
            float x = BTools.RemapValues(0, numberOfelements - 1, -endXPointLeft + elementsSize / 2, endXPointLeft - elementsSize / 2, currentElement);
            result = new Vector3(x, 0, 0);
            return result;
        }
        public static Vector3 CalculateElementPositionReversable(int numberOfelements, int currentElement, float elementsDistance, float elementsSize, bool rightToleft = false)
        {
            float sizedDistance = (numberOfelements - 1) * elementsSize;
            sizedDistance += (numberOfelements - 2) * elementsDistance;
            float screenWidth = numberOfelements * (elementsDistance + elementsSize / 2);
            float endXPointLeft = sizedDistance / 2f;
            Vector3 result = Vector3.zero;
            float x = 0;
            if (rightToleft)
            {
                x = BTools.RemapValues(0, numberOfelements - 1, -endXPointLeft, endXPointLeft, currentElement);
            }
            else
            {
                x = BTools.RemapValues(0, numberOfelements - 1, endXPointLeft, -endXPointLeft, currentElement);
            }
            result = new Vector3(x, 0, 0);
            return result;
        }
        public static bool LineLineIntersection(out Vector3 intersection, Vector3 linePoint1,
            Vector3 lineVec1, Vector3 linePoint2, Vector3 lineVec2)
        {

            Vector3 lineVec3 = linePoint2 - linePoint1;
            Vector3 crossVec1and2 = Vector3.Cross(lineVec1, lineVec2);
            Vector3 crossVec3and2 = Vector3.Cross(lineVec3, lineVec2);

            float planarFactor = Vector3.Dot(lineVec3, crossVec1and2);

            //is coplanar, and not parallel
            if (Mathf.Abs(planarFactor) < 0.0001f
                && crossVec1and2.sqrMagnitude > 0.0001f)
            {
                float s = Vector3.Dot(crossVec3and2, crossVec1and2) / crossVec1and2.sqrMagnitude;
                intersection = linePoint1 + (lineVec1 * s);
                return true;
            }
            else
            {
                intersection = Vector3.zero;
                return false;
            }
        }
        public static Vector3 QuadraticBezierCurve(float t, Vector3 start, Vector3 height, Vector3 finish)
        {
            // B(t) = (1-t)2P0 + 2(1-t)tP1 + t2P2

            float oneMinusT = 1 - t;
            float oneMinusTSqrd = oneMinusT * oneMinusT;
            float tiSqrd = t * t;
            Vector3 result = oneMinusTSqrd * start + 2 * oneMinusT * t * height + tiSqrd * finish;
            return result;
        }
        public static void DebugText(string message)
        {
            if (Application.isEditor)
                Debug.Log($"<color=" + "red" + ">" + "#" + "</color>" + "<color=" + "white" + ">" + " " + Application.productName + "_" + message + "</color>");
        }
        public static void DebugText(string message, object sender = null)
        {
            if (Application.isEditor)
            {
                if (sender != null)
                {
                    Debug.Log("<color=" + "red" + ">" + "#" + "</color>" + "<color=" + "white" + ">" + " " + Application.productName + "_" + message + "  sender: " + sender + "</color>");
                }
                else
                {
                    Debug.Log("<color=" + "red" + ">" + "#" + "</color>" + "<color=" + "white" + ">" + " " + Application.productName + "_" + message + "</color>");
                }
            }

        }
        public static void DebugText(string message, string color, object sender = null)
        {
            if (Application.isEditor)
            {
                if (sender != null)
                {
                    Debug.Log("<color=" + color + ">" + "#" + "</color>" + "<color=" + color + ">" + " " + Application.productName + "_" + message + "  sender: " + sender + "</color>");
                }
                else
                {
                    Debug.Log("<color=" + color + ">" + "#" + "</color>" + "<color=" + color + ">" + " " + Application.productName + "_" + message + "</color>");
                }
            }

        }
        /// <summary>
        /// Returns the full hierarchy path of the given GameObject.
        /// </summary>
        /// <param name="gameObject">The GameObject to retrieve the path for.</param>
        /// <returns>A string representing the hierarchy path.</returns>
        public static string GetPath(GameObject gameObject)
        {
            if (gameObject == null)
            {
                return "Null GameObject!";
            }

            string path = gameObject.name;
            Transform current = gameObject.transform.parent;

            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }

            return path;
        }
        public static bool RandomPositionOnNavmesh(Vector3 sourcePosition, out Vector3 hitPos)
        {
            Vector2 randomPoint = Random.insideUnitCircle;
            Vector3 samplePoint = sourcePosition + new Vector3(randomPoint.x, 0, randomPoint.y) * Random.Range(0, 120f);
            NavMeshHit navHit;
            if (NavMesh.SamplePosition(samplePoint, out navHit, 50f, NavMesh.AllAreas))
            {
                hitPos = navHit.position;
                return true;
            }
            else
            {
                hitPos = sourcePosition;
                return false;
            }

        }
        #region Rotate towards using torque

        // private void RotateShooter()
        // {
        //     Vector3 directionToPlayer = GameControl.thePlayer.transform.position - roboBodyRigid.transform.position;
        //     //Quaternion newRotation = Quaternion.LookRotation(directionToPlayer * Time.deltaTime);
        //     float angleDifference = Vector3.Angle(roboBodyRigid.transform.forward, directionToPlayer);
        //     angleDifferenceInfo = angleDifference;
        //     Vector3 cross = Vector3.Cross(roboBodyRigid.transform.forward, directionToPlayer);
        //     roboBodyRigid.AddTorque(cross * angleDifference * torqueForce, ForceMode.Force);
        // }
        // private void RotateHips()
        // {
        //     Vector3 directionToPlayer = GameControl.thePlayer.transform.position - roboBodyHips.transform.position;
        //     //Quaternion newRotation = Quaternion.LookRotation(directionToPlayer * Time.deltaTime);
        //     float angleDifference = Vector3.Angle(roboBodyHips.transform.forward, directionToPlayer);
        //     Vector3 cross = Vector3.Cross(roboBodyHips.transform.forward, directionToPlayer);
        //     roboBodyHips.AddTorque(cross * angleDifference * (torqueForce * 2), ForceMode.Force);
        // }

        #endregion
        public static float PerlinNoiseRandomizator(float time)
        {
            return Mathf.PerlinNoise(time + 0.2f, time);
        }
        public static Vector3 GetTerrainPosition(Vector3 pos, LayerMask layer)
        {
            //Debug.DrawRay(new Vector3(pos.x, 50f, pos.z), Vector3.down, Color.blue, 20f);
            if (Physics.Raycast(new Vector3(pos.x, 50f, pos.z), Vector3.down, out RaycastHit hitinfo, 2000f, layer))
            {
                return hitinfo.point;
            }
            return pos;
        }
        public static Quaternion RotateMyAxisWithThisDirection(Vector3 directionTOMatch, Vector3 axisToMatchWithDirection, Transform rotatedObject)
        {

            #region OldRotationExamples
            // Vector3 directionToHitpoint = rotateTowardsMe.transform.position - gameObject.transform.position;
            // float angleDifference = Vector3.Angle(gameObject.transform.forward, directionToHitpoint);
            // Vector3 cross = Vector3.Cross(gameObject.transform.forward, directionToHitpoint);
            // Quaternion tmp = Quaternion.FromToRotation(gameObject.transform.forward, cross * angleDifference);
            // Quaternion tmp = Quaternion.FromToRotation(gameObject.transform.forward, rotateTowardsMe.transform.position);

            // gameObject.transform.rotation = Quaternion.Euler(tmp.x, rotateTowardsMe.transform.rotation.y, 0f);
            //Which axis to match the direction towards game object
            //Quaternion fromToROtation = Quaternion.FromToRotation(fromRotationAxis, rotateTowardsMe.transform.position - gameObject.transform.position);  
            #endregion


            //direction from object
            // Debug.DrawRay(rotatedObject.position, directionTOMatch * 15f, Color.white);
            Debug.DrawRay(rotatedObject.position, (rotatedObject.position + axisToMatchWithDirection) * 15f, Color.blue);

            Vector3 crossDirection = Vector3.Cross(directionTOMatch, axisToMatchWithDirection);

            Debug.DrawRay(rotatedObject.position, crossDirection * 15f, Color.black);

            Quaternion fromTOCrossRotation = Quaternion.FromToRotation(axisToMatchWithDirection, crossDirection);

            return fromTOCrossRotation;

            // gameObject.transform.rotation = fromToROtation;   



            // Vector3 crossDirection = Vector3.Cross(fromRotationAxis, crossAxisMain);
            // gameObject.transform.rotation = Quaternion.FromToRotation(axisFromTOMatchCross, crossDirection);
        }
        public static void MatchAxisTODirection(Transform rotor, Vector3 myAxis, Vector3 toThisdirection)
        {
            Vector3 toCrosswith = Vector3.zero;
            if (myAxis.x == 1)
            {
                //choose up
                toCrosswith = rotor.up;
            }
            if (myAxis.y == 1)
            {
                toCrosswith = rotor.right;
            }
            if (myAxis.z == 1)
            {
                toCrosswith = rotor.up;
            }
            if (myAxis.x == -1)
            {
                toCrosswith = -rotor.up;
            }
            if (myAxis.y == -1)
            {
                toCrosswith = -rotor.right;
            }
            if (myAxis.z == -1)
            {
                toCrosswith = -rotor.up;
            }
            Vector3 cross1 = Vector3.Cross(toThisdirection, toCrosswith);
            //Vector3 cross2 = Vector3.Cross(cross1, toCrosswith);
            //rotor.up = Vector3.Lerp(rotor.up, -Vector3.Cross(cross1, toCrosswith), Time.deltaTime * 5f);
            rotor.up = -Vector3.Cross(cross1, toCrosswith);
        }

        public static void DirectROtation(Transform rotatedObject, Vector3 rotateTowardsMe, Vector3 crossDirectionWithme, Vector3 axisToMatchTheCross)
        {
            Vector3 rotatedTowardsMeCorrected = new Vector3(rotateTowardsMe.x, rotateTowardsMe.y, rotateTowardsMe.z);
            rotateTowardsMe = rotatedTowardsMeCorrected;
            //Debug.DrawRay(rotatedObject.position, (rotateTowardsMe - rotatedObject.position).FlattenedXY() * 15f, Color.white);
            //Debug.DrawRay(rotatedObject.position, (rotatedObject.position + crossDirectionWithme).FlattenedXY() * 15f, Color.red);


            Vector3 crossDirection = Vector3.Cross((rotateTowardsMe - rotatedObject.position), rotatedObject.forward);

            //Debug.DrawRay(rotatedObject.position, crossDirection * 15f, Color.black);

            Quaternion fromTOCrossRotation = Quaternion.FromToRotation(axisToMatchTheCross, -Vector3.Cross(crossDirection, crossDirectionWithme));

            rotatedObject.rotation = fromTOCrossRotation;
        }
        public static int[] GetRandomChunksFOrLoop(int totalNumber, int chunksNumber)
        {
            int equalRes = totalNumber / chunksNumber;
            int[] resultingArray = new int[chunksNumber];
            int current = 0;
            int next = equalRes;
            int chunkCOunter = 0;
            //Setting equals
            for (int i = 0; i < totalNumber; i++)
            {
                if (i == next)
                {
                    resultingArray[chunkCOunter] = i;
                    next += equalRes;
                    chunkCOunter++;
                    if (chunkCOunter > resultingArray.Length - 1)
                    {
                        chunkCOunter = resultingArray.Length - 1;
                    }
                    if (next + equalRes > totalNumber)
                    {
                        next = totalNumber;
                    }
                }
            }
            int hasJackpot = 0;
            next = resultingArray[1];
            current = 0;
            //Randomizing chunks
            for (int i = 0; i < resultingArray.Length - 1; i++)
            {
                if (Random.Range(0, 100) < 50)
                {
                    //Reduce next element down
                    if (i + 1 < resultingArray.Length - 1)
                    {
                        resultingArray[i + 1] = (resultingArray[i + 1] - Random.Range(1, (resultingArray[i + 1] - resultingArray[i]) - 1));
                    }
                }
            }

            return resultingArray;
        }
        public static int[] GetEqualChunks(int totalNumber, int chunksNumber)
        {
            int equalRes = totalNumber / chunksNumber;
            int[] resultingArray = new int[chunksNumber];
            int current = 0;
            int next = equalRes;
            int chunkCOunter = 0;
            //Setting equals
            for (int i = 0; i <= totalNumber; i++)
            {
                if (i == next)
                {
                    resultingArray[chunkCOunter] = i;
                    next += equalRes;
                    chunkCOunter++;
                    if (chunkCOunter > resultingArray.Length - 1)
                    {
                        chunkCOunter = resultingArray.Length - 1;
                    }
                    if (next >= totalNumber)
                    {
                        next = totalNumber;
                    }
                }
            }
            return resultingArray;
        }
        public static Vector3 ClosestPointOnLine(Vector3 vA, Vector3 vB, Vector3 vPoint)
        {
            var vVector1 = vPoint - vA;
            var vVector2 = (vB - vA).normalized;

            var d = Vector3.Distance(vA, vB);
            var t = Vector3.Dot(vVector2, vVector1);

            if (t <= 0)
                return vA;

            if (t >= d)
                return vB;

            var vVector3 = vVector2 * t;

            var vClosestPoint = vA + vVector3;

            return vClosestPoint;
        }
        public static Bounds GetMaxBoundsOmniKnowing(GameObject g)
        {
            var renderers = g.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(g.transform.position, Vector3.zero);
            var b = renderers[0].bounds;
            foreach (Renderer r in renderers)
            {
                b.Encapsulate(r.bounds);
            }
            return b;
        }
        public static Bounds GetMaxBoundsOmniKnowing(GameObject[] g)
        {
            List<Renderer> renderers = new List<Renderer>();
            for (int i = 0; i < g.Length; i++)
            {
                Renderer[] renderersInternal = g[i].GetComponentsInChildren<Renderer>();
                for (int j = 0; j < renderersInternal.Length; j++)
                {
                    if (!renderers.Contains(renderersInternal[j]))
                    {
                        renderers.Add(renderersInternal[j]);
                    }
                }
            }
            if (renderers.Count == 0) return new Bounds(g[0].transform.position, Vector3.zero);
            var b = renderers[0].bounds;
            foreach (Renderer r in renderers)
            {
                b.Encapsulate(r.bounds);
            }
            return b;
        }
        public static int GetClosestByHalvingStraightLine(Vector3[] v, Transform position, float distanceCriteria)
        {
            #region Getting closest Point by halving distance


            Vector3 closestPoint = position.position;

            float closest = 10000f;
            bool closestFound = false;
            int minItterator = 0;
            int maxItterator = v.Length - 1;
            int halfWayThrough = ((int)(maxItterator - (maxItterator - minItterator) / 2));
            while (!closestFound)
            {
                Vector3 pointHalf = v[halfWayThrough];
                Vector3 pointMax = v[maxItterator];
                Vector3 pointMin = v[minItterator];
                float distanceHalf = Vector3.Distance(position.position, pointHalf);
                float distanceMax = Vector3.Distance(position.position, pointMax);
                float distanceMin = Vector3.Distance(position.position, pointMin);

                if (maxItterator - minItterator < 3)
                {
                    closestFound = true;
                    return halfWayThrough;
                }
                if (distanceHalf <= distanceMax)
                {
                    minItterator = halfWayThrough;
                    halfWayThrough = ((int)(maxItterator - (maxItterator - minItterator) / 2));
                }
                else
                {
                    if (distanceHalf < distanceCriteria)
                    {
                        closestFound = true;
                        closestPoint = pointHalf;
                        return halfWayThrough;
                    }
                    if (distanceHalf < closest)
                    {
                        closest = distanceHalf;
                        maxItterator = halfWayThrough;
                        halfWayThrough = ((int)(maxItterator - (maxItterator - minItterator) / 2));
                    }
                    else
                    {
                        closestFound = true;
                        closestPoint = pointHalf;
                        return halfWayThrough;
                    }
                }
            }

            return halfWayThrough;

            #endregion
        }
    }
}

public static class ExtensionMethods
{

    //public static Vector3 NavMeshRandomPosition(this NavMesh mesh)
    //{
    //    Vector2 randomPoint = Random.insideUnitCircle;
    //    Vector3 samplePoint = new Vector3(randomPoint.x, 0, randomPoint.y) * Random.Range(0, 20f);
    //    NavMeshHit navHit;
    //    NavMesh.SamplePosition(samplePoint, out navHit, 20f, -1);
    //    return navHit.position;
    //}
    //public static GameObject OnDisableCallback(this GameObject go, UnityAction callback)
    //{
    //    go.OnDestroy += ;
    //}
    //public static bool CompareMYTaggable(this GameObject go, string comparer)
    //{
    //    Taggable tgb = go.GetComponent<Taggable>();
    //    if (tgb != null && tgb.CompareMyTag(comparer))
    //    {
    //        return true;
    //    }
    //    else { return false; }
    //}

    public static bool IsInMask(this int layer, LayerMask mask)
    {
        return ((1 << layer) & mask.value) != 0;
    }
    public static int GetSelectedLayer(this LayerMask layer)
    {
        int val = (int)layer.value;
        int res = 0;
        if (val == 0)
            res = -1;
        for (int i = 0; i < 32; i++)
        {
            if ((val & (1 << i)) != 0)
                res = i;
        }
        return res;
    }
    public static void CopyValuesTo(this RectTransform source, RectTransform target)
    {
        if (source == null || target == null) return;

        target.anchoredPosition = source.anchoredPosition;
        target.anchoredPosition3D = source.anchoredPosition3D;
        target.anchorMax = source.anchorMax;
        target.anchorMin = source.anchorMin;
        target.offsetMax = source.offsetMax;
        target.offsetMin = source.offsetMin;
        target.pivot = source.pivot;
        target.sizeDelta = source.sizeDelta;
        target.localRotation = source.localRotation;
        target.localScale = source.localScale;
    }
    public static IEnumerator OnComplete(this MonoBehaviour i, UnityAction OnComplete)
    {
        OnComplete?.Invoke();
        return null;
    }
    public static IEnumerator OnCompleteDelay(this MonoBehaviour i, UnityAction OnComplete, float delay)
    {
        yield return new WaitForSeconds(delay);
        OnComplete?.Invoke();

    }
    public static Vector3 RandomDirection(this Vector3 v, Vector3 startingPoint)
    {
        Vector2 random = Random.insideUnitCircle;
        Vector3 result = startingPoint + new Vector3(random.x, startingPoint.y, random.y);
        return result;
    }
    public static Vector3 NormalizeToCardinalDirection(this Vector3 vector)
    {
        float absX = Mathf.Abs(vector.x);
        float absY = Mathf.Abs(vector.y);
        float absZ = Mathf.Abs(vector.z);

        // Find the maximum value to determine the dominant direction
        float max = Mathf.Max(absX, Mathf.Max(absY, absZ));

        if (max == absX)
        {
            return new Vector3(Mathf.Sign(vector.x), 0, 0); // Left or right
        }
        else if (max == absY)
        {
            return new Vector3(0, Mathf.Sign(vector.y), 0); // Up or down
        }
        else // max == absZ
        {
            return new Vector3(0, 0, Mathf.Sign(vector.z)); // Forward or backward
        }
    }
    public static Vector3 TakeY(this Vector3 v, Vector3 mergeFrom)
    {
        return new Vector3(v.x, mergeFrom.y, v.z);
    }
    public static Vector3 TakeZ(this Vector3 v, Vector3 mergeFrom)
    {
        return new Vector3(v.x, v.y, mergeFrom.z);
    }
    public static Vector3 TakeX(this Vector3 v, Vector3 mergeFrom)
    {
        return new Vector3(mergeFrom.x, v.y, v.z);
    }
    public static Vector2 xy(this Vector3 v)
    {
        return new Vector2(v.x, v.y);
    }
    public static Vector3 LerpMe(this Vector3 v, Vector3 final, float time)
    {
        v = Vector3.Lerp(v, final, time);
        return v;
    }

    public static Vector3 WithX(this Vector3 v, float x)
    {
        return new Vector3(x, v.y, v.z);
    }

    public static Vector3 WithY(this Vector3 v, float y)
    {
        return new Vector3(v.x, y, v.z);
    }

    public static Vector3 WithZ(this Vector3 v, float z)
    {
        return new Vector3(v.x, v.y, z);
    }

    public static Vector2 WithX(this Vector2 v, float x)
    {
        return new Vector2(x, v.y);
    }

    public static Vector2 WithY(this Vector2 v, float y)
    {
        return new Vector2(v.x, y);
    }

    public static Vector3 WithZ(this Vector2 v, float z)
    {
        return new Vector3(v.x, v.y, z);
    }
    public static Vector3 RandomizeX(this Vector3 v, float lateralMovement)
    {
        return new Vector3(Random.Range(-lateralMovement, lateralMovement), v.y, v.z);
    }
    public static Vector3 ONE(this Vector3 v)
    {
        return new Vector3(1, 1, 1);
    }
    // axisDirection - unit vector in direction of an axis (eg, defines a line that passes through zero)
    // point - the point to find nearest on line for
    public static Vector3 NearestPointOnAxis(this Vector3 axisDirection, Vector3 point, bool isNormalized = false)
    {
        if (!isNormalized) axisDirection.Normalize();
        var d = Vector3.Dot(point, axisDirection);
        return axisDirection * d;
    }

    // lineDirection - unit vector in direction of line
    // pointOnLine - a point on the line (allowing us to define an actual line in space)
    // point - the point to find nearest on line for
    public static Vector3 NearestPointOnLine(
        this Vector3 lineDirection, Vector3 point, Vector3 pointOnLine, bool isNormalized = false)
    {
        if (!isNormalized) lineDirection.Normalize();
        var d = Vector3.Dot(point - pointOnLine, lineDirection);
        return pointOnLine + (lineDirection * d);
    }
    public static Vector3 WithAddX(this Vector3 v, float x)
    {
        return new Vector3(v.x + x, v.y, v.z);
    }

    public static Vector3 WithAddY(this Vector3 v, float y)
    {
        return new Vector3(v.x, v.y + y, v.z);
    }

    public static Vector3 WithAddZ(this Vector3 v, float z)
    {
        return new Vector3(v.x, v.y, v.z + z);
    }
    public static Vector2 WithAddX(this Vector2 v, float x)
    {
        return new Vector2(v.x + x, v.y);
    }
    public static Vector2 WithAddY(this Vector2 v, float y)
    {
        return new Vector2(v.x, v.y + y);
    }
    public static Vector3 Flattened(this Vector3 vector)
    {
        return new Vector3(vector.x, 0f, vector.z);
    }
    public static Vector3 FlattenedXZ(this Vector3 vector)
    {
        return new Vector3(vector.x, 0f, vector.z);
    }
    public static Vector3 FlattenedXY(this Vector3 vector)
    {
        return new Vector3(vector.x, vector.y, 0f);
    }
    public static Vector3 FlattenedZY(this Vector3 vector)
    {
        return new Vector3(0f, vector.y, vector.z);
    }

    public static float DistanceFlat(this Vector3 origin, Vector3 destination)
    {
        return Vector3.Distance(origin.Flattened(), destination.Flattened());
    }
    /// <summary>
    /// Recursively searches for a child Transform with the exact specified name.
    /// </summary>
    /// <param name="parent">The parent Transform to start the search from.</param>
    /// <param name="name">The exact name of the child Transform to find.</param>
    /// <returns>The Transform if found; otherwise, null.</returns>
    public static Transform FindDeepChild(this Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;

            Transform result = child.FindDeepChild(name);
            if (result != null)
                return result;
        }
        return null;
    }

    /// <summary>
    /// Recursively searches for a child Transform whose name contains the specified substring.
    /// </summary>
    /// <param name="parent">The parent Transform to start the search from.</param>
    /// <param name="substring">The substring to search for within child Transform names.</param>
    /// <returns>The Transform if found; otherwise, null.</returns>
    public static Transform FindDeepChildContains(this Transform parent, string substring)
    {
        foreach (Transform child in parent)
        {
            if (child.name.Contains(substring))
                return child;

            Transform result = child.FindDeepChildContains(substring);
            if (result != null)
                return result;
        }
        return null;
    }
}