using System.Collections;
using System.IO;
using UnityEngine;

public sealed partial class RuralCultureDemo
{
    private IEnumerator CaptureMapInterface(string filename)
    {
        Application.runInBackground = true;
        yield return null;
        string directory = Path.GetDirectoryName(Path.GetFullPath(filename));
        Directory.CreateDirectory(directory);

        // Use actual walk-to-map transitions on flat paving, the raised bridge, and the north district.
        (int site, float heading, float pitch, float orbit, float zoom)[] cases =
        {
            (TeaSite, -34f, -18f, DefaultMapYaw, 33f), (2, 102f, 31f, 61f, 54f),
            (7, 191f, -46f, -76f, 24f)
        };
        bool passed = true;
        for (int test = 0; test < cases.Length; test++)
        {
            var (site, heading, pitch, orbit, zoom) = cases[test];
            SelectLandmark(site, false);
            EnterLandmark();
            walkYaw = heading;
            walkPitch = pitch;
            if (site == 2)
                ResetPlayerPosition(new Vector3(0f, 0f, -7f));
            if (site == TeaSite)
                for (int i = 0; i < 8; i++)
                    MovePlayer(Vector3.right, .025f);
            UpdateWalkCamera();
            Vector3 feet = player.transform.position;
            Vector3 facing = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
            mapFocus = new Vector3(feet.x - 3f, 0f, feet.z + 5f);
            mapZoom = zoom;
            mapYaw = orbit;
            ReturnToMap();

            passed &= CheckRenderedArrow(feet, facing, test == 0 ? filename : null);
            if (site == 2)
                passed &= feet.y > .5f;
        }
        if (passed)
            Debug.Log($"RURAL_DEMO_MAP_CAPTURE_PASS: matched rendered feet and facing at three locations, {Screen.width}x{Screen.height} (UI scale {UxScale:F3}).");
        else
            Debug.LogError($"RURAL_DEMO_MAP_CAPTURE_FAIL: projected feet and heading did not match at {Screen.width}x{Screen.height}.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(passed ? 0 : 1);
#else
        Application.Quit(passed ? 0 : 1);
#endif
    }

    private IEnumerator CaptureWalkthrough(string directory)
    {
        Directory.CreateDirectory(directory);
        Application.runInBackground = true;
        yield return new WaitForSecondsRealtime(1f);
        CaptureFrame(directory, "village");

        string[] names =
        {
            "ancestral-hall", "opera-stage", "stone-bridge", "north-tea-house",
            "well-court", "water-mill", "threshing-yard", "bamboo-workshop"
        };
        for (int i = 0; i < names.Length; i++)
        {
            SelectLandmark(i, false);
            EnterLandmark();
            yield return null;
            CaptureFrame(directory, names[i]);
        }

        CaptureFrom(directory, "village-street", new Vector3(-4.0f, 1.72f, 1.75f), new Vector3(-7.5f, 2.65f, 12f));
        CaptureFrom(directory, "canal-bank", new Vector3(-13f, 1.72f, -3.7f), new Vector3(1f, 1.75f, -6.1f));
        CaptureFrom(directory, "north-street", new Vector3(5.4f, 1.65f, 24.3f), new Vector3(8f, 1.9f, 33.1f));
        CaptureFrom(directory, "covered-gate", new Vector3(5.3f, 1.65f, 20.25f), new Vector3(5.8f, 1.90f, 26.3f));
        CaptureFrom(directory, "western-market", new Vector3(-8.9f, 1.67f, 28.95f), new Vector3(-18f, 1.9f, 30.5f));
        CaptureFrom(directory, "tea-frontage", new Vector3(4.9f, 1.8f, 27.45f), new Vector3(8.4f, 2.65f, 33.0f));
        CaptureFrom(directory, "architecture-tea", VillageGeometry.TeaPoint(new Vector3(-.43f, 1.76f, -6.25f)),
            VillageGeometry.TeaPoint(new Vector3(.2f, 2.52f, -.05f)));
        CaptureFrom(directory, "architecture-hall", new Vector3(-12.4f, 1.82f, 5.6f), new Vector3(-9f, 2.75f, 10f));
        CaptureFrom(directory, "bridge-landscape", new Vector3(-.2f, 2.5f, -7.1f), new Vector3(37f, 1.7f, -7.4f));
        CaptureFrom(directory, "east-valley", new Vector3(1.1f, 2.42f, -7f), new Vector3(42f, 1.5f, -6.5f));
        CaptureFrom(directory, "west-valley", new Vector3(-1.1f, 2.42f, -7f), new Vector3(-42f, 1.5f, -7.9f));
        CaptureFrom(directory, "street-props", new Vector3(5.6f, 1.2f, 29.1f), new Vector3(9.6f, 1.6f, 32.45f));
        CaptureFrom(directory, "market-cabinet", new Vector3(-13.7f, 1.64f, 28.2f), new Vector3(-19.2f, 1.3f, 26.8f));
        CaptureFrom(directory, "expansion-street", new Vector3(4.7f, 1.72f, 45f), new Vector3(6.97f, 2.25f, 53.55f));
        CaptureFrom(directory, "willow-river", new Vector3(-11.6f, 1.77f, -3.95f), new Vector3(4.9f, 1.75f, -7.12f));
        CaptureFrom(directory, "outer-woodland", new Vector3(14f, 13.5f, 63f), new Vector3(54f, 3.5f, 83f));
        CaptureFrom(directory, "street-walk-a", new Vector3(-13.5f, 1.69f, 29.15f), new Vector3(-21.2f, 2.35f, 33.8f));
        CaptureFrom(directory, "street-walk-b", new Vector3(-14.14f, 1.69f, 29.34f), new Vector3(-21.84f, 2.35f, 33.99f));
        CaptureFrom(directory, "trim-clearance", new Vector3(-16.8f, 1.72f, 28.2f), new Vector3(-18.9f, 2.35f, 24.85f));
        CaptureFrom(directory, "upper-roof-clearance", new Vector3(16.32f, 1.72f, 76.34f), new Vector3(22.25f, 2.35f, 79.44f));
        CaptureFrom(directory, "planting-main-lane", new Vector3(4.2f, 1.72f, 10f), new Vector3(4.25f, 1.70f, 17.3f));
        CaptureFrom(directory, "planting-hall", new Vector3(-2.2f, 1.70f, 17.04f), new Vector3(-5.3f, 2.75f, 15.4f));
        CaptureFrom(directory, "planting-well", new Vector3(4.45f, 1.70f, 54.9f), new Vector3(1.8f, 2.05f, 58.35f));
        CaptureFrom(directory, "planting-east-lane", new Vector3(14.1f, 1.70f, 88.5f), new Vector3(21.02f, 2.6f, 90.32f));
        yield return StartCoroutine(CaptureTeaMotion(directory));
        yield return StartCoroutine(CaptureWallSweep(Path.Combine(directory, "well-wall-motion"),
            new Vector3(4.45f, 1.70f, 54.90f), new Vector3(4.12f, 1.70f, 57.55f),
            new Vector3(2.18f, 1.25f, 56.57f), new Vector3(2.77f, 1.16f, 56.57f)));
        yield return StartCoroutine(CaptureWallSweep(Path.Combine(directory, "tea-wall-motion"),
            new Vector3(12.75f, 1.72f, 39.82f), new Vector3(16.04f, 1.72f, 40.02f),
            new Vector3(14.5f, 1.25f, 42.70f), new Vector3(14.5f, 1.15f, 42.70f)));
        Debug.Log("RURAL_WALL_MOTION_CAPTURE_PASS: wall base, end and bend sweeps at the well and tea shop.");
        Debug.Log("RURAL_DEMO_CAPTURE_PASS: walkthrough, landscape and prop inspection frames.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(0);
#else
        Application.Quit(0);
#endif
    }

    private IEnumerator CaptureTeaMotion(string directory)
    {
        string frames = Path.Combine(directory, "tea-motion");
        Directory.CreateDirectory(frames);
        for (int i = 0; i < 24; i++)
        {
            float progress = i / 23f;
            var eye = new Vector3(Mathf.Lerp(-2.55f, 2.65f, progress), 1.71f,
                -6.75f + 3.65f * Mathf.Sin(progress * Mathf.PI));
            var gaze = new Vector3(Mathf.Lerp(-1.2f, .92f, progress), Mathf.Lerp(2.28f, 3.31f, progress), -.16f);
            CaptureFrom(frames, $"frame-{i:00}", VillageGeometry.TeaPoint(eye), VillageGeometry.TeaPoint(gaze));
            yield return null;
        }
        Debug.Log("RURAL_TEA_MOTION_CAPTURE_PASS: 24 movement and turn frames.");
    }

    private IEnumerator CaptureWallSweep(string directory, Vector3 start, Vector3 end, Vector3 lookStart, Vector3 lookEnd)
    {
        Directory.CreateDirectory(directory);
        for (int i = 0; i < 20; i++)
        {
            float t = i / 19f;
            CaptureFrom(directory, $"frame-{i:00}", Vector3.Lerp(start, end, t), Vector3.Lerp(lookStart, lookEnd, t));
            yield return null;
        }
    }

    private void CaptureFrom(string directory, string filename, Vector3 position, Vector3 focus)
    {
        sceneCamera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(focus - position));
        CaptureFrame(directory, filename);
    }

    private void CaptureFrame(string directory, string filename)
    {
        Texture2D image = CaptureCameraPixels(1440, 900);
        try
        {
            File.WriteAllBytes(Path.Combine(directory, filename + ".png"), image.EncodeToPNG());
        }
        finally
        {
            Destroy(image);
        }
    }

    private Texture2D CaptureCameraPixels(int width, int height)
    {
        RenderTexture previousTarget = sceneCamera.targetTexture;
        RenderTexture previousActive = RenderTexture.active;
        RenderTexture target = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
        var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            sceneCamera.targetTexture = target;
            sceneCamera.Render();
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            return image;
        }
        catch
        {
            Destroy(image);
            throw;
        }
        finally
        {
            sceneCamera.targetTexture = previousTarget;
            RenderTexture.active = previousActive;
            RenderTexture.ReleaseTemporary(target);
        }
    }

    private bool CheckRenderedArrow(Vector3 feet, Vector3 forward, string filename)
    {
        if (mapPlayerMarker == null || !mapPlayerMarker.enabled)
            return false;

        int width = Screen.width;
        int height = Screen.height;
        Texture2D withArrow = CaptureCameraPixels(width, height);
        Texture2D withoutArrow = null;
        try
        {
            mapPlayerMarker.enabled = false;
            withoutArrow = CaptureCameraPixels(width, height);
            Color32[] marked = withArrow.GetPixels32();
            Color32[] plain = withoutArrow.GetPixels32();
            float scale = 2f * sceneCamera.orthographicSize * MapArrowSize * UxScale / height;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            bool center = ChangedNear(feet);
            bool tip = ChangedNear(feet + forward * (scale * .43f));
            bool left = ChangedNear(feet + scale * (-.28f * right - .275f * forward));
            bool rightEdge = ChangedNear(feet + scale * (.28f * right - .275f * forward));
            bool tailNotch = !ChangedNear(feet - forward * (scale * .30f));
            bool passed = center && tip && left && rightEdge && tailNotch;
            if (!passed)
                Debug.LogError($"Map pixels at {feet}, facing {forward}: center={center}, tip={tip}, rim={left}/{rightEdge}, tail={tailNotch}.");
            if (passed && filename != null)
                File.WriteAllBytes(filename, withArrow.EncodeToPNG());
            return passed;

            bool ChangedNear(Vector3 world)
            {
                Vector3 viewport = sceneCamera.WorldToViewportPoint(world);
                int x = Mathf.FloorToInt(viewport.x * width);
                int y = Mathf.FloorToInt(viewport.y * height);
                if (x < 1 || x >= width - 1 || y < 1 || y >= height - 1)
                    return false;
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int pixel = (y + dy) * width + x + dx;
                    Color32 a = marked[pixel];
                    Color32 b = plain[pixel];
                    if (Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) > 42)
                        return true;
                }
                return false;
            }
        }
        finally
        {
            mapPlayerMarker.enabled = true;
            Destroy(withArrow);
            if (withoutArrow != null)
                Destroy(withoutArrow);
        }
    }
}
