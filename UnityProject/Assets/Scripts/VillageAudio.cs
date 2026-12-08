using UnityEngine;

internal sealed class VillageAudio : MonoBehaviour
{
    private const float MusicVolume = .36f;
    private const float StepLength = 1.78f;
    private const float StopDelay = .20f;

    private readonly System.Random variation = new System.Random();
    private AudioSource music;
    private AudioSource footsteps;
    private AudioClip[] stone;
    private AudioClip[] earth;
    private AudioClip[] wood;
    private AudioClip[] previousBank;
    private VillageFooting footing;
    private float stepTravel;
    private float stillTime;
    private int previousStep = -1;

    internal bool MusicEnabled { get; private set; } = true;
    internal int StepsPlayed { get; private set; }
    internal bool IsReady => music != null && music.clip != null && music.clip.length > 20f && music.loop && music.isPlaying &&
        stone.Length >= 2 && earth.Length >= 2 && wood.Length >= 2;

    internal void Initialize(VillageFooting surfaceMap, bool muteForTest)
    {
        footing = surfaceMap;
        stone = Resources.LoadAll<AudioClip>("RuralAudio/Steps/Stone");
        earth = Resources.LoadAll<AudioClip>("RuralAudio/Steps/Earth");
        wood = Resources.LoadAll<AudioClip>("RuralAudio/Steps/Wood");

        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.spatialBlend = 0f;
        music.priority = 48;
        music.volume = 0f;
        music.mute = muteForTest;
        music.clip = Resources.Load<AudioClip>("RuralAudio/Music/Rainlane");
        if (music.clip != null)
            music.Play();

        footsteps = gameObject.AddComponent<AudioSource>();
        footsteps.playOnAwake = false;
        footsteps.spatialBlend = 0f;
        footsteps.priority = 96;
        footsteps.mute = muteForTest;
    }

    internal void ToggleMusic()
    {
        MusicEnabled = !MusicEnabled;
    }

    private void Update()
    {
        if (music != null)
            music.volume = Mathf.MoveTowards(music.volume, MusicEnabled ? MusicVolume : 0f,
                .35f * Time.unscaledDeltaTime);
    }

    internal void ResetFootsteps()
    {
        stepTravel = 0f;
        stillTime = 0f;
    }

    internal void TrackFootsteps(Vector3 from, Vector3 to, bool grounded, float deltaTime)
    {
        Vector3 travel = to - from;
        float horizontalDistance = new Vector2(travel.x, travel.z).magnitude;
        if (!grounded || horizontalDistance > StepLength)
        {
            ResetFootsteps();
            return;
        }

        if (horizontalDistance < .002f)
        {
            stillTime += deltaTime;
            if (stillTime >= StopDelay)
                stepTravel = 0f;
            return;
        }

        stillTime = 0f;
        stepTravel += horizontalDistance;
        if (stepTravel < StepLength)
            return;

        stepTravel -= StepLength;
        PlayStep(footing.At(to));
    }

    private void PlayStep(VillageFooting.Surface surface)
    {
        AudioClip[] bank = surface == VillageFooting.Surface.Earth ? earth
                         : surface == VillageFooting.Surface.Wood ? wood : stone;
        if (bank.Length == 0)
            bank = stone;
        if (bank.Length == 0)
            return;

        int pick = variation.Next(bank.Length);
        if (bank == previousBank && pick == previousStep && bank.Length > 1)
            pick = (pick + 1 + variation.Next(bank.Length - 1)) % bank.Length;
        previousBank = bank;
        previousStep = pick;

        footsteps.pitch = RandomBetween(.95f, 1.05f);
        footsteps.PlayOneShot(bank[pick], RandomBetween(.66f, .79f));
        StepsPlayed++;
    }

    private float RandomBetween(float minimum, float maximum)
    {
        return Mathf.Lerp(minimum, maximum, (float)variation.NextDouble());
    }
}
