using System.Collections.Generic;
using UnityEngine;
using KModkit;
using ZToolsKtane;
using Rnd = UnityEngine.Random;
using Math = ExMath;

public class DiceShenanigans : MonoBehaviour
{

    public KMBombInfo Bomb;
    public KMAudio Audio;

    static int ModuleIdCounter = 1;
    int ModuleId;
    private bool ModuleSolved;

    private GameObject _dieHandler;
    private KMSelectable _kmSelectable;
    private bool _isSelected = false;

    public List<GameObject> prefabs = new List<GameObject>();

    bool HasChildren(GameObject obj)
    {
        return obj.transform.childCount > 0;
    }

    void Awake()
    { //Avoid doing calculations in here regarding edgework. Just use this for setting up buttons for simplicity.
        ModuleId = ModuleIdCounter++;
        GetComponent<KMBombModule>().OnActivate += Activate;
        /*
        foreach (KMSelectable object in keypad) {
            object.OnInteract += delegate () { keypadPress(object); return false; };
        }
        */

        //button.OnInteract += delegate () { buttonPress(); return false; };

    }

    void OnDestroy()
    { //Shit you need to do when the bomb ends

    }

    void Activate()
    { //Shit that should happen when the bomb arrives (factory)/Lights turn on

    }

    void Start()
    { //Shit that you calculate, usually a majority if not all of the module
        _dieHandler = GameObject.Find("Die Handler");
        _kmSelectable = GetComponent<KMSelectable>();

        SpawnRandomDie();

        _kmSelectable.OnFocus += () =>
        {
            _isSelected = true;
        };

        _kmSelectable.OnDefocus += () =>
        {
            _isSelected = false;
        };
    }

    void Update()
    { //Shit that happens at any point after initialization

        if (_isSelected) HandleDieMovement();
        else ResetDieRotation();

        if (_isSelected && Input.GetKey(KeyCode.LeftShift)) Cursor.lockState = CursorLockMode.Locked;
        else Cursor.lockState = CursorLockMode.None;
    }

    public void HandleDieMovement()
    {
        float _mouseX = Input.GetAxis("Mouse X") * 1000f * Time.deltaTime;
        float _mouseY = Input.GetAxis("Mouse Y") * 1000f * Time.deltaTime;

        _dieHandler.transform.Rotate(Vector3.up, _mouseX, Space.World);
        _dieHandler.transform.Rotate(Vector3.right, _mouseY, Space.World);
    }

    Quaternion target = Quaternion.Euler(-90f, 0f, 0f);

    public void ResetDieRotation()
    {
        _dieHandler.transform.localRotation = Quaternion.Slerp(_dieHandler.transform.localRotation, target, Time.deltaTime * 10f);
    }

    public void SpawnRandomDie()
    {
        if (HasChildren(_dieHandler))
        {
            Destroy(_dieHandler.transform.GetChild(0));
        }

        GameObject Die = Instantiate(ZRandom.PickRandom(prefabs), _dieHandler.transform.position, _dieHandler.transform.rotation, _dieHandler.transform);
    }

    void Solve()
    {
        GetComponent<KMBombModule>().HandlePass();
    }

    void Strike()
    {
        GetComponent<KMBombModule>().HandleStrike();
    }
    /* Delete this if you dont want TP integration
#pragma warning disable 414
    private readonly string TwitchHelpMessage = @"Use !{0} to do something.";
#pragma warning restore 414

    IEnumerator ProcessTwitchCommand(string Command)
    {
        yield return null;
    }

    IEnumerator TwitchHandleForcedSolve()
    {
        yield return null;
    }*/
}
