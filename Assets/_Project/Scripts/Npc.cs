using UnityEngine;

/// <summary>
/// Barátságos szereplő: az Interact gombra beszélgetni kezd. Lehet egy kérése: ha a hős odaadja a kért tárgyat,
/// jutalmat ad érte, és ettől kezdve mást mond. Hogy mit mond, az a csomópontok adatlapjain áll, nem itt.
/// Trigger collider kell mellé, olyan layeren, amelyet a PlayerInteract keres.
/// </summary>
public class Npc : MonoBehaviour, IInteractable
{
    [Tooltip("Innen indul a beszélgetés.")]
    [SerializeField] private DialogueNode _startNode;

    [Tooltip("Innen indul, miután a hős teljesítette a kérését.")]
    [SerializeField] private DialogueNode _helpedNode;

    [Tooltip("Ezt adja cserébe a kért tárgyért.")]
    [SerializeField] private ItemData _reward;

    [Tooltip("Ennyi darabot ad belőle.")]
    [SerializeField] private int _rewardCount = 2;

    [Tooltip("Ez jelenik meg a pályán, ha a kérése teljesült (a visszakapott lámpás a fényével).")]
    [SerializeField] private GameObject _helpedVisual;

    private string _id;
    private bool _isHelped;

    /// <summary>Az a csomópont, amelyikkel most a beszélgetés kezdődik.</summary>
    public DialogueNode StartNode
    {
        get
        {
            if (_isHelped)
            {
                return _helpedNode;
            }

            return _startNode;
        }
    }

    private void Awake()
    {
        // Ugyanaz az azonosító és ugyanaz a lista, mint a felvett tárgyaknál. A szereplő viszont nem tűnik el, ha „megtörtént”.
        _id = LevelProgress.GetId(transform);
        SetHelped(LevelProgress.IsDone(_id));
    }

    public void Interact(GameObject actor)
    {
        if (actor.TryGetComponent(out PlayerTalk talk))
        {
            talk.Begin(this);
        }
    }

    public string GetPrompt(GameObject actor)
    {
        return "Talk";
    }

    /// <summary>A hős odaadja a kért tárgyat. A párbeszéd panelje hívja, a megfelelő válasz után.</summary>
    public void Receive(ItemData item, Inventory inventory)
    {
        if (_isHelped || !inventory.TryRemove(item))
        {
            return;
        }

        SetHelped(true);
        LevelProgress.MarkDone(_id);

        // A kért tárgy rekesze az imént ürült ki, ezért a jutalomnak akkor is van helye, ha a táska tele volt.
        for (int i = 0; i < _rewardCount; i++)
        {
            inventory.TryAdd(_reward);
        }
    }

    private void SetHelped(bool isHelped)
    {
        _isHelped = isHelped;

        // Akinek nincs kérése, annál ez a mező üres maradhat.
        if (_helpedVisual != null)
        {
            _helpedVisual.SetActive(isHelped);
        }
    }
}
