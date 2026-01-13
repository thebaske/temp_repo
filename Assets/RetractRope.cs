using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class RetractRope : MonoBehaviour
{
    [Header("Setup")]
    public Transform spoolTarget;           // Gde se kanap uvlači
    public Transform[] ropePoints;          // Sve tačke kanapa
    public float retractSpeed = 2f;         // Brzina uvlačenja

    [Header("Wiggle Settings")]
    public float wiggleAmount = 0.2f;       // Jačina pomeranja
    public float wiggleSpeed = 2f;          // Brzina pomeranja

    private LineRenderer lineRenderer;
    private bool isRetracting = false;
    private Vector3[] originalPositions;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = ropePoints.Length;

        originalPositions = new Vector3[ropePoints.Length];
        for (int i = 0; i < ropePoints.Length; i++)
            originalPositions[i] = ropePoints[i].position;
    }

    void Update()
    {
        for (int i = 0; i < ropePoints.Length; i++)
            lineRenderer.SetPosition(i, ropePoints[i].position);
    }

    public void OnSpoolTapped()
    {
        if (!isRetracting && spoolTarget != null)
            StartCoroutine(RetractFromEnd());
    }

    private IEnumerator RetractFromEnd()
    {
        isRetracting = true;

        Vector3[] startPositions = new Vector3[ropePoints.Length];
        for (int i = 0; i < ropePoints.Length; i++)
            startPositions[i] = ropePoints[i].position;

        float retractProgress = 0f;

        // UVLAČENJE KREĆE OD POSLEDNJE TAČKE (kraja) KA PRVOJ
        while (retractProgress < 1f)
        {
            retractProgress += Time.deltaTime * retractSpeed;

            // waveFront se sada širi unazad (od kraja ka početku)
            float waveFront = retractProgress * ropePoints.Length;

            for (int i = 0; i < ropePoints.Length; i++)
            {
                // računamo unazad, pa "obrćemo" indeks
                int reverseIndex = ropePoints.Length - 1 - i;

                // koliko je daleko talas uvlačenja stigao u obrnutom smeru
                float segmentProgress = Mathf.Clamp01(waveFront - i);

                // pozicija tačke – od originalne do spool pozicije
                Vector3 basePos = Vector3.Lerp(startPositions[reverseIndex], spoolTarget.position, segmentProgress);

                // blagi haotični "wiggle" koji slabi prema kraju
                float wiggleFactor = Mathf.Sin(Time.time * wiggleSpeed + reverseIndex) * (1f - segmentProgress);
                Vector3 wiggleOffset = new Vector3(
                    Mathf.PerlinNoise(Time.time + reverseIndex, 0f) - 0.5f,
                    Mathf.PerlinNoise(0f, Time.time + reverseIndex) - 0.5f,
                    Mathf.PerlinNoise(reverseIndex, Time.time) - 0.5f
                ) * wiggleAmount * wiggleFactor;

                lineRenderer.SetPosition(reverseIndex, basePos + wiggleOffset);
            }

            yield return null;
        }

        // Kada završi — svi u spool
        for (int i = 0; i < ropePoints.Length; i++)
            lineRenderer.SetPosition(i, spoolTarget.position);

        isRetracting = false;
    }

    void OnMouseDown()
    {
        OnSpoolTapped();
    }
}
