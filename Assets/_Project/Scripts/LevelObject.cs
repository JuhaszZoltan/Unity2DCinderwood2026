using UnityEngine;

/// <summary>
/// Olyan tárgy a pályán, amellyel egy próbálkozás alatt egyszer történhet valami: az érmét felveszik, a láda összetörik, a kapu kinyílik.
/// Ha ez az utolsó ellenőrzőpont előtt megtörtént, a pálya újratöltésekor a tárgy eltűnik.
/// Amin nincs ilyen script, az minden újrakezdéskor visszatér (a mintajátékban ilyenek az ellenségek).
/// </summary>
public class LevelObject : MonoBehaviour
{
    private string _id;
    private Health _health;

    // Hamis, ha az objektum játék közben született (egy goblin érméje): újratöltés után az úgysincs a pályán.
    // Kivétel az egyszeri zsákmány: azt a Track kapcsolja be.
    private bool _isTracked;

    private void Awake()
    {
        _id = LevelProgress.GetId(transform);

        // Amíg a jelenet betöltődik, az isLoaded hamis: ilyenkor azok az objektumok ébrednek, amelyeket mi tettünk a pályára.
        _isTracked = !gameObject.scene.isLoaded;

        // Nem minden tárgynak van életereje: az érménél ez a mező null marad.
        _health = GetComponent<Health>();

        if (_isTracked && LevelProgress.IsDone(_id))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.Died += Health_Died;
        }
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.Died -= Health_Died;
        }
    }

    /// <summary>A felvehető tárgyak és a zárt kapu hívják. Aminek életereje van, annál a halál magától számít.</summary>
    public void MarkDone()
    {
        if (_isTracked)
        {
            LevelProgress.MarkDone(_id);
        }
    }

    /// <summary>
    /// Az egyszeri zsákmányt hagyó LootDrop hívja: ennek a tárgynak a felvétele a hordozója azonosítóján számít.
    /// </summary>
    public void Track(string id)
    {
        _id = id;
        _isTracked = true;
    }

    private void Health_Died()
    {
        // Aki egyszeri zsákmányt hord, annál nem a halála számít, hanem az, hogy a hős felvette-e, ami nála volt.
        foreach (LootDrop loot in GetComponents<LootDrop>())
        {
            if (loot.IsUnique)
            {
                return;
            }
        }

        MarkDone();
    }
}
