using System;
using System.Collections;
using UnityEngine;

public sealed partial class RuralCultureDemo : MonoBehaviour
{
    private enum View { Map, Walk, Detail }

    private sealed class Landmark
    {
        public readonly string Name, Symbol, Category, Summary, Story, Highlight;
        public readonly Vector3 Focal, Approach;

        public Landmark(string name, string symbol, string category, Vector3 focal, Vector3 approach,
            string summary, string story, string highlight)
        {
            Name = name; Symbol = symbol; Category = category;
            Focal = focal; Approach = approach;
            Summary = summary; Story = story; Highlight = highlight;
        }
    }

    private static readonly Landmark[] Landmarks =
    {
        new Landmark("宗祠", "祠", "礼俗与建筑", new Vector3(-9, 2.8f, 13), new Vector3(-9, 0, 6),
            "沿青石台阶登堂，了解宗祠如何组织村里的公共生活。",
            "传统村落的宗祠常用于祭祖、议事和节庆聚会。穿过入口后，前院、台阶和正厅逐层展开，让来访者循着中轴线从村巷进入公共空间。",
            "从台阶下向上看，留意屋檐、入口和院落之间的层次。"),
        new Landmark("古戏台", "戏", "节庆与表演", new Vector3(10, 2.7f, 10), new Vector3(10, 0, 4),
            "走到戏台前，认识乡村节庆中的集中观演空间。",
            "乡村的戏台常在节庆时成为集体活动的中心。抬高的台面让远处的人也能看清表演，台前空地则能随着活动在观演、集会和日常通行之间切换。",
            "站到台前空地，观察抬高的台面和敞开的正面如何把视线引向舞台。"),
        new Landmark("石拱桥", "桥", "水系与交通", new Vector3(0, 1.0f, -7), new Vector3(0, 0, -4),
            "从水岸回望石桥，理解村路与水系的连接方式。",
            "桥让被水道分隔的步行路线连续起来。传统石拱将荷载沿拱圈传到两岸桥台，桥下的孔洞可以留给水流。桥头也是看清河道与村路关系的位置。",
            "沿桥头转身观察，找一找拱脚与两岸石砌桥台的位置关系。"),
        new Landmark("北街茶铺", "茶", "商贸与日常", new Vector3(8f, 2.35f, 33.1f), new Vector3(8f, 0f, 28.8f),
            "穿过石门走进北街，看看临街茶铺怎样为行人提供歇脚的地方。",
            "旧时乡镇的茶铺常开在行人来往的街巷。船工、脚夫和赶集的人可以在这里喝茶歇脚，也会等同伴、问路或交换消息。临街的檐廊让铺面和街道连在一起，下雨时仍能招待过路的人。",
            "在檐下回望街道，观察铺面、柜台与行路空间如何衔接。"),
        new Landmark("石井院", "井", "取水与聚落", new Vector3(0f, 1.05f, 54.2f), new Vector3(3.8f, 0f, 52.4f),
            "从街巷进入石井院，看看一口井怎样组织周围的日常生活。",
            "在依赖井水的聚落里，取水是反复发生的日常活动。井沿保护井口，周围的石地便于清扫排水，也留出提桶、等候和转身的地方。街巷通向井院，人们提水的路线也把不同住家的门户连在一起。",
            "绕井台走一圈，看井沿、铺地和进出院子的巷口各承担什么作用。"),
        new Landmark("水碓坊", "碓", "水力与加工", new Vector3(-14f, 1.65f, 67.25f), new Vector3(-11.5f, 0f, 64.1f),
            "沿水边找一找，当地人怎样把水流用在谷物加工上。",
            "水碓是一种借水力捣谷的装置。水流带动水轮，轮轴上的拨件反复拨动碓杆，使碓头抬起后落到臼里。到了坊外，再看水道、机具和屋子的相对位置，就能理解为什么作坊多依水布置。",
            "从陆路一侧观察水轮和作坊，试着沿水流方向找出动力传递的顺序。"),
        new Landmark("晒谷场", "晒", "农事与季节", new Vector3(.1f, 1.2f, 85.8f), new Vector3(-4.3f, 0f, 83.8f),
            "走到开敞场地，了解收获后的谷物如何摊开和翻晒。",
            "谷物收回后需要及时干燥。晴天把谷粒摊薄、按时翻动，可以帮助水分散去。晒场既要有充足日照，也要留出搬运的通道。雨将至时，晒谷的人会把谷粒归拢，移到有遮盖的地方。",
            "比较场地中央和边缘，找出适合摊晒、搬运及临时避雨的位置。"),
        new Landmark("竹编作坊", "竹", "手艺与材料", new Vector3(13f, 1.8f, 97.8f), new Vector3(10.4f, 0f, 94.15f),
            "从篓筐和竹篾认识一件竹器从材料到成形的过程。",
            "制作者先把竹材劈开，再削出宽窄合适的篾条。篾条上下穿压，逐渐编出器底和侧壁，最后收边定形。竹筐、筛子等日常器具的疏密和形状取决于它们要盛放或筛选什么。",
            "观察一件竹器的底、壁和口沿，看看篾条在不同位置的走向是否一样。")
    };

    private const float DefaultMapYaw = -13f;
    private const float MapPitch = 51f;
    private const float WalkSpeed = 4f;
    private const float NorthStreetGateZ = 22.3f;
    private const int TeaSite = 3;
    private static readonly Vector3 OverviewCenter = new Vector3(0f, 0f, (VillageGeometry.SouthLimit + VillageGeometry.NorthLimit) * .5f);
    private static readonly Vector3 DefaultWalkPosition = new Vector3(0f, 0f, 2f);

    private readonly bool[] visited = new bool[Landmarks.Length];

    private Camera sceneCamera;
    private CharacterController player;
    private VillageAudio villageAudio;
    private VillageTreeClearance.ClearanceReport treeClearance;
    private View currentView = View.Map;
    private int selection;
    private int detailIndex;
    private Vector3 mapFocus;
    private float mapZoom;
    private float mapYaw = DefaultMapYaw;
    private float walkYaw;
    private float walkPitch;
    private float verticalSpeed;
    private bool hasWalkPosition;
    private bool mouseCaptured;
    private bool draggingMap;
    private bool captureMode;
    private bool walkFog;
    private float walkFogDensity;
    private Vector2 dragFrom;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (FindAnyObjectByType<RuralCultureDemo>() == null)
            new GameObject("古村文化展示").AddComponent<RuralCultureDemo>();
    }

    private void Start()
    {
        // On desktop, present in step with the display instead of using a software frame cap.
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = -1;
        QualitySettings.shadowDistance = 92f;
        QualitySettings.shadowCascades = 4;
        QualitySettings.antiAliasing = 4;
        var root = new GameObject("古村场景");
        root.transform.SetParent(transform);
        var footing = root.AddComponent<VillageFooting>();
        LoadPresentationFonts();
        VillageTreeClearance.Reset();
        VillageGeometry.Build(root.transform);
        VillageFoliage.Build(root.transform);
        VillageStreetDressing.Build(root.transform);
        treeClearance = VillageTreeClearance.Resolve(root.transform);
        VillageBackdrop.Build(root.transform);
        CreateVillageSigns(root.transform);

        var body = new GameObject("漫游玩家");
        body.transform.SetParent(transform);
        player = body.AddComponent<CharacterController>();
        player.height = 1.7f;
        player.radius = 0.28f;
        player.center = new Vector3(0, 0.85f, 0);
        player.stepOffset = 0.32f;
        player.slopeLimit = 53f;

        sceneCamera = new GameObject("展示相机").AddComponent<Camera>();
        sceneCamera.transform.SetParent(transform);
        sceneCamera.clearFlags = CameraClearFlags.Skybox;
        sceneCamera.nearClipPlane = 0.14f;
        sceneCamera.farClipPlane = 325f;
        sceneCamera.fieldOfView = 64f;
        sceneCamera.allowHDR = true;
        sceneCamera.renderingPath = RenderingPath.Forward;
        sceneCamera.gameObject.AddComponent<AudioListener>();
        CreateMapPlayerMarker();

        string[] args = Environment.GetCommandLineArgs();
        int capture = Array.IndexOf(args, "-ruralDemoCapture");
        int mapCapture = Array.IndexOf(args, "-ruralDemoMapCapture");
        bool smokeCheck = Array.IndexOf(args, "-ruralDemoSmoke") >= 0;
        var sound = new GameObject("古镇配乐与脚步声");
        sound.transform.SetParent(transform, false);
        villageAudio = sound.AddComponent<VillageAudio>();
        villageAudio.Initialize(footing, capture >= 0 || mapCapture >= 0 || smokeCheck);

        SetOutdoorLighting();
        walkFog = RenderSettings.fog;
        walkFogDensity = RenderSettings.fogDensity;
        Physics.SyncTransforms();
        ResetMapFraming();
        ReturnToMap();

        if (capture >= 0 && capture + 1 < args.Length)
        {
            captureMode = true;
            StartCoroutine(CaptureWalkthrough(args[capture + 1]));
        }
        else if (mapCapture >= 0 && mapCapture + 1 < args.Length)
        {
            captureMode = true;
            StartCoroutine(CaptureMapInterface(args[mapCapture + 1]));
        }
        else if (smokeCheck)
            StartCoroutine(RunSmokeCheck());
    }

    private void Update()
    {
        if (sceneCamera == null || captureMode)
            return;

        if (Input.GetKeyDown(KeyCode.B))
            villageAudio.ToggleMusic();

        switch (currentView)
        {
            case View.Map:
                UpdateMapInput();
                break;
            case View.Walk:
                UpdateWalk();
                break;
            case View.Detail:
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E))
                    CloseDetail();
                else if (Input.GetKeyDown(KeyCode.M))
                    ReturnToMap();
                break;
        }
    }

    private void UpdateMapInput()
    {
        if (Input.GetKeyDown(KeyCode.M) && hasWalkPosition)
        {
            ContinueWalking();
            return;
        }
        for (int i = 0; i < Landmarks.Length; i++)
        {
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)) || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + i)))
                SelectLandmark(i, true);
        }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            EnterLandmark();
            return;
        }

        Vector2 mouse = Input.mousePosition;
        if (CanOperateMap(mouse))
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
                SetMapZoom(mapZoom * Mathf.Pow(.9f, scroll));
            if (Input.GetMouseButtonDown(1))
            {
                draggingMap = true;
                dragFrom = mouse;
            }
        }

        if (!Input.GetMouseButton(1))
            draggingMap = false;
        if (draggingMap)
        {
            Vector2 travel = mouse - dragFrom;
            dragFrom = mouse;
            mapYaw += travel.x * 0.24f;
            float distancePerPixel = mapZoom * 2f / Mathf.Max(Screen.height, 1);
            Vector3 forward = Vector3.ProjectOnPlane(sceneCamera.transform.forward, Vector3.up).normalized;
            mapFocus -= forward * (travel.y * distancePerPixel);
            mapFocus.x = Mathf.Clamp(mapFocus.x, -25f, 25f);
            mapFocus.z = Mathf.Clamp(mapFocus.z, VillageGeometry.SouthLimit + 4f, VillageGeometry.NorthLimit - 4f);
        }
        UpdateMapCamera();
    }

    private void SelectLandmark(int index, bool refocus)
    {
        selection = index;
        if (refocus)
        {
            Vector3 point = Landmarks[index].Focal;
            float zoomRatio = Mathf.InverseLerp(18f, OverviewZoomForWindow(), mapZoom);
            float focusStrength = Mathf.Lerp(.95f, .4f, zoomRatio);
            mapFocus = Vector3.Lerp(OverviewCenter, new Vector3(point.x, 0f, point.z), focusStrength);
            UpdateMapCamera();
        }
    }

    private void SetMapZoom(float size)
    {
        mapZoom = Mathf.Clamp(size, 12f, OverviewZoomForWindow() * 1.3f);
        UpdateMapCamera();
    }

    private void ResetMapFraming()
    {
        mapFocus = OverviewCenter;
        mapYaw = DefaultMapYaw;
        mapZoom = OverviewZoomForWindow();
        UpdateMapCamera();
    }

    private float OverviewZoomForWindow()
    {
        const float marginAndBuildingHeight = 5f;
        float halfWidth = VillageGeometry.HalfWidth;
        float halfLength = (VillageGeometry.NorthLimit - VillageGeometry.SouthLimit) * .5f;
        float yaw = Mathf.Abs(DefaultMapYaw) * Mathf.Deg2Rad;
        float screenX = Mathf.Cos(yaw) * halfWidth + Mathf.Sin(yaw) * halfLength;
        float depth = Mathf.Sin(yaw) * halfWidth + Mathf.Cos(yaw) * halfLength;
        float screenY = Mathf.Sin(MapPitch * Mathf.Deg2Rad) * depth + marginAndBuildingHeight;
        float usableWidth = Mathf.Max(.25f, (MapPanel().xMin - 32f) / CanvasWidth);
        float usableHeight = Mathf.Max(.4f, 1f - 190f / CanvasHeight);
        float aspect = Mathf.Max(.3f, sceneCamera.aspect);
        return Mathf.Max(screenX / (aspect * usableWidth), screenY / usableHeight);
    }

    private void UpdateMapCamera()
    {
        Quaternion rotation = Quaternion.Euler(MapPitch, mapYaw, 0f);
        float panelFraction = Mathf.Clamp01(1f - MapPanel().xMin / CanvasWidth);
        float horizontalOffset = mapZoom * sceneCamera.aspect * panelFraction;
        Vector3 center = mapFocus + (rotation * Vector3.right) * horizontalOffset;
        sceneCamera.transform.SetPositionAndRotation(center - (rotation * Vector3.forward) * 124f, rotation);
        sceneCamera.orthographicSize = mapZoom;
        UpdateMapPlayerMarker();
    }

    private void ReturnToMap()
    {
        if (hasWalkPosition && currentView != View.Map)
            RememberMapPlayerPose();
        currentView = View.Map;
        draggingMap = false;
        SetMouseCapture(false);
        RenderSettings.fog = walkFog;
        RenderSettings.fogDensity = Mathf.Min(.0065f, walkFogDensity * .3f);
        sceneCamera.orthographic = true;
        UpdateMapCamera();
        if (hasWalkPosition && !TryGetVisibleMapPlayer(out _))
        {
            mapFocus = new Vector3(mapPlayerFeet.x, 0f, mapPlayerFeet.z);
            UpdateMapCamera();
        }
    }

    private void EnterLandmark()
    {
        Landmark site = Landmarks[selection];
        ResetPlayerPosition(site.Approach);
        Vector3 bearing = site.Focal - site.Approach;
        walkYaw = Mathf.Atan2(bearing.x, bearing.z) * Mathf.Rad2Deg;
        walkPitch = 0;
        hasWalkPosition = true;
        ContinueWalking();
    }

    private void ContinueWalking()
    {
        currentView = View.Walk;
        draggingMap = false;
        RenderSettings.fog = walkFog;
        RenderSettings.fogDensity = walkFogDensity;
        sceneCamera.orthographic = false;
        UpdateMapPlayerMarker();
        SetMouseCapture(true);
        UpdateWalkCamera();
    }

    private void ResetPlayerPosition(Vector3 position)
    {
        villageAudio?.ResetFootsteps();
        player.enabled = false;
        if (Physics.Raycast(position + Vector3.up * 3f, Vector3.down, out RaycastHit ground, 6f))
            position.y = ground.point.y;
        player.transform.position = position + Vector3.up * 0.06f;
        player.enabled = true;
        verticalSpeed = 0;
    }

    private void UpdateWalk()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            ReturnToMap();
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetMouseCapture(!mouseCaptured);
            return;
        }
        if (!mouseCaptured)
            return;

        int nearbyLandmark = NearbyLandmark();
        if (nearbyLandmark >= 0 && Input.GetKeyDown(KeyCode.E))
        {
            OpenDetail(nearbyLandmark);
            return;
        }

        walkYaw += Input.GetAxisRaw("Mouse X") * 2.6f;
        walkPitch = Mathf.Clamp(walkPitch - Input.GetAxisRaw("Mouse Y") * 2.6f, -74f, 74f);
        float side = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
        float forward = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
        Vector3 movement = Quaternion.Euler(0, walkYaw, 0) * Vector3.ClampMagnitude(new Vector3(side, 0, forward), 1f);
        MovePlayer(movement, Time.deltaTime);
        UpdateWalkCamera();
    }

    private void MovePlayer(Vector3 direction, float deltaTime)
    {
        Vector3 previous = player.transform.position;
        verticalSpeed = player.isGrounded && verticalSpeed < 0 ? -1.5f : Mathf.Max(-12f, verticalSpeed - 20f * deltaTime);
        player.Move((direction * WalkSpeed + Vector3.up * verticalSpeed) * deltaTime);
        Vector3 position = player.transform.position;
        if (position.y < -4f || Mathf.Abs(position.x) > VillageGeometry.HalfWidth + 1f ||
            position.z < VillageGeometry.SouthLimit - 1f || position.z > VillageGeometry.NorthLimit + 1f)
        {
            ResetPlayerPosition(DefaultWalkPosition);
            return;
        }

        villageAudio?.TrackFootsteps(previous, position, player.isGrounded, deltaTime);
    }

    private void UpdateWalkCamera()
    {
        sceneCamera.transform.SetPositionAndRotation(player.transform.position + Vector3.up * 1.56f,
            Quaternion.Euler(walkPitch, walkYaw, 0));
    }

    private int NearbyLandmark()
    {
        int nearest = -1;
        float best = 16f;
        for (int i = 0; i < Landmarks.Length; ++i)
        {
            Vector3 approach = Landmarks[i].Approach;
            Vector3 point = Landmarks[i].Focal;
            Vector3 position = player.transform.position;
            float distance = Mathf.Min(PlanarDistanceSquared(position, approach), PlanarDistanceSquared(position, point));
            if (distance < best)
            {
                best = distance;
                nearest = i;
            }
        }
        return nearest;
    }

    private static float PlanarDistanceSquared(Vector3 a, Vector3 b)
    {
        float x = a.x - b.x;
        float z = a.z - b.z;
        return x * x + z * z;
    }

    private void OpenDetail(int index)
    {
        detailIndex = index;
        visited[index] = true;
        currentView = View.Detail;
        SetMouseCapture(false);
    }

    private void CloseDetail()
    {
        currentView = View.Walk;
        SetMouseCapture(true);
    }

    private void SetMouseCapture(bool capture)
    {
        mouseCaptured = capture;
        if (!capture)
            villageAudio?.ResetFootsteps();
        if (captureMode)
            return;
        Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !capture;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused && mouseCaptured)
            SetMouseCapture(false);
    }

    private void OnDestroy()
    {
        if (mouseCaptured)
            SetMouseCapture(false);
        ReleaseInterface();
        ReleaseMapPlayerMarker();
        ReleaseOutdoorLighting();
    }

    private IEnumerator RunSmokeCheck()
    {
        yield return null;
        bool framePacingReady = QualitySettings.vSyncCount == 1 && Application.targetFrameRate == -1;
        bool typographyReady = HasGlyphs(brushFont, "溪桥古镇宗祠戏台北街茶铺") && HasGlyphs(chineseFont, "沙盘讲解漫游石拱桥参观");
        foreach (Landmark site in Landmarks)
            typographyReady &= HasGlyphs(brushFont, site.Name + site.Symbol)
                && HasGlyphs(chineseFont, site.Name + site.Category + site.Summary + site.Story + site.Highlight);
        bool mapNavigationReady = Landmarks.Length == 8 && MapSiteCardsFit()
            && !TryGetVisibleMapPlayer(out _) && mapPlayerMarker != null && !mapPlayerMarker.enabled;
        Transform ridges = transform.Find("古村场景/镇外山景");
        Transform sideTerrain = transform.Find("古村场景/镇外东西坡地");
        LODGroup[] importedTrees = GetComponentsInChildren<LODGroup>();
        int willowCount = 0;
        foreach (LODGroup tree in importedTrees)
            if (tree.name == "河岸垂柳" && tree.lodCount == 3)
                willowCount++;
        int importedParts = CountImportedArchitecture(out bool importedRoof);
        bool environmentReady = ridges != null && ridges.childCount == 5 && importedTrees.Length >= 145 && willowCount >= 12;
        bool buildingMapsReady = HasBuildingMap("Plaster", 4096) && HasBuildingMap("Roof", 4096)
            && HasBuildingMap("Timber", 2048) && HasBuildingMap("Masonry", 2048);
        int completeBuildings = CountCompleteBuildings();
        Transform teaPlaque = transform.Find("古村场景/北街茶铺");
        bool plaqueDepthReady = teaPlaque != null && teaPlaque.GetComponent<MeshRenderer>()?.sharedMaterial?.shader.name
            == "Rural/Village Plaque Text";
        bool freestandingWallsReady = CheckFreestandingWalls();
        bool riverValleyReady = sideTerrain != null && sideTerrain.Find("两端回弯的河道") != null
            && HasValleyBanks(sideTerrain.Find("东侧坡地")) && HasValleyBanks(sideTerrain.Find("西侧坡地"));
        var footing = GetComponentInChildren<VillageFooting>();
        bool audioReady = villageAudio != null && villageAudio.IsReady && footing != null
            && footing.At(new Vector3(0f, .02f, 2.2f)) == VillageFooting.Surface.Stone
            && footing.At(new Vector3(30f, 0f, -23f)) == VillageFooting.Surface.Earth
            && footing.At(new Vector3(10f, .73f, 10f)) == VillageFooting.Surface.Wood;
        bool passed = framePacingReady && typographyReady && mapNavigationReady && environmentReady && riverValleyReady && buildingMapsReady
            && freestandingWallsReady && plaqueDepthReady && completeBuildings >= 7 && importedRoof && importedParts >= 12 && audioReady
            && sceneCamera.orthographic && currentView == View.Map;
        if (!framePacingReady)
            Debug.LogError($"Unexpected frame pacing: vSyncCount={QualitySettings.vSyncCount}, targetFrameRate={Application.targetFrameRate}.");
        if (!typographyReady)
            Debug.LogError("Embedded handwriting fonts failed the Chinese glyph check.");
        if (!mapNavigationReady)
            Debug.LogError("The eight site cards do not fit inside the overview at the current resolution.");
        if (!environmentReady)
            Debug.LogError($"Photographic ridges or imported trees are missing. Ridges: {ridges?.childCount ?? 0}, LOD trees: {importedTrees.Length}, willows: {willowCount}.");
        if (!riverValleyReady)
            Debug.LogError("The east or west valley meshes or curving river are missing.");
        if (!buildingMapsReady)
            Debug.LogError("The 2K or 4K scanned building textures are missing or were downscaled during import.");
        if (!plaqueDepthReady)
            Debug.LogError("Village plaques are missing their depth-tested text shader.");
        if (completeBuildings < 7)
            Debug.LogError($"Only {completeBuildings} complete architectural models loaded.");
        if (!importedRoof || importedParts < 12)
            Debug.LogError($"Imported architecture is missing: {importedParts} mesh parts; tile roof {importedRoof}.");
        if (!audioReady)
            Debug.LogError("The music loop, footstep samples or their floor assignments failed the in-game check.");
        villageAudio.ToggleMusic();
        passed &= !villageAudio.MusicEnabled;
        villageAudio.ToggleMusic();
        passed &= villageAudio.MusicEnabled;
        for (int i = 0; i < Landmarks.Length; ++i)
        {
            SelectLandmark(i, true);
            EnterLandmark();
            passed &= !sceneCamera.orthographic && currentView == View.Walk && NearbyLandmark() == i;
            OpenDetail(i);
            passed &= currentView == View.Detail && visited[i] && !mouseCaptured;
            CloseDetail();
            passed &= currentView == View.Walk && mouseCaptured;
            ReturnToMap();
            passed &= currentView == View.Map && sceneCamera.orthographic && !mouseCaptured
                && TryGetVisibleMapPlayer(out _) && mapPlayerMarker != null && mapPlayerMarker.enabled;
        }
        bool playerArrowReady = CheckMapPlayerDirection();
        if (!playerArrowReady)
            Debug.LogError("The player arrow lost its world position, facing or heading after rotating the map.");
        passed &= playerArrowReady;
        passed &= CheckTreeClearance();
        int beforeStationary = villageAudio.StepsPlayed;
        for (int i = 0; i < 10; i++)
            MovePlayer(Vector3.zero, .05f);
        bool quietWhenStationary = villageAudio.StepsPlayed == beforeStationary;
        passed &= CanWalkToNorthStreet();
        int routeSteps = villageAudio.StepsPlayed - beforeStationary;
        if (!quietWhenStationary || routeSteps < 5)
        {
            Debug.LogError($"Footstep cadence failed: stationary silence {quietWhenStationary}, walking steps {routeSteps}.");
            passed = false;
        }

        if (passed)
            Debug.Log($"RURAL_DEMO_SMOKE_PASS: {importedTrees.Length} imported LOD trees including {willowCount} willows, {completeBuildings} complete architectural models and 2K/4K textures, both river valleys, embedded Chinese fonts, {Landmarks.Length} stories, looped music, a position and facing arrow, and {routeSteps} grounded footsteps to the tea shop and every upper-town site.");
        else
            Debug.LogError("RURAL_DEMO_SMOKE_FAIL");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(passed ? 0 : 1);
#else
        Application.Quit(passed ? 0 : 1);
#endif
    }

    private static bool HasBuildingMap(string surface, int resolution)
    {
        string path = "RuralRealism/" + surface;
        Texture2D color = Resources.Load<Texture2D>(path + "/BaseColor");
        Texture2D normal = Resources.Load<Texture2D>(path + "/Normal");
        return color != null && color.width == resolution && color.height == resolution
            && normal != null && normal.width == resolution && normal.height == resolution;
    }

    private int CountCompleteBuildings()
    {
        int count = 0;
        foreach (Transform item in GetComponentsInChildren<Transform>())
        {
            if (item.name.StartsWith("外部构件·完整", StringComparison.Ordinal) && item.GetComponentInChildren<MeshRenderer>() != null)
                count++;
        }
        return count;
    }

    private bool CheckMapPlayerDirection()
    {
        if (mapPlayerMarker == null)
            return false;

        ContinueWalking();
        walkYaw = 132f;
        walkPitch = 37f;
        UpdateWalkCamera();
        Vector3 walkPosition = player.transform.position;
        Vector3 walkFacing = Vector3.ProjectOnPlane(sceneCamera.transform.forward, Vector3.up).normalized;
        ReturnToMap();
        Transform arrow = mapPlayerMarker.transform;
        bool poseValid = mapPlayerMarker.enabled && Vector3.SqrMagnitude(arrow.position - walkPosition) < .00001f
            && Vector3.Dot(arrow.forward, walkFacing) > .9999f;

        mapYaw += 75f;
        UpdateMapCamera();
        bool cameraValid = Vector3.SqrMagnitude(arrow.position - walkPosition) < .00001f
            && Vector3.Dot(arrow.forward, walkFacing) > .9999f;

        ContinueWalking();
        Vector3 horizontal = Vector3.ProjectOnPlane(sceneCamera.transform.forward, Vector3.up).normalized;
        bool resumed = !mapPlayerMarker.enabled && !sceneCamera.orthographic
            && (walkPosition - player.transform.position).sqrMagnitude < .001f && Vector3.Dot(horizontal, walkFacing) > .999f;
        ReturnToMap();
        return poseValid && cameraValid && resumed;
    }

    private static bool HasValleyBanks(Transform side)
    {
        return side != null && side.Find("北岸起伏草坡")?.GetComponent<MeshFilter>()?.sharedMesh != null
            && side.Find("南岸起伏草坡")?.GetComponent<MeshFilter>()?.sharedMesh != null;
    }

    private int CountImportedArchitecture(out bool hasRoof)
    {
        int count = 0;
        hasRoof = false;
        foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>())
        {
            Transform item = filter.transform.parent;
            if (item == null || filter.sharedMesh == null || !item.name.StartsWith("外部构件·", StringComparison.Ordinal))
                continue;

            count++;
            hasRoof |= item.name == "外部构件·小青瓦屋面";
        }
        return count;
    }

    private static bool HasGlyphs(Font font, string sample)
    {
        if (font == null)
            return false;
        foreach (char glyph in sample)
        {
            if (!font.HasCharacter(glyph))
                return false;
        }
        return true;
    }

    private bool CanWalkToNorthStreet()
    {
        const float movementStep = .025f;
        Vector3[] route =
        {
            new Vector3(4.8f, 0f, 7f),
            new Vector3(4.8f, 0f, 19f),
            new Vector3(5.4f, 0f, NorthStreetGateZ),
            new Vector3(5.4f, 0f, 25.6f),
            Landmarks[TeaSite].Approach,
            new Vector3(5.25f, 0f, 28.1f),
            new Vector3(2.62f, 0f, 29f),
            new Vector3(2.62f, 0f, 40.1f),
            new Vector3(2.62f, 0f, 42.5f),
            new Vector3(4.6f, 0f, 45f),
            new Vector3(6.85f, 0f, 49f),
            new Vector3(6.7f, 0f, 53.6f),
            Landmarks[4].Approach,
            new Vector3(6.7f, 0f, 53.6f),
            new Vector3(4.95f, 0f, 57.5f),
            new Vector3(1.35f, 0f, 61.8f),
            new Vector3(-2.6f, 0f, 65.5f),
            new Vector3(-7.3f, 0f, 63.55f),
            Landmarks[5].Approach,
            new Vector3(-7.3f, 0f, 63.55f),
            new Vector3(-2.6f, 0f, 65.5f),
            new Vector3(-6.95f, 0f, 71.6f),
            new Vector3(-8f, 0f, 77.5f),
            new Vector3(-5.75f, 0f, 84f),
            Landmarks[6].Approach,
            new Vector3(-5.75f, 0f, 84f),
            new Vector3(-2.4f, 0f, 89.6f),
            new Vector3(2.45f, 0f, 95.4f),
            new Vector3(8.7f, 0f, 95.8f),
            Landmarks[Landmarks.Length - 1].Approach
        };

        ResetPlayerPosition(route[0]);
        int nextSite = TeaSite;
        for (int i = 1; i < route.Length; i++)
        {
            Vector3 segment = route[i] - route[i - 1];
            int steps = Mathf.CeilToInt(segment.magnitude / (WalkSpeed * movementStep));
            Vector3 direction = segment / (steps * WalkSpeed * movementStep);
            for (int step = 0; step < steps; step++)
                MovePlayer(direction, movementStep);

            if (PlanarDistanceSquared(player.transform.position, route[i]) > .09f)
            {
                Debug.LogError($"RURAL_NORTH_ROUTE_BLOCKED: expected {route[i]}, reached {player.transform.position}.");
                return false;
            }

            if (nextSite < Landmarks.Length && route[i] == Landmarks[nextSite].Approach)
            {
                if (!player.isGrounded || NearbyLandmark() != nextSite)
                {
                    Debug.LogError($"RURAL_NORTH_ROUTE_SITE_MISSING: {Landmarks[nextSite].Name} at {player.transform.position}.");
                    return false;
                }
                nextSite++;
            }
        }

        bool reached = nextSite == Landmarks.Length && player.isGrounded;
        if (!reached)
            Debug.LogError($"RURAL_NORTH_ROUTE_INCOMPLETE: reached {player.transform.position}.");
        return reached;
    }
}
