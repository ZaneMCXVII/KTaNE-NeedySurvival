// using KModkit; // You must import this namespace to use KMBombInfoExtensions, among other things. See KModKit Docs below.
using KeepCoding;
using UnityEngine;

// ! Remember to remove things that you do not use, including using directives and empty methods.

// * Template Wiki: https://github.com/TheKuroEver/KTaNE-Module-Template/wiki
// * KModKit Documentation: https://github.com/Qkrisi/ktanemodkit/wiki
// ! Remember that the class and file names have to match.
[RequireComponent(typeof(KMBombModule), typeof(KMSelectable))]
public partial class ModuleNeedySurvivalController : MonoBehaviour
{
    private KMBombInfo _bombInfo; // for accessing edgework, and certain events like OnBombExploded.
    // private KMAudio _audio; // for interacting with the game's audio system.
    private KMBombModule _module;

    private static int s_moduleCount;
    private int _moduleId;
    private bool bombSolved;
    private float timeElapsed;

    public GameObject mainText;
    public GameObject winText;

#pragma warning disable IDE0051
    // * Called before anything else.
    private void Awake() {
        _moduleId = s_moduleCount++;

        _module = GetComponent<KMBombModule>();
        _bombInfo = GetComponent<KMBombInfo>(); // (*)
        // _audio = GetComponent<KMAudio>();

        _module.OnActivate += Activate;
        // _bombInfo.OnBombExploded += OnBombExploded; // (**). Requires (*)
        _bombInfo.OnBombSolved += OnBombSolved; // (***). Requires (*)
        bombSolved = false;

        // * Declare other references here if needed.
    }

    // * Called after Awake has been called on all components in the scene, but before anything else.
    // ! Things like querying edgework need to be done after Awake is called, eg. subscribing to OnInteract events.
    private void Start() { }

    // * Called once the lights turn on.
    private void Activate() { }

    // * Update is called every frame. I don't typically use Update in the main script.
    // ! Do not perform resource-intensive tasks here as they will be called every frame and can slow the game down.
    private void Update() {
        timeElapsed = Game.Mission.GeneratorSetting.TimeLimit - _bombInfo.GetTime();
        //timeElapsed = Game.Mission.GeneratorSetting.TimeLimit - _bombInfo.GetTime();
        if (GetComponent<KMBombInfo>().GetTime() <= 1.0f && !bombSolved) {
            Log("Player has survived, solving");
            Solve();
        }
        //Log((Game.Mission.GeneratorSetting.TimeLimit - _bombInfo.GetTime()).ToString());
        //Log((10 - timeElapsed).ToString());
    }

    // * Called when the module is removed from the game world.
    // * Examples of when this happens include when the bomb explodes, or if the player quits to the office.
    private void OnDestroy() { }
#pragma warning restore IDE0051

    // private void OnBombExploded() { } // Requires (*) and (**)
    private void OnBombSolved() { bombSolved = true; } // Requires (*) and (***)

    public void Log(string message) => Debug.Log($"[{_module.ModuleDisplayName} #{_moduleId}] {message}");

    public void Strike(string message) {
        Log($"✕ {message}");
        _module.HandleStrike();
        // * Add code that should execute on every strike (eg. a strike animation) here.
    }

    public void Solve() {
        Log("Player has survived, module solved");
        bombSolved = true;
        _module.HandlePass();
        mainText.SetActive(false);
        winText.SetActive(true);
        // * Add code that should execute on solve (eg. a solve animation) here.
    }
}
