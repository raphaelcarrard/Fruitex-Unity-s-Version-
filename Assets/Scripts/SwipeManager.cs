using System.Collections.Generic;
using UnityEngine;

public class SwipeManager : MonoBehaviour
{

    [Header("Swipe Settings")]
    public float minPointDistance = 0.05f;
    public float maxPoints = 32;
    public float lineSegmentsCheckWidth = 0.05f;

    [Header("Visuals")]
    public GameObject trailPrefab;
    private GameObject activeTrail;

    private List<Vector2> points = new List<Vector2>();
    private Camera mainCam;

    void Awake()
    {
        mainCam = Camera.main;
    }

    
    void Update()
    {
        #if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouse();
        #else
        HandleTouch();
        #endif
    }

    void HandleMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            BeginSwipe(ToWorld(Input.mousePosition));
        }
        else if (Input.GetMouseButtonUp(0))
        {
            EndSwipe();
        }
        else if (Input.GetMouseButton(0))
        {
            UpdateSwipe(ToWorld(Input.mousePosition));
        }
    }

    void HandleTouch()
    {
        if (Input.touchCount == 0)
        {
            return;
        }
        Touch t = Input.GetTouch(0);
        if (t.phase == TouchPhase.Began)
        {
            BeginSwipe(ToWorld(t.position));
        }
        else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
        {
            UpdateSwipe(ToWorld(t.position));
        }
        else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
        {
            EndSwipe();
        }
    }

    Vector2 ToWorld(Vector3 screenPos) => mainCam.ScreenToWorldPoint(screenPos);

    void BeginSwipe(Vector2 worldPos)
    {
        points.Clear();
        points.Add(worldPos);
        if (trailPrefab)
        {
            activeTrail = Instantiate(trailPrefab, transform);
            var tr = activeTrail.GetComponent<TrailRenderer>();
            if (tr)
            {
                tr.Clear();
            }
        }
    }

    void UpdateSwipe(Vector2 worldPos)
    {
        if (points.Count == 0)
        {
            points.Add(worldPos);
            return;
        }
        Vector2 last = points[points.Count - 1];
        if (Vector2.Distance(last, worldPos) >= minPointDistance)
        {
            points.Add(worldPos);
            if (points.Count > maxPoints)
            {
                points.RemoveAt(0);
            }
            if (activeTrail)
            {
                activeTrail.transform.position = worldPos;
            }
            if (points.Count >= 2)
            {
                Vector2 a = points[points.Count - 2];
                Vector2 b = points[points.Count - 1];
                CheckSegmentAgainstFruits(a, b);
            }
        }
    }

    void EndSwipe()
    {
        points.Clear();
        if (activeTrail)
        {
            Destroy(activeTrail);
        }
    }

    void CheckSegmentAgainstFruits(Vector2 a, Vector2 b)
    {
        Fruit[] fruits = FindObjectsOfType<Fruit>();
        foreach (Fruit fr in fruits)
        {
            if (fr == null || fr.IsSliced)
            {
                continue;
            }
            Vector2 center = fr.transform.position;
            float radius = fr.GetRadius();
            float dist = DistancePointToSegment(center, a, b);
            if (dist <= radius + lineSegmentsCheckWidth)
            {
                fr.Slice(a, b);
            }
        }
    }

    float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        Vector2 ap = p - a;
        float abLen2 = ab.sqrMagnitude;
        if (abLen2 == 0f)
        {
            return Vector2.Distance(p, a);
        }
        float t = Mathf.Clamp01(Vector2.Dot(ap, ab) / abLen2);
        Vector2 proj = a + t * ab;
        return Vector2.Distance(p, proj);
    }
}
