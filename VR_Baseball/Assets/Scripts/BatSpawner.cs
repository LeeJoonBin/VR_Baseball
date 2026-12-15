using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BatSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private bool _respawnOnStart;
    [SerializeField] private bool _floatUntilGrabbed;
    
    private Rigidbody _rb;
    private XRGrabInteractable _grabInteractable;

    private void Awake() => CacheComponents();

    private void OnEnable()
    {
        _grabInteractable.selectEntered.AddListener(OnBatGrabbed);
    }

    private void OnDisable()
    {
        _grabInteractable.selectEntered.RemoveListener(OnBatGrabbed);
    }

    private void Start()
    {
        if (_respawnOnStart) SpawnBat();
    }
    
    public void SpawnBat()
    {
        if (_grabInteractable.isSelected)
        {
            List<IXRSelectInteractor> interactors = new List<IXRSelectInteractor>(_grabInteractable.interactorsSelecting);
            foreach (IXRSelectInteractor interactor in interactors)
            {
                _grabInteractable.interactionManager.SelectExit(interactor, _grabInteractable);
            }
        }
        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        _rb.isKinematic = _floatUntilGrabbed;
        _rb.useGravity = !_floatUntilGrabbed;
        
        transform.SetPositionAndRotation(_spawnPoint.position, _spawnPoint.rotation);
    }
    private void CacheComponents()
    {
        _rb = GetComponent<Rigidbody>();
        _grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnBatGrabbed(SelectEnterEventArgs args)
    {
        _rb.isKinematic = false;
        _rb.useGravity = true;
    }
}
