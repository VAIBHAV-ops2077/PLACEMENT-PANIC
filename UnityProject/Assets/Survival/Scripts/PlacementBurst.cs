using UnityEngine;

public class PlacementBurst : MonoBehaviour
{
    [SerializeField] private float _lifetime = 0.75f;
    private void OnEnable() { Destroy(gameObject, _lifetime); }
}
