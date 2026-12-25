using System;
using UnityEngine;

/// <summary>
/// A főellenség egyik szakaszának számai: mennyit vár, hányat lő, mennyit pihen.
/// Sima C# osztály, nem component: az EvilWizard mezőiben él, ezért kell rá a [Serializable] attribútum.
/// </summary>
[Serializable]
public class BossPhase
{
    [Tooltip("Felbukkanás után ennyi másodpercig nem csinál semmit: ilyenkor lehet odaérni hozzá.")]
    [SerializeField] private float _pause = 1f;

    [Tooltip("Ennyi lövedéket szór egyszerre, legyezőben.")]
    [SerializeField] private int _boltCount = 3;

    [Tooltip("A lövés után ennyi másodperc múlva tűnik el.")]
    [SerializeField] private float _rest = 0.9f;

    public float Pause => _pause;
    public int BoltCount => _boltCount;
    public float Rest => _rest;
}
