using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Megrázza a képet: lökést (impulse) küld a kameráknak. Hogy milyen irányú és hosszú a lökés, azt a mellette lévő
/// Cinemachine Impulse Source írja le; itt az ereje állítható.
/// Ha a játékos a beállításokban kikapcsolta a rázkódást, nem csinál semmit: ezt egyedül itt kell ellenőrizni.
/// </summary>
[RequireComponent(typeof(CinemachineImpulseSource))]
public class ScreenShake : MonoBehaviour
{
    [Tooltip("A lökés ereje; 1 a Default Velocity hosszának megfelelő.")]
    [SerializeField] private float _force = 1f;

    [Tooltip("Ha be van pipálva, a lökés magától indul, amikor az objektum megszületik (robbanás, felvillanás prefabja).")]
    [SerializeField] private bool _onStart;

    private CinemachineImpulseSource _source;

    private void Awake()
    {
        _source = GetComponent<CinemachineImpulseSource>();
    }

    private void Start()
    {
        if (_onStart)
        {
            Shake();
        }
    }

    public void Shake()
    {
        if (GameSettings.IsShakeEnabled)
        {
            _source.GenerateImpulseWithForce(_force);
        }
    }
}
