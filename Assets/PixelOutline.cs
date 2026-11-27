using UnityEngine;
using TMPro;
using RTLTMPro;

public class PixelOutline : MonoBehaviour
{
    public Color outlineColor = Color.black;
    public float thickness = 2f;   // in canvas units; match 1 font pixel
    static bool spawning;

    TMP_Text main;
    TMP_Text[] copies;
    string last;

    static readonly Vector2[] dirs = {
        new Vector2(1,0), new Vector2(-1,0), new Vector2(0,1), new Vector2(0,-1),
        new Vector2(1,1), new Vector2(-1,1), new Vector2(1,-1), new Vector2(-1,-1)
    };

    void Awake()
    {
        if (spawning) return;          // this is a clone, don't spawn more
        main = GetComponent<TMP_Text>();
        copies = new TMP_Text[dirs.Length];

        for (int i = 0; i < dirs.Length; i++)
        {
            spawning = true;
            var go = Instantiate(gameObject, transform.parent);
            spawning = false;

            Destroy(go.GetComponent<PixelOutline>());
            go.name = name + "_outline" + i;
            go.transform.SetSiblingIndex(transform.GetSiblingIndex()); // behind main

            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = ((RectTransform)transform).anchoredPosition + dirs[i] * thickness;

            var t = go.GetComponent<TMP_Text>();
            t.color = outlineColor;
            copies[i] = t;
        }
    }

    void LateUpdate()
    {
        if (copies == null) return;

        var rtl = main as RTLTextMeshPro;
        string s = rtl != null ? rtl.OriginalText : main.text;
        if (s == last) return;
        last = s;

        foreach (var c in copies)
        {
            var r = c as RTLTextMeshPro;
            if (r != null) r.text = s; else c.text = s;
        }
    }

    void OnDestroy()
    {
        if (copies == null) return;
        foreach (var c in copies) if (c) Destroy(c.gameObject);
    }
}
