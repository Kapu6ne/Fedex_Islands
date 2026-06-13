using System.Collections.Generic;
using UnityEngine;

public class SpawnSystem : MonoBehaviour
{
    [Header("Avec Pool (supporte le respawn)")]
    [SerializeField] private ObjectPool _objectPool;

    [Header("Sans Pool (pas de respawn)")]
    [SerializeField] private GameObject _goToSpawn;

    [Header("Terrrain de la zone de spawn")]
    [SerializeField] private Terrain _terrain;

    [Header("Spawn Area (Triangle)")]
    [SerializeField] private bool _triangle;
    [SerializeField] private Transform _point1;
    [SerializeField] private Transform _point2;
    [SerializeField] private Transform _point3;    

    [Header("Spawn Area (Cercle)")]
    [SerializeField] private bool _circle;
    [SerializeField] private Transform _center;
    [SerializeField] private float _radius = 2f;

    [Header("Espacement minimal")]
    [SerializeField] private float _minDistance = 2f;

    [Header("Gameplay - nb objets min et initial")]
    [SerializeField] private int _nbObjetMin = 2;
    [SerializeField] private int _nbPositions = 10;

    public List<Vector3> _positions = new List<Vector3>();

    void Awake()
    {
        // On crée laliste des positions aléatoires où instancier les objets
        GeneratePositions();
    }

    void Start()
    {
        // Spawn initial : on instancie un objet à chaque position de la liste
        
        if(_objectPool != null)
        {
            foreach (var pos in _positions)
            {
                GameObject go = _objectPool.GetObject();
                go.transform.position = pos;
                go.transform.parent = _objectPool.transform;
            }
        }
        else
        {
            foreach (var pos in _positions)
            {
                /*
                GameObject go = Instantiate(_goToSpawn);
                go.transform.position = pos;
                go.transform.parent = transform;
                */
                GameObject go = Instantiate(_goToSpawn, pos, Random.rotation, transform);
            }
        }

    }

    void Update()
    {
        if(_objectPool != null)
        {
            // Le nombre d'objets actuellement en jeu c'est le nombre de positions créées au début et remplies - les objets désactivés (inactifs  dans le pool)
            int actif = _positions.Count - _objectPool.InactiveObjectsInQueue();

            // Et tant que ce nombre est inférieur au nombre désiré d'objet minimum en jeu, on en remet (= on en reprend dans le pool)
            while (actif < _nbObjetMin)
            {
                GameObject go = _objectPool.GetObject();
                go.transform.position = GetRandomPosition();
                go.transform.parent = transform;
                actif++;
            }
        }

    }

    // Génération de la liste des positions aléatoires
    void GeneratePositions()
    {
        _positions.Clear();

        // On va faire un certain nombre de tentative.
        // Si la position n'est pas valide car trop proche d'une autre elle sera rejatée.
        // On limite le nombre de tentative, pour éviter une boucle infinie si trop de positions sont rejetées

        int attempts = 0;
        int maxAttempts = _nbPositions * 10;

        // Tant que le tableau de position n'est pas rempli de positions valides, on refait une tentative (si on n'a pas atteint la limite)
        while (_positions.Count < _nbPositions && attempts < maxAttempts)
        {
            Vector3 pos = GetRandomPosition();

            if (!IsTooClose(pos))
            {
                _positions.Add(pos);
            }

            attempts++;
        }
    }

    private Vector3 GetRandomPosition()
    {
        Vector3 pos = Vector3.zero;

        if (_triangle)
        {
            // Voir la logique en bas
            // On prend u et v au hasard entre 0 et 1 :
            float u = Random.value;
            float v = Random.value;

            // Si jamais u + v > 1, on prend 1 - u et 1 - v (ex : 0.6 et 0.7 donnent 0.4 et 0.3)
            if (u + v > 1)
            {
                u = 1f - u;
                v = 1f - v;
            }

            // On applique la formule :
            Vector3 OA = _point1.transform.position;
            Vector3 OB = _point2.transform.position;
            Vector3 OC = _point3.transform.position;
            pos = (1 - u - v) * OA + u * OB + v * OC;
        }
        else if (_circle)
        {          

            // distance aléatoire entre 0 et le rayon
            float d = Random.Range(0f, _radius);

            // angle aléatoire entre 0 et 2π
            float angle = Random.Range(0f, 2f * Mathf.PI);

            // Calcule la position relative au centre
            pos.x = _center.position.x + Mathf.Cos(angle) * d;
            pos.y = _center.position.y;
            pos.z = _center.position.z + Mathf.Sin(angle) * d;
        }


        // Il faut maintenant adapter le y à la hauteur réelle (dans le SpaceWorld) du terrain en ce point
        // On récupère la hauteur relative du terrain à cet emplacement (par exemple à +2 localement, parce qu'il y a une bosse)
        float y = _terrain.SampleHeight(pos);        

        // Et il ne faut pas oublier d'y ajouter la hauteur à laquelle l'objet terrain est positionné !!! (par exemple s'il est à +10)
        // Et on assigne la bonne valeur (+2 +10 dans l'exemple exemple, donc en global +12 pour pas que l'objet soit sous la bosse)
        // J'ai ajouté une sécurité pour les objets où le collider n'est pas idéalement centré
        pos.y = y + _terrain.transform.position.y + 0.2f;

        return pos;
    }

    bool IsTooClose(Vector3 pos)
    {
        foreach (var existing in _positions)
        {
            if (Vector3.Distance(existing, pos) < _minDistance)
                return true;
        }
        return false;
    }   
}


/*
 Probleme de Random dans une forme plane
 - Cercle
Dans un cercle, easy : on prend un random d de la distance depuis centre entre 0 et le rayon, et un angle random entre 0 et 2pi
et position du point par rapport au centre = (cos(angle)*d , sin(angle) * d)
Donc position aléatoire = Vector3(origine.x + cos(angle)*d, 0, origine.z + sin(angle) * d)
 - Rectangle
Il suffit de déterminier x min et x max, z min et z max, et on choisit des random dans cette plage.
MAIS Piège : notre rectangle n'est pas forcément orthogonal à l'origine du monde, et là ça devient plus compliqué.
 - Triangle
On peut s'en sortir dans un triangle ABC quelconque :
Si on part d'un sommet A du triangle, les vecteurs AB et AC forment une base de notre triangle, et pour trouver un point dans ce triangle,
il suffit en partant de A d'ajouter un peu du vecteur AB + un peu du vecteur AC. Et pour rester à l'intérieur des limites du triangle,
on doit avoir la somme de ces petits peu qui reste inférieure à 1.
0X = (1 - u - v) 0A + u OB + v OC avec u + v < 1 
 - Quadrilatère quelconque (et du coup aussi notre rectangle non orthonormé)
Trop compliqué tel quel donc on le découpe en 2 triangles quelconques (attention à faire un découpage logique)
et on ajoute une étape de hasard sur le numéro du triangle.
 */