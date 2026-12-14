using UnityEngine;

public class SignalController : MonoBehaviour
{
    [Header("Renderers")] 
    [SerializeField] private Renderer _red;
    [SerializeField] private Renderer _yellow;
    [SerializeField] private Renderer _green;

    [Header("On / Off")] 
    [SerializeField] private Material _onRed;
    [SerializeField] private Material _offRed;
    [SerializeField] private Material _onYellow;
    [SerializeField] private Material _offYellow;
    [SerializeField] private Material _onGreen;
    [SerializeField] private Material _offGreen;

    private void Start() => SetAllOff();

    public void SetAllOff()
    {
        _red.sharedMaterial = _offRed;
        _yellow.sharedMaterial = _offYellow;
        _green.sharedMaterial = _offGreen;
    }

    public void ShowRed()
    {
        _red.sharedMaterial = _onRed;
        _yellow.sharedMaterial = _offYellow;
        _green.sharedMaterial = _offGreen;
    }

    public void ShowYellow()
    {
        _red.sharedMaterial = _offRed;
        _yellow.sharedMaterial = _onYellow;
        _green.sharedMaterial = _offGreen;
    }

    public void ShowGreen()
    {
        _red.sharedMaterial = _offRed;
        _yellow.sharedMaterial = _offYellow;
        _green.sharedMaterial = _onGreen;
    }
}
