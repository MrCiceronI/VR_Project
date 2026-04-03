using UnityEngine;
using TMPro;

public class TriggerComponent : MonoBehaviour
{

    [SerializeField] private string _tagName;
    [SerializeField] private TMP_Text _textDistance;

    private Transform _currentSphere;
    private float _startDistance;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_tagName))
        {
            _currentSphere = other.transform;
            CheckDistance();
        }
    }
    
    private void CheckDistance()
    {
        _startDistance = _currentSphere.position.z;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_currentSphere != null)
        {
            float distance =  _currentSphere.position.z- _startDistance;
            _textDistance.text =  distance.ToString("F2");
        }
    }
}
