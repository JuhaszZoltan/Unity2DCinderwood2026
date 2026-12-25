using System.Collections;
using UnityEngine;

/// <summary>
/// A főellenség csatájának rendezője. Amikor a hős belép a küzdőtérre, becsukja mögötte a kaput, átvált a csata kamerájára
/// és zenéjére, majd felébreszti a varázslót. Ha a varázsló meghal, elhallgattatja a zenét, leveszi az életcsíkot, és meggyújthatóvá teszi a jelzőtüzet.
/// Hogy a varázsló hogyan harcol, azt nem tudja: az az EvilWizard dolga.
/// A küzdőtér bejáratánál álló trigger colliderre való.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class BossFight : MonoBehaviour
{
    [Tooltip("A főellenség a pályán.")]
    [SerializeField] private EvilWizard _boss;

    [Tooltip("A főellenség életcsíkja (a varázsló gyereke): a csata kezdetéig nem látszik.")]
    [SerializeField] private GameObject _bossBar;

    [Tooltip("A kapu, amely a hős mögött becsukódik.")]
    [SerializeField] private ArenaGate _gate;

    [Tooltip("A küzdőtér kamerája (Cinemachine Camera): a csata kezdetéig ki van kapcsolva.")]
    [SerializeField] private GameObject _arenaCamera;

    [Tooltip("A jelzőtűz, amelyet a győzelem után meg lehet gyújtani.")]
    [SerializeField] private Beacon _beacon;

    [Tooltip("A csata zenéje.")]
    [SerializeField] private AudioClip _music;

    [Tooltip("A kapu záródása után ennyi másodperccel jelenik meg a varázsló.")]
    [SerializeField] private float _startDelay = 2f;

    [Tooltip("A győzelem után a hős ennyi másodpercig nem sebezhető: egy eltévedt lövedék ne vegye el tőle.")]
    [SerializeField] private float _victoryProtection = 5f;

    private Health _bossHealth;
    private Health _playerHealth;
    private bool _hasStarted;

    private void Awake()
    {
        _bossHealth = _boss.GetComponent<Health>();
        _bossBar.SetActive(false);
        _arenaCamera.SetActive(false);
    }

    private void OnEnable()
    {
        _bossHealth.Died += BossHealth_Died;
    }

    private void OnDisable()
    {
        _bossHealth.Died -= BossHealth_Died;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // A Health a tűzgolyón nincs rajta, a hősön igen. Ellenség a csata előtt nem jár erre.
        if (_hasStarted || !other.TryGetComponent(out _playerHealth))
        {
            return;
        }

        _hasStarted = true;
        StartCoroutine(Begin(other));
    }

    private IEnumerator Begin(Collider2D player)
    {
        _gate.Close();
        _arenaCamera.SetActive(true);
        PersistentMusic.Play(_music);

        yield return new WaitForSeconds(_startDelay);

        _bossBar.SetActive(true);
        _boss.Wake(player);
    }

    private void BossHealth_Died()
    {
        PersistentMusic.Stop();
        _bossBar.SetActive(false);
        _playerHealth.Protect(_victoryProtection);
        _beacon.MakeReady();
    }
}
