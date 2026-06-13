using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TargetDetection : MonoBehaviour
{        
    [SerializeField] private float _rangeDetection = 20f;
    [SerializeField] private Image _targetImage;
    [SerializeField] private TextMeshProUGUI _targetText;

    private Camera _camera;
    private GameObject _detectedObject = null;

    private void Awake()
    {
        //_targetImage = transform.GetChild(0).GetComponent<Image>();
        //_targetText = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _camera = Camera.main;

        Vector3 origin = _camera.transform.position;
        Vector3 direction = _camera.transform.forward;
        Ray ray = new Ray(origin, direction);
        Debug.DrawRay(ray.origin, ray.direction * _rangeDetection, Color.red);

        // Détection d'objets
        if (Physics.Raycast(ray, out RaycastHit hit, _rangeDetection))
        {
            string tagDetected = hit.collider.gameObject.tag;

            switch (tagDetected)
            {
                case "Pickable":
                    DetectPickable(hit.collider.gameObject);
                    break;

                case "Shootable":
                    DetectShootable(hit.collider.gameObject);
                    break;

                case "InfoPanel":                    
                    DetectInfoPanel(hit.collider.gameObject);
                    break;

                default:
                    _targetImage.color = Color.white;
                    _targetText.text = "";
                    _detectedObject = null;
                    return;
            }


        } else
        {
            _targetImage.color = Color.white;
            _targetText.text = "";
            _detectedObject = null;
        }

    }

    private void DetectPickable(GameObject hit)
    {
        IPickable pickable = hit.GetComponent<IPickable>();
        _targetImage.color = Color.red;
        _targetText.text = pickable.ShowTextTarget();
        _detectedObject = hit;
    }

    private void DetectShootable(GameObject hit)
    {
        IShootable shootable = hit.GetComponent<IShootable>();
        _targetImage.color = Color.red;
        _targetText.text = shootable.ShowTextTarget();
        _detectedObject = hit;
    }

    private void DetectInfoPanel(GameObject hit)
    {
        TextMeshProUGUI text = hit.GetComponentInChildren<TextMeshProUGUI>();        
        _targetImage.color = Color.red;
        _targetText.text = text.text;
        _detectedObject = hit;
    }

    public GameObject GetDetectedObject()  // Méthode pour récupérer l'objet détecté
    {
        return _detectedObject;
    }
}
